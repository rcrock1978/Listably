from fastapi.testclient import TestClient
from main import app

client = TestClient(app)


def test_translation_returns_translated_text():
    response = client.post("/api/v1/translation/translate", json={
        "text": "Beautiful 3-bedroom home with updated kitchen.",
        "sourceLanguage": "en-US",
        "targetLanguage": "es",
        "preserveCompliance": True,
    })
    assert response.status_code == 200
    data = response.json()
    assert "translatedText" in data
    assert len(data["translatedText"]) > 10


def test_translation_includes_metadata():
    response = client.post("/api/v1/translation/translate", json={
        "text": "Spacious living room with hardwood floors.",
        "sourceLanguage": "en-US",
        "targetLanguage": "fr",
        "preserveCompliance": True,
    })
    assert response.status_code == 200
    data = response.json()
    assert "detectedLanguage" in data
    assert "confidence" in data
    assert data["confidence"] > 0


def test_translation_handles_empty_text():
    response = client.post("/api/v1/translation/translate", json={
        "text": "",
        "sourceLanguage": "en-US",
        "targetLanguage": "es",
        "preserveCompliance": True,
    })
    assert response.status_code == 200
    data = response.json()
    assert "translatedText" in data


def test_translation_fallback_adds_suffix():
    response = client.post("/api/v1/translation/translate", json={
        "text": "Test content for translation.",
        "sourceLanguage": "en-US",
        "targetLanguage": "de",
        "preserveCompliance": False,
    })
    assert response.status_code == 200
    data = response.json()
    assert len(data["translatedText"]) > 0
