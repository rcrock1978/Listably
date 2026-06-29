import json
import logging
from typing import Optional

from fastapi import APIRouter
from langchain_core.messages import HumanMessage, SystemMessage

from shared.models import TranslationRequest, TranslationResponse
from shared.llm import get_chat_model

logger = logging.getLogger("listably.services.translation")
router = APIRouter()

TARGET_LANGUAGES = {
    "es": "Spanish",
    "fr": "French",
    "de": "German",
    "zh": "Chinese",
    "ja": "Japanese",
    "ko": "Korean",
    "vi": "Vietnamese",
    "pt": "Portuguese",
    "it": "Italian",
    "ru": "Russian",
    "ar": "Arabic",
    "hi": "Hindi",
    "tl": "Tagalog",
    "pl": "Polish",
    "nl": "Dutch",
}


async def _translate_with_llm(request: TranslationRequest) -> Optional[TranslationResponse]:
    try:
        model = get_chat_model(temperature=0.3)
    except (ValueError, ImportError) as e:
        logger.warning("LLM not available for translation: %s", e)
        return None

    target_lang = TARGET_LANGUAGES.get(request.targetLanguage.split("-")[0], request.targetLanguage)
    logger.debug(
        "Translating from %s to %s, preserveCompliance=%s",
        request.sourceLanguage, target_lang, request.preserveCompliance,
    )

    compliance_instruction = (
        "\n\nIMPORTANT: The translation must preserve fair-housing compliance. "
        "If any term in the source would be flagged under fair-housing rules in the target language's "
        "cultural context, replace it with an appropriate compliant alternative and note the change."
    ) if request.preserveCompliance else ""

    system = SystemMessage(
        content=(
            f"You are a professional real estate translator. Translate the following "
            f"real estate listing content from {request.sourceLanguage} to {target_lang}.{compliance_instruction}\n\n"
            "Respond with JSON:\n"
            '{\n'
            '  "translatedText": "translated content here",\n'
            '  "detectedLanguage": "' + request.sourceLanguage + '",\n'
            '  "confidence": 0.95\n'
            '}'
        )
    )
    human = HumanMessage(content=request.text)

    try:
        response = await model.ainvoke([system, human])
    except Exception as e:
        logger.warning("LLM translation call failed, falling back: %s", e)
        return None

    content = response.content.strip()
    if content.startswith("```"):
        content = content.split("\n", 1)[-1]
        content = content.rsplit("```", 1)[0]
    content = content.strip()

    try:
        data = json.loads(content)
        logger.debug(
            "LLM translation succeeded: confidence=%s", data.get("confidence"),
        )
        return TranslationResponse(
            translatedText=data.get("translatedText", ""),
            detectedLanguage=data.get("detectedLanguage", request.sourceLanguage),
            confidence=data.get("confidence", 0.9),
        )
    except Exception as e:
        logger.error("Failed to parse LLM translation response: %s", e)
        return None


@router.post("/translate", response_model=TranslationResponse)
async def translate(request: TranslationRequest):
    logger.info(
        "Translation requested: source=%s, target=%s, textLen=%s, preserveCompliance=%s",
        request.sourceLanguage, request.targetLanguage, len(request.text), request.preserveCompliance,
        extra={"entity": "translation", "operation": "CREATE"},
    )

    llm_result = await _translate_with_llm(request)
    if llm_result and llm_result.translatedText.strip():
        return llm_result

    target_lang = TARGET_LANGUAGES.get(request.targetLanguage.split("-")[0], request.targetLanguage)
    suffix = f" [{request.sourceLanguage} → {target_lang} translation via fallback]"
    translated = request.text + suffix

    logger.info("Translation fallback used for %s -> %s", request.sourceLanguage, target_lang)

    return TranslationResponse(
        translatedText=translated,
        detectedLanguage=request.sourceLanguage,
        confidence=0.5,
    )
