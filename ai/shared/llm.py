import logging
from typing import Optional

from langchain_openai import ChatOpenAI
from langchain_anthropic import ChatAnthropic
from langchain_community.chat_models import ChatOllama
from langchain_core.language_models.chat_models import BaseChatModel

from .config import settings

logger = logging.getLogger("listably.shared.llm")


def get_chat_model(temperature: Optional[float] = None) -> BaseChatModel:
    temp = temperature if temperature is not None else settings.temperature

    if settings.llm_provider == "openai":
        if not settings.openai_api_key:
            logger.error("OPENAI_API_KEY is missing")
            raise ValueError("OPENAI_API_KEY is required when LLM_PROVIDER=openai")
        logger.debug(
            "Creating OpenAI model: model=%s, temperature=%s, max_tokens=%s",
            settings.openai_model, temp, settings.max_tokens,
            extra={"provider": "openai", "model": settings.openai_model},
        )
        return ChatOpenAI(
            model=settings.openai_model,
            temperature=temp,
            max_tokens=settings.max_tokens,
            api_key=settings.openai_api_key,
        )
    elif settings.llm_provider == "anthropic":
        if not settings.anthropic_api_key:
            logger.error("ANTHROPIC_API_KEY is missing")
            raise ValueError("ANTHROPIC_API_KEY is required when LLM_PROVIDER=anthropic")
        logger.debug(
            "Creating Anthropic model: model=%s, temperature=%s, max_tokens=%s",
            settings.anthropic_model, temp, settings.max_tokens,
            extra={"provider": "anthropic", "model": settings.anthropic_model},
        )
        return ChatAnthropic(
            model=settings.anthropic_model,
            temperature=temp,
            max_tokens=settings.max_tokens,
            api_key=settings.anthropic_api_key,
        )
    else:
        logger.debug(
            "Creating Ollama model: model=%s, temperature=%s, max_tokens=%s, base_url=%s",
            settings.llm_model, temp, settings.max_tokens, settings.llm_base_url,
            extra={"provider": "ollama", "model": settings.llm_model},
        )
        return ChatOllama(
            model=settings.llm_model,
            temperature=temp,
            num_predict=settings.max_tokens,
            base_url=settings.llm_base_url,
        )
