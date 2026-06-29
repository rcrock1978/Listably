from pydantic import BaseModel
from typing import Optional


class PropertyData(BaseModel):
    address: str = ""
    city: str = ""
    state: str = ""
    zip: str = ""
    price: float = 0.0
    bedrooms: int = 0
    bathrooms: float = 0.0
    squareFeet: float = 0.0
    lotSize: float = 0.0
    yearBuilt: int = 0
    propertyType: str = ""
    description: str = ""


class GenerateContentRequest(BaseModel):
    listingId: str
    propertyData: str = "{}"
    includeHighlights: bool = True
    highlightCount: int = 5
    language: str = "en-US"


class GenerateContentResponse(BaseModel):
    body: str
    highlights: list[str]


class FlaggedTerm(BaseModel):
    term: str
    reason: str


class ComplianceRequest(BaseModel):
    descriptionId: str = ""
    body: str = ""
    language: str = "en-US"


class ComplianceResponse(BaseModel):
    status: str = "Passed"
    flaggedTerms: list[FlaggedTerm] = []


class ComparableProperty(BaseModel):
    address: str
    price: float
    sqft: float
    distance: float


class CmaRequest(BaseModel):
    listingId: str
    propertyData: str = "{}"
    location: str = ""


class CmaResponse(BaseModel):
    comparableProperties: list[ComparableProperty] = []
    suggestedPriceRangeLow: float
    suggestedPriceRangeHigh: float
    marketNotes: str = ""


class SocialPost(BaseModel):
    platform: str
    content: str


class MarketingKitRequest(BaseModel):
    listingId: str
    descriptionId: str
    platforms: list[str] = []
    brandTemplateId: Optional[str] = None


class MarketingKitResponse(BaseModel):
    socialPosts: list[SocialPost] = []
    emailTemplate: str = ""


class TranslationRequest(BaseModel):
    text: str
    sourceLanguage: str = "en-US"
    targetLanguage: str = "es"
    preserveCompliance: bool = True


class TranslationResponse(BaseModel):
    translatedText: str
    detectedLanguage: str = ""
    confidence: float = 1.0
