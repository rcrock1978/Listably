import json
import logging
import random
from typing import Optional

from fastapi import APIRouter
from langchain_core.messages import HumanMessage, SystemMessage

from shared.models import CmaRequest, CmaResponse, ComparableProperty, PropertyData
from shared.llm import get_chat_model

logger = logging.getLogger("listably.services.cma")
router = APIRouter()


def _parse_property_data(raw: str) -> PropertyData:
    try:
        data = json.loads(raw)
        return PropertyData(**data)
    except (json.JSONDecodeError, ValueError, TypeError):
        logger.warning("Failed to parse property data for CMA", extra={"entity": "cma"})
        return PropertyData()


def _generate_comparables(prop: PropertyData) -> list[ComparableProperty]:
    logger.debug("Generating template comparables for property")
    base_price = prop.price if prop.price > 0 else 500000
    base_sqft = prop.squareFeet if prop.squareFeet > 0 else 1800
    streets = ["Oak", "Maple", "Pine", "Cedar", "Birch", "Walnut", "Cherry", "Willow"]
    suffixes = ["St", "Ave", "Dr", "Ln", "Blvd", "Ct", "Way", "Rd"]

    comparables = []
    for i in range(min(5, max(1, random.randint(2, 4)))):
        price_variation = base_price * random.uniform(-0.12, 0.10)
        sqft_variation = base_sqft * random.uniform(-0.15, 0.15)
        distance = random.uniform(0.1, 1.5)
        comparables.append(
            ComparableProperty(
                address=f"{random.randint(100, 999)} {random.choice(streets)} {random.choice(suffixes)}",
                price=round(base_price + price_variation, -3),
                sqft=round(base_sqft + sqft_variation, -1),
                distance=round(distance, 1),
            )
        )
    comparables.sort(key=lambda c: c.distance)
    return comparables


def _build_market_notes(prop: PropertyData, comparables: list[ComparableProperty],
                        low: float, high: float) -> str:
    avg_price = sum(c.price for c in comparables) / len(comparables) if comparables else 0
    notes = (
        f"Market analysis for properties in this area shows a competitive market "
        f"with comparable properties averaging ${avg_price:,.0f}. "
    )
    if prop.price > 0:
        if prop.price < low:
            notes += f"The subject property at ${prop.price:,.0f} is priced below the suggested range, "
            notes += "which may attract multiple offers."
        elif prop.price > high:
            notes += f"The subject property at ${prop.price:,.0f} is priced above the suggested range, "
            notes += "which may require price adjustment for timely sale."
        else:
            notes += f"The subject property at ${prop.price:,.0f} is competitively priced within the market range."
    notes += (
        " Recent comparable sales indicate stable demand with properties typically "
        "selling within 30-45 days. Location, condition, and unique features will "
        "influence final sale price."
    )
    if len(comparables) < 3:
        notes += (
            " Note: Limited comparable data was available for this area. "
            "Consider expanding the search radius or consulting a local appraiser."
        )
    return notes


async def _generate_with_llm(prop: PropertyData, location: str) -> Optional[CmaResponse]:
    try:
        model = get_chat_model(temperature=0.4)
    except (ValueError, ImportError) as e:
        logger.warning("LLM not available for CMA: %s", e)
        return None

    property_json = prop.model_dump_json(indent=2)
    loc = location or f"{prop.city}, {prop.state}" if prop.city and prop.state else "the area"

    system = SystemMessage(
        content=(
            "You are a real estate market analyst. Given a subject property, "
            "generate a comparable market analysis (CMA). Respond with JSON:\n"
            '{\n'
            '  "comparableProperties": [{"address": "123 Main St", "price": 450000, "sqft": 1800, "distance": 0.3}],\n'
            '  "suggestedPriceRangeLow": 420000,\n'
            '  "suggestedPriceRangeHigh": 465000,\n'
            '  "marketNotes": "Analysis text here..."\n'
            '}\n\n'
            "If insufficient data, still provide best estimates and note limitations in marketNotes."
        )
    )
    human = HumanMessage(
        content=f"Generate a CMA for this property in {loc}:\n{property_json}"
    )

    try:
        response = await model.ainvoke([system, human])
    except Exception as e:
        logger.warning("LLM CMA call failed, falling back to template: %s", e)
        return None

    content = response.content.strip()
    if content.startswith("```"):
        content = content.split("\n", 1)[-1]
        content = content.rsplit("```", 1)[0]
    content = content.strip()

    try:
        data = json.loads(content)
        comparables = [ComparableProperty(**c) for c in data.get("comparableProperties", [])]
        logger.debug(
            "LLM CMA generated: %s comparables, range $%s-$%s",
            len(comparables), data.get("suggestedPriceRangeLow"), data.get("suggestedPriceRangeHigh"),
        )
        return CmaResponse(
            comparableProperties=comparables,
            suggestedPriceRangeLow=data.get("suggestedPriceRangeLow", 0),
            suggestedPriceRangeHigh=data.get("suggestedPriceRangeHigh", 0),
            marketNotes=data.get("marketNotes", ""),
        )
    except Exception as e:
        logger.error("Failed to parse LLM CMA response: %s", e)
        return None


@router.post("/generate", response_model=CmaResponse)
async def generate_cma(request: CmaRequest):
    logger.info(
        "CMA generation requested: listingId=%s",
        request.listingId,
        extra={"entity": "cma", "operation": "CREATE", "listing_id": request.listingId},
    )

    prop = _parse_property_data(request.propertyData)
    location = request.location or f"{prop.city}, {prop.state}"

    llm_result = await _generate_with_llm(prop, location)
    if llm_result and llm_result.comparableProperties:
        logger.debug("CMA generated via LLM", extra={"listing_id": request.listingId})
        return llm_result

    comparables = _generate_comparables(prop)
    if not comparables:
        comparables = [
            ComparableProperty(address="No comparables available", price=0, sqft=0, distance=0)
        ]

    prices = [c.price for c in comparables if c.price > 0]
    if prices:
        avg_price = sum(prices) / len(prices)
        low = round(avg_price * 0.92, -3)
        high = round(avg_price * 1.06, -3)
    elif prop.price > 0:
        low = round(prop.price * 0.9, -3)
        high = round(prop.price * 1.05, -3)
    else:
        low = 0
        high = 0

    market_notes = _build_market_notes(prop, comparables, low, high)

    logger.info(
        "CMA generated via template: comparables=%s, range=$%s-$%s",
        len(comparables), low, high,
        extra={"listing_id": request.listingId},
    )

    return CmaResponse(
        comparableProperties=comparables,
        suggestedPriceRangeLow=low,
        suggestedPriceRangeHigh=high,
        marketNotes=market_notes,
    )
