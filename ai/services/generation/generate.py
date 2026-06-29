import json
import logging
from typing import Optional

from fastapi import APIRouter
from langchain_core.messages import HumanMessage, SystemMessage

from shared.models import GenerateContentRequest, GenerateContentResponse, PropertyData
from shared.llm import get_chat_model

logger = logging.getLogger("listably.services.generation")
router = APIRouter()

FAIR_HOUSING_SAFE_PROMPT = (
    "Write a professional real estate listing description. "
    "Do NOT use any language that could imply preference or discrimination based on "
    "race, color, religion, sex, familial status, national origin, or disability. "
    "Avoid terms like 'perfect for families', 'executive', 'exclusive', 'bachelor pad', "
    "'child-friendly', 'master bedroom' (use 'primary bedroom'), 'walk-in closet' (use 'walk-in wardrobe'), "
    "'man cave', or similar. Focus on objective property features."
)


def _parse_property_data(raw: str) -> PropertyData:
    try:
        data = json.loads(raw)
        return PropertyData(**data)
    except (json.JSONDecodeError, ValueError, TypeError):
        logger.warning("Failed to parse property data JSON, using defaults", extra={"entity": "listing"})
        return PropertyData()


def _build_template_description(prop: PropertyData, language: str) -> str:
    parts = []
    if prop.bedrooms > 0 and prop.bathrooms > 0:
        parts.append(f"{prop.bedrooms}-bedroom, {prop.bathrooms}-bathroom")
    elif prop.bedrooms > 0:
        parts.append(f"{prop.bedrooms}-bedroom")
    if prop.propertyType:
        parts.append(prop.propertyType)

    intro = f"Welcome to this wonderful {' '.join(parts)} property" if parts else "Welcome to this wonderful property"
    if prop.address:
        intro += f" located at {prop.address}"
    if prop.city and prop.state:
        intro += f" in {prop.city}, {prop.state}"
    intro += "."

    details = []
    if prop.squareFeet > 0:
        details.append(f"spanning {prop.squareFeet:,.0f} square feet")
    if prop.lotSize > 0:
        details.append(f"situated on a {prop.lotSize}-acre lot")
    if prop.yearBuilt > 0:
        details.append(f"built in {prop.yearBuilt}")
    if prop.price > 0:
        details.append(f"priced at ${prop.price:,.0f}")

    body = intro
    if details:
        body += f" This home offers a fantastic opportunity, {', '.join(details)}."
    if prop.description:
        body += f" {prop.description}"
    body += (
        " With its desirable features and prime location, "
        "this property is sure to impress. Schedule your showing today!"
    )
    return body


def _build_template_highlights(prop: PropertyData, count: int) -> list[str]:
    highlights = []
    if prop.squareFeet > 0:
        highlights.append(f"{prop.squareFeet:,.0f} square feet of living space")
    if prop.bedrooms > 0:
        highlights.append(f"{prop.bedrooms} generously sized bedrooms")
    if prop.bathrooms > 0:
        highlights.append(f"{prop.bathrooms} well-appointed bathrooms")
    if prop.lotSize > 0:
        highlights.append(f"Spacious {prop.lotSize}-acre lot")
    if prop.yearBuilt > 0:
        highlights.append(f"Built in {prop.yearBuilt}")
    if prop.propertyType:
        highlights.append(f"{prop.propertyType.title()} property")
    if prop.price > 0:
        highlights.append(f"Offered at ${prop.price:,.0f}")

    if not highlights:
        highlights = ["Prime location", "Excellent potential", "Desirable neighborhood"]

    return highlights[:count]


async def _generate_with_llm(prop: PropertyData, request: GenerateContentRequest) -> Optional[GenerateContentResponse]:
    try:
        model = get_chat_model(temperature=0.7)
    except (ValueError, ImportError) as e:
        logger.warning("LLM not available for generation: %s", e)
        return None

    property_json = prop.model_dump_json(indent=2)
    lang_hint = f"Write the description in language code: {request.language}." if request.language != "en-US" else ""

    system = SystemMessage(
        content=(
            f"{FAIR_HOUSING_SAFE_PROMPT}\n\n"
            f"Use '{request.language}' locale conventions for formatting.\n"
            f"{lang_hint}\n"
            f"Respond with JSON: {{"
            f'  "body": "full description paragraph (200-500 words)",'
            f'  "highlights": ["bullet1", "bullet2", ...]'
            f"}}"
        )
    )
    human = HumanMessage(
        content=(
            f"Generate a real estate listing description and up to {request.highlightCount} highlights "
            f"from this property data:\n{property_json}"
        )
    )

    try:
        response = await model.ainvoke([system, human])
    except Exception as e:
        logger.warning("LLM generation call failed, falling back to template: %s", e)
        return None

    content = response.content.strip()
    if content.startswith("```"):
        content = content.split("\n", 1)[-1]
        content = content.rsplit("```", 1)[0]
    content = content.strip()

    try:
        data = json.loads(content)
        return GenerateContentResponse(
            body=data.get("body", _build_template_description(prop, request.language)),
            highlights=data.get("highlights", _build_template_highlights(prop, request.highlightCount)),
        )
    except (json.JSONDecodeError, ValueError) as e:
        logger.error("Failed to parse LLM generation response as JSON: %s", e)
        return None


@router.post("/generate", response_model=GenerateContentResponse)
async def generate_description(request: GenerateContentRequest):
    logger.info(
        "Description generation requested: listingId=%s, language=%s, highlights=%s",
        request.listingId, request.language, request.includeHighlights,
        extra={"entity": "description", "operation": "CREATE", "listing_id": request.listingId},
    )

    prop = _parse_property_data(request.propertyData)

    if request.highlightCount < 1:
        request.highlightCount = 3
    if request.highlightCount > 10:
        request.highlightCount = 10

    llm_result = await _generate_with_llm(prop, request)

    if llm_result:
        body = llm_result.body
        highlights = llm_result.highlights[: request.highlightCount]
        logger.debug(
            "Description generated via LLM: bodyLen=%s, highlights=%s",
            len(body), len(highlights),
            extra={"listing_id": request.listingId},
        )
    else:
        body = _build_template_description(prop, request.language)
        highlights = _build_template_highlights(prop, request.highlightCount)
        logger.info(
            "Description generated via template fallback: bodyLen=%s, highlights=%s",
            len(body), len(highlights),
            extra={"listing_id": request.listingId},
        )

    return GenerateContentResponse(body=body, highlights=highlights)
