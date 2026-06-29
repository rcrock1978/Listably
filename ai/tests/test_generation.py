import json

from fastapi.testclient import TestClient
from main import app

client = TestClient(app)


def test_generate_returns_body_and_highlights():
    response = client.post("/api/v1/generation/generate", json={
        "listingId": "test-123",
        "propertyData": json.dumps({
            "address": "123 Main St",
            "city": "Springfield",
            "state": "IL",
            "price": 450000,
            "bedrooms": 3,
            "bathrooms": 2,
            "squareFeet": 1800,
            "yearBuilt": 2005,
        }),
        "includeHighlights": True,
        "highlightCount": 3,
        "language": "en-US",
    })
    assert response.status_code == 200
    data = response.json()
    assert "body" in data
    assert len(data["body"]) > 50
    assert "highlights" in data
    assert len(data["highlights"]) <= 3
    assert len(data["highlights"]) > 0


def test_generate_with_minimal_data():
    response = client.post("/api/v1/generation/generate", json={
        "listingId": "test-456",
        "propertyData": "{}",
        "includeHighlights": True,
        "highlightCount": 5,
        "language": "en-US",
    })
    assert response.status_code == 200
    data = response.json()
    assert "body" in data
    assert len(data["body"]) > 20
    assert "highlights" in data
    assert len(data["highlights"]) > 0


def test_generate_respects_highlight_count_cap():
    response = client.post("/api/v1/generation/generate", json={
        "listingId": "test-789",
        "propertyData": json.dumps({"bedrooms": 4, "bathrooms": 3, "squareFeet": 2400}),
        "includeHighlights": True,
        "highlightCount": 20,
        "language": "en-US",
    })
    assert response.status_code == 200
    data = response.json()
    assert len(data["highlights"]) <= 10


def test_generate_fair_housing_safe_output():
    response = client.post("/api/v1/generation/generate", json={
        "listingId": "test-fair",
        "propertyData": json.dumps({
            "address": "456 Oak Ave",
            "city": "Portland",
            "state": "OR",
            "price": 350000,
            "bedrooms": 2,
            "bathrooms": 1,
            "squareFeet": 1000,
        }),
        "includeHighlights": True,
        "highlightCount": 3,
        "language": "en-US",
    })
    assert response.status_code == 200
    data = response.json()
    body_lower = data["body"].lower()
    prohibited = ["perfect for families", "executive", "bachelor pad", "man cave"]
    for term in prohibited:
        assert term not in body_lower, f"Found prohibited term: {term}"

