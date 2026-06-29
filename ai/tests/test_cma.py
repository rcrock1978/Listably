import json

from fastapi.testclient import TestClient
from main import app

client = TestClient(app)


def test_cma_generates_comparables():
    response = client.post("/api/v1/cma/generate", json={
        "listingId": "cma-1",
        "propertyData": json.dumps({
            "address": "123 Main St",
            "city": "Austin",
            "state": "TX",
            "price": 475000,
            "bedrooms": 3,
            "bathrooms": 2,
            "squareFeet": 1800,
            "yearBuilt": 2015,
        }),
        "location": "Austin, TX",
    })
    assert response.status_code == 200
    data = response.json()
    assert "comparableProperties" in data
    assert len(data["comparableProperties"]) > 0
    assert data["suggestedPriceRangeLow"] > 0
    assert data["suggestedPriceRangeHigh"] > data["suggestedPriceRangeLow"]
    assert len(data["marketNotes"]) > 20


def test_cma_with_minimal_data():
    response = client.post("/api/v1/cma/generate", json={
        "listingId": "cma-2",
        "propertyData": "{}",
        "location": "",
    })
    assert response.status_code == 200
    data = response.json()
    assert "comparableProperties" in data
    assert "marketNotes" in data


def test_cma_comparable_structure():
    response = client.post("/api/v1/cma/generate", json={
        "listingId": "cma-3",
        "propertyData": json.dumps({"price": 500000, "squareFeet": 2000}),
        "location": "Denver, CO",
    })
    assert response.status_code == 200
    data = response.json()
    for comp in data["comparableProperties"]:
        assert "address" in comp
        assert "price" in comp
        assert "sqft" in comp
        assert "distance" in comp


def test_cma_price_range_consistency():
    response = client.post("/api/v1/cma/generate", json={
        "listingId": "cma-4",
        "propertyData": json.dumps({"price": 600000, "bedrooms": 4, "bathrooms": 3}),
        "location": "Seattle, WA",
    })
    assert response.status_code == 200
    data = response.json()
    assert data["suggestedPriceRangeLow"] < data["suggestedPriceRangeHigh"]
    assert data["suggestedPriceRangeLow"] > 0

