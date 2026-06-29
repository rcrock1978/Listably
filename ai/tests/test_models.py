from shared.models import (
    PropertyData, GenerateContentRequest, ComplianceRequest, ComplianceResponse, FlaggedTerm,
    CmaResponse, ComparableProperty,
    MarketingKitRequest, TranslationRequest, TranslationResponse,
)


def test_property_data_defaults():
    p = PropertyData()
    assert p.address == ""
    assert p.price == 0.0
    assert p.bedrooms == 0


def test_property_data_from_dict():
    p = PropertyData(address="123 Main St", price=450000, bedrooms=3)
    assert p.address == "123 Main St"
    assert p.price == 450000
    assert p.bedrooms == 3


def test_generate_content_request_defaults():
    r = GenerateContentRequest(listingId="test")
    assert r.listingId == "test"
    assert r.includeHighlights is True
    assert r.highlightCount == 5
    assert r.language == "en-US"


def test_compliance_request_defaults():
    r = ComplianceRequest()
    assert r.language == "en-US"
    assert r.body == ""


def test_compliance_response_flag():
    r = ComplianceResponse(status="Flagged", flaggedTerms=[
        FlaggedTerm(term="test term", reason="test reason")
    ])
    assert r.status == "Flagged"
    assert len(r.flaggedTerms) == 1
    assert r.flaggedTerms[0].term == "test term"


def test_cma_response_valid():
    r = CmaResponse(
        comparableProperties=[
            ComparableProperty(address="456 Oak St", price=425000, sqft=1750, distance=0.3)
        ],
        suggestedPriceRangeLow=400000,
        suggestedPriceRangeHigh=450000,
        marketNotes="Stable market",
    )
    assert len(r.comparableProperties) == 1
    assert r.suggestedPriceRangeLow < r.suggestedPriceRangeHigh


def test_marketing_kit_request():
    r = MarketingKitRequest(
        listingId="l1", descriptionId="d1",
        platforms=["facebook", "instagram"],
    )
    assert len(r.platforms) == 2
    assert r.brandTemplateId is None


def test_translation_request():
    r = TranslationRequest(text="Hello", sourceLanguage="en", targetLanguage="es")
    assert r.text == "Hello"
    assert r.preserveCompliance is True


def test_translation_response():
    r = TranslationResponse(translatedText="Hola", detectedLanguage="en", confidence=0.95)
    assert r.translatedText == "Hola"
    assert r.confidence == 0.95
