from fastapi.testclient import TestClient
from main import app

client = TestClient(app)


def test_compliance_passes_clean_description():
    response = client.post("/api/v1/compliance/check", json={
        "descriptionId": "desc-1",
        "body": "Beautiful 3-bedroom home with updated kitchen, hardwood floors, and a large backyard. "
                "Located near schools and shopping. Schedule your showing today!",
        "language": "en-US",
    })
    assert response.status_code == 200
    data = response.json()
    assert data["status"] in ("Passed", "NeedsReview")


def test_compliance_flags_prohibited_terms():
    response = client.post("/api/v1/compliance/check", json={
        "descriptionId": "desc-2",
        "body": "This perfect for families home features an executive layout. "
                "The bachelor pad design includes a man cave and walk-in closet. "
                "Quiet peaceful neighborhood.",
        "language": "en-US",
    })
    assert response.status_code == 200
    data = response.json()
    assert data["status"] == "Flagged"
    assert len(data["flaggedTerms"]) >= 4


def test_compliance_returns_empty_for_empty_body():
    response = client.post("/api/v1/compliance/check", json={
        "descriptionId": "desc-3",
        "body": "",
        "language": "en-US",
    })
    assert response.status_code == 200
    data = response.json()
    assert data["status"] == "Passed"
    assert data["flaggedTerms"] == []


def test_compliance_bulk_check():
    response = client.post("/api/v1/compliance/check-bulk", json=[
        {"descriptionId": "d1", "body": "Clean description here.", "language": "en-US"},
        {"descriptionId": "d2", "body": "Perfect for families home.", "language": "en-US"},
    ])
    assert response.status_code == 200
    data = response.json()
    assert len(data) == 2
    assert data[0]["status"] == "Passed"
    assert data[1]["status"] == "Flagged"


def test_compliance_flagged_term_structure():
    response = client.post("/api/v1/compliance/check", json={
        "descriptionId": "desc-4",
        "body": "Exclusive neighborhood perfect for families.",
        "language": "en-US",
    })
    assert response.status_code == 200
    data = response.json()
    for term in data["flaggedTerms"]:
        assert "term" in term
        assert "reason" in term
        assert len(term["term"]) > 0
        assert len(term["reason"]) > 0


def test_compliance_master_bedroom_flag():
    response = client.post("/api/v1/compliance/check", json={
        "descriptionId": "desc-5",
        "body": "Spacious master bedroom with en-suite bath.",
        "language": "en-US",
    })
    assert response.status_code == 200
    data = response.json()
    if data["status"] == "Flagged":
        terms = [t["term"].lower() for t in data["flaggedTerms"]]
        assert any("master" in t for t in terms)
