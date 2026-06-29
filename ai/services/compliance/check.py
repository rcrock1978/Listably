import json
import logging
import re
from typing import Optional

from fastapi import APIRouter
from langchain_core.messages import HumanMessage, SystemMessage

from shared.models import ComplianceRequest, ComplianceResponse, FlaggedTerm
from shared.llm import get_chat_model

logger = logging.getLogger("listably.services.compliance")
router = APIRouter()

PROHIBITED_PATTERNS = [
    (re.compile(r"\bperfect\s+for\s+famil(?:y|ies)\b", re.IGNORECASE),
     "May imply familial status preference (Fair Housing Act violation)"),
    (re.compile(r"\bchild[- ]?friendly\b", re.IGNORECASE),
     "May imply familial status preference (Fair Housing Act violation)"),
    (re.compile(r"\bempty\s+nest(?:er)?s?\b", re.IGNORECASE),
     "May imply familial status discrimination"),
    (re.compile(r"\bfirst[- ]?time\s+(?:home)?buyer\b", re.IGNORECASE),
     "May imply familial or economic discrimination"),
    (re.compile(r"\bexecutive\b", re.IGNORECASE),
     "May imply race or economic status preference"),
    (re.compile(r"\bexclusive\b", re.IGNORECASE),
     "May imply race or economic status preference"),
    (re.compile(r"\bbachelor\s*(?:pad|loft|suite)?\b", re.IGNORECASE),
     "May imply marital status or familial discrimination"),
    (re.compile(r"\bmarried\s+couple\b", re.IGNORECASE),
     "May imply marital status preference"),
    (re.compile(r"\b(?:single|one)\s+adult\b", re.IGNORECASE),
     "May imply marital status preference"),
    (re.compile(r"\bchristian\b.*\b(?:home|owner|community|neighborhood)\b", re.IGNORECASE),
     "May imply religious preference"),
    (re.compile(r"\b(?:muslim|jewish|catholic)\b.*\b(?:center|community|neighborhood)\b", re.IGNORECASE),
     "May imply religious preference"),
    (re.compile(r"\bwalk[- ]?in\s+closet\b", re.IGNORECASE),
     "Consider using 'walk-in wardrobe' instead of 'walk-in closet' (inclusive language)"),
    (re.compile(r"\bman\s+cave\b", re.IGNORECASE),
     "May imply gender preference"),
    (re.compile(r"\b(?:his|hers?)\s+(?:and|&)\s+(?:hers?|his)\b", re.IGNORECASE),
     "May imply gender binary assumption"),
    (re.compile(r"\baccessible\b", re.IGNORECASE),
     "Use with caution: 'accessible' without context may need clarification"),
    (re.compile(r"\bmaster\s+(?:bedroom|suite|bath)\b", re.IGNORECASE),
     "Consider using 'primary bedroom/suite/bath' instead"),
    (re.compile(r"\bretire(?:e|ment)\b", re.IGNORECASE),
     "May imply age discrimination"),
    (re.compile(r"\byoung\s+professional\b", re.IGNORECASE),
     "May imply age or familial status discrimination"),
    (re.compile(r"\b(?:safe|good)\s+(?:area|neighborhood)\b", re.IGNORECASE),
     "Implied discrimination — avoid subjective neighborhood characterizations"),
    (re.compile(r"\bwalk[- ]?to\s+(?:church|synagogue|mosque|temple)\b", re.IGNORECASE),
     "May imply religious preference"),
    (re.compile(r"\b(?:white|black|hispanic|asian)\b.*\b(?:neighborhood|area|community)\b", re.IGNORECASE),
     "Racial discrimination — explicit violation of Fair Housing Act"),
]

HUMAN_REVIEW_PATTERNS = [
    re.compile(r"\b(?:quiet|peaceful|serene)\s+(?:neighborhood|area|street)\b", re.IGNORECASE),
    re.compile(r"\bdesirable\b", re.IGNORECASE),
    re.compile(r"\bprestigious\b", re.IGNORECASE),
]


def _rule_based_check(request: ComplianceRequest) -> ComplianceResponse:
    flagged: list[FlaggedTerm] = []
    for pattern, reason in PROHIBITED_PATTERNS:
        for match in pattern.finditer(request.body):
            flagged.append(FlaggedTerm(term=match.group(), reason=reason))

    needs_review = False
    for pattern in HUMAN_REVIEW_PATTERNS:
        if pattern.search(request.body):
            needs_review = True

    if flagged:
        logger.info(
            "Compliance rule check flagged %s terms", len(flagged),
            extra={"status": "Flagged", "description_id": request.descriptionId},
        )
        return ComplianceResponse(status="Flagged", flaggedTerms=flagged)
    if needs_review:
        logger.info("Compliance rule check needs review",
                     extra={"status": "NeedsReview", "description_id": request.descriptionId})
        return ComplianceResponse(status="NeedsReview", flaggedTerms=[])
    return ComplianceResponse(status="Passed", flaggedTerms=[])


async def _llm_enhanced_check(request: ComplianceRequest) -> Optional[ComplianceResponse]:
    try:
        model = get_chat_model(temperature=0.1)
    except (ValueError, ImportError) as e:
        logger.warning("LLM not available for compliance: %s", e)
        return None

    system = SystemMessage(
        content=(
            "You are a fair-housing compliance auditor. Review the real estate description "
            "for potential violations of the US Fair Housing Act (42 U.S.C. §§ 3601–3619).\n\n"
            "Prohibited categories: race, color, religion, sex (including gender identity), "
            "familial status, national origin, disability.\n\n"
            "Also flag:\n"
            "- Terms implying preference or exclusion based on any protected class\n"
            "- Outdated terminology (e.g., 'master bedroom' → 'primary bedroom')\n"
            "- Subjective neighborhood characterizations ('good area', 'safe neighborhood')\n"
            "- Language that implies who should or should not live in the property\n\n"
            "Respond with JSON:\n"
            '{"status": "Passed" | "Flagged" | "NeedsReview",\n'
            ' "flaggedTerms": [{"term": "...", "reason": "..."}]}\n\n'
            "- Passed: no issues found\n"
            "- Flagged: specific terms violate fair-housing rules\n"
            "- NeedsReview: ambiguous language that a human should review"
        )
    )
    human = HumanMessage(content=f"Review this description:\n\n{request.body}")

    try:
        response = await model.ainvoke([system, human])
    except Exception as e:
        logger.warning("LLM compliance call failed, falling back to rules: %s", e)
        return None

    content = response.content.strip()
    if content.startswith("```"):
        content = content.split("\n", 1)[-1]
        content = content.rsplit("```", 1)[0]
    content = content.strip()

    try:
        data = json.loads(content)
        terms = [FlaggedTerm(**t) for t in data.get("flaggedTerms", [])]
        logger.debug(
            "LLM compliance result: status=%s, flagged=%s",
            data.get("status"), len(terms),
            extra={"description_id": request.descriptionId, "status": data.get("status")},
        )
        return ComplianceResponse(status=data.get("status", "Passed"), flaggedTerms=terms)
    except Exception as e:
        logger.error("Failed to parse LLM compliance response: %s", e)
        return None


@router.post("/check", response_model=ComplianceResponse)
async def check_compliance(request: ComplianceRequest):
    logger.info(
        "Compliance check requested: descriptionId=%s, bodyLen=%s",
        request.descriptionId, len(request.body),
        extra={"entity": "compliance_check", "operation": "CREATE", "description_id": request.descriptionId},
    )

    if not request.body.strip():
        return ComplianceResponse(status="Passed", flaggedTerms=[])

    llm_result = await _llm_enhanced_check(request)
    if llm_result:
        return llm_result

    result = _rule_based_check(request)
    logger.debug(
        "Compliance result: status=%s",
        result.status,
        extra={"description_id": request.descriptionId, "status": result.status},
    )
    return result


@router.post("/check-bulk", response_model=list[ComplianceResponse])
async def check_compliance_bulk(requests: list[ComplianceRequest]):
    logger.info("Bulk compliance check requested: count=%s", len(requests))
    return [await check_compliance(r) for r in requests]
