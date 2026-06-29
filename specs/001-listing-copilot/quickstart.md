# Quickstart: Listing Copilot

End-to-end validation scenarios that prove the feature works.

## Prerequisites

- .NET 9 SDK
- Docker (for PostgreSQL, Redis, and the Python AI service stub)
- The repo cloned and at the repository root

## Setup

```bash
# Start local dependencies
docker compose up -d postgres redis

# Run database migrations
dotnet ef database update -p src/Infrastructure -s src/WebApi

# Start the API
dotnet run --project src/WebApi
```

The API is available at `http://localhost:5000`. Scalar UI at
`http://localhost:5000/scalar/v1`.

## Validation Scenarios

### 1. Ingestion → Description → Compliance → Publish (Happy Path)

```bash
# 1a. Import a listing
curl -X POST http://localhost:5000/api/v1/listings/import \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "externalMlsId": "MLS-001",
    "propertyData": {
      "address": "123 Main St",
      "city": "Springfield",
      "state": "IL",
      "zip": "62701",
      "price": 450000,
      "bedrooms": 3,
      "bathrooms": 2,
      "squareFeet": 1800,
      "yearBuilt": 2005
    }
  }'
# Expected: 201 with listing ID and state "Ingested"

# 1b. Generate description
curl -X POST http://localhost:5000/api/v1/listings/$LISTING_ID/descriptions/generate \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{"includeHighlights": true, "highlightCount": 5}'
# Expected: 201 with description body and 5 highlights

# 1c. Run compliance check
curl -X POST http://localhost:5000/api/v1/listings/$LISTING_ID/compliance/check \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{"descriptionId": "$DESC_ID"}'
# Expected: 201 with status "Passed" or "Flagged"

# 1d. Get listing to verify transitions
curl http://localhost:5000/api/v1/listings/$LISTING_ID \
  -H "Authorization: Bearer $TOKEN"
# Expected: 200 with state reflecting current lifecycle position
```

### 2. Compliance Flag → Revision

```bash
# 2a. Find flagged content
curl -X POST http://localhost:5000/api/v1/listings/$LISTING_ID/compliance/check \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{"descriptionId": "$DESC_ID"}'
# Expected: status "Flagged" with flaggedTerms array

# 2b. Request auto-revision
curl -X POST http://localhost:5000/api/v1/listings/$LISTING_ID/descriptions/$DESC_ID/revise \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{"mode": "auto", "complianceCheckId": "$CHECK_ID"}'
# Expected: 201 with new version, source "AutoRevised"

# 2c. Verify version increment
curl http://localhost:5000/api/v1/listings/$LISTING_ID \
  -H "Authorization: Bearer $TOKEN"
# Expected: descriptions array includes both version IDs
```

### 3. CMA Draft Generation

```bash
curl -X POST http://localhost:5000/api/v1/listings/$LISTING_ID/cma/generate \
  -H "Authorization: Bearer $TOKEN"
# Expected: 201 with comparableProperties array and price ranges
```

### 4. Marketing Kit Assembly

```bash
curl -X POST http://localhost:5000/api/v1/listings/$LISTING_ID/marketing/build \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "descriptionId": "$DESC_ID",
    "platforms": ["facebook", "instagram"]
  }'
# Expected: 201 with social posts and email template
```

### 5. Multi-Tenant Isolation

```bash
# Authenticate as Agent A (tenant A)
curl http://localhost:5000/api/v1/listings \
  -H "Authorization: Bearer $TOKEN_A"
# Expected: only Agent A's listings

# Authenticate as Agent B (tenant B)
curl http://localhost:5000/api/v1/listings \
  -H "Authorization: Bearer $TOKEN_B"
# Expected: only Agent B's listings (different from A)
```

### 6. Error Handling

```bash
# Invalid MLS data (missing required fields)
curl -X POST http://localhost:5000/api/v1/listings/import \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{"externalMlsId": ""}'
# Expected: 400 with RFC 7807 problem-detail identifying missing fields

# Duplicate MLS ID
# Expected: 409 Conflict with duplicate indication

# Unauthenticated request
curl http://localhost:5000/api/v1/listings \
  -H "Authorization: Bearer INVALID_TOKEN"
# Expected: 401
```

## UI Validation

### 7. Web UI Dashboard Flow

```bash
# Open the UI in a browser
open http://localhost:5000
```

**Expected flow**:
1. Dashboard loads with "My Listings" heading and "+ Import Listing" button
2. If no listings exist, an empty-state message is shown
3. Click "+ Import Listing" → modal form with MLS ID, address, price, beds/baths, sqft, year built fields
4. Fill in MLS ID = "UI-DEMO-001", address = "456 Oak St", price = 450000, etc.
5. Submit → modal closes → new listing card appears in the grid with "Ingested" badge
6. Click the listing card → detail page loads with property info and action tabs
7. Click "Generate Description" → description and 5 highlights appear inline
8. Click "Check Compliance" → compliance tab activates showing result
9. Click "Generate CMA" → CMA tab shows comparable properties and price range
10. Click "Build Marketing Kit" → marketing tab shows social posts and email template
11. Switch tabs freely between Description, Compliance, CMA, Marketing Kit
12. Navigate back to Dashboard via "Back to Listings" or top nav

## Expected Outcomes

| Scenario | Success Signal |
|----------|----------------|
| Happy path ingestion → publish | All API calls return 2xx; listing state progresses through lifecycle |
| Compliance flag + revision | Flagged terms detected; auto-revision produces cleaner version |
| CMA generation | Structured analysis returned with comparables and price range |
| Marketing kit | Social posts + email template returned |
| Multi-tenant isolation | Each agent sees only their own listings |
| Error handling | Proper HTTP status codes and problem-detail bodies |
| Web UI dashboard | Full CRUD workflow via browser: import → describe → compliance → CMA → marketing kit |
