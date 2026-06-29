from typing import Optional

from langchain_openai import ChatOpenAI
from langchain_anthropic import ChatAnthropic
from langchain_community.chat_models import ChatOllama
from langchain_core.language_models.chat_models import BaseChatModel

from .config import settings


def get_chat_model(temperature: Optional[float] = None) -> BaseChatModel:
    temp = temperature if temperature is not None else settings.temperature

    if settings.llm_provider == "openai":
        if not settings.openai_api_key:
            raise ValueError("OPENAI_API_KEY is required when LLM_PROVIDER=openai")
        return ChatOpenAI(
            model=settings.openai_model,
            temperature=temp,
            max_tokens=settings.max_tokens,
            api_key=settings.openai_api_key,
        )
    elif settings.llm_provider == "anthropic":
        if not settings.anthropic_api_key:
            raise ValueError("ANTHROPIC_API_KEY is required when LLM_PROVIDER=anthropic")
        return ChatAnthropic(
            model=settings.anthropic_model,
            temperature=temp,
            max_tokens=settings.max_tokens,
            api_key=settings.anthropic_api_key,
        )
    else:
        return ChatOllama(
            model=settings.llm_model,
            temperature=temp,
            num_predict=settings.max_tokens,
            base_url=settings.llm_base_url,
        )
