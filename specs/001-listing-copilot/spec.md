# Feature Specification: Listing Copilot

**Feature Branch**: `001-listing-copilot`

**Created**: 2026-06-29

**Status**: Draft

**Input**: User description: `PRD for Listably — a listing copilot that writes descriptions, comps, and marketing from MLS + photos.`

## Clarifications

### Session 2026-06-29

- Q: Should user roles beyond real estate agents (brokerage marketing leads, transaction coordinators) be in scope? → A: Yes — all three personas are in scope from the start for auth and data model, even if MVP features target agents first.
- Q: How do agents provide MLS data to the system? → A: Manual entry (forms or paste) + photo upload for MVP; MLS API integration post-MVP.
- Q: What listing lifecycle states should the system support? → A: Full lifecycle — ingested → content prepared → compliance checked → published, plus revision tracking, archived/removed states, and version history.
- Q: How do content revision cycles work after compliance flags? → A: Auto-revision first attempt, then agent can manually edit and re-check; each revision creates a new version.
- Q: How are brand templates managed — per-agent, per-brokerage, or per-listing? → A: Brokerage-level brand templates inherited by agents; agents can override per listing.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - MLS & Photo Ingestion (Priority: P1)

A real estate agent imports property data from MLS alongside listing photos.
The system ingests the data and makes it available for content generation,
compliance checks, and marketing kit assembly.

**Why this priority**: All downstream capabilities depend on ingesting listing
data first. Without this story, nothing else can be demonstrated.

**Independent Test**: A real estate agent can upload a set of MLS data fields
and listing photos through the system and confirm the data is stored and
retrievable. The listing data can be viewed immediately after ingestion.

**Acceptance Scenarios**:

1. **Given** a real estate agent with valid credentials, **When** they enter
   MLS listing data (property details, address, price, broker info) via web
   form or structured paste along with listing photos, **Then** the system
   confirms successful ingestion and the listing appears in the agent's
   listing dashboard.
2. **Given** an ingestion request with incomplete or invalid MLS data,
   **When** the system processes it, **Then** the agent receives a clear error
   identifying which fields are missing or invalid, and no partial data is
   stored.

---

### User Story 2 - Description & Highlights Generation (Priority: P1)

A real estate agent requests a property description and key highlights for a
listing they have already ingested. The system generates copy that factually
reflects all non-omitted MLS data fields (no hallucinated features), follows
professional real-estate copy conventions, and is suitable for listing
websites and brochures.

**Why this priority**: Description writing is the most time-consuming manual
task for agents — this is the core value proposition.

**Independent Test**: An agent with an ingested listing can request a
description and highlights, receive them within 30 seconds, and copy them
for immediate use.

**Acceptance Scenarios**:

1. **Given** an ingested listing with MLS data and photos, **When** the agent
   requests a description, **Then** the system returns a complete, readable
   property description that accurately reflects the listing data.
2. **Given** an ingested listing, **When** the agent requests key highlights,
   **Then** the system returns 3-5 bullet-point highlights covering the most
   notable features of the property.
3. **Given** a listing with no photos, **When** the agent requests a
   description, **Then** the system still generates a text-only description
   from the MLS data.

---

### User Story 3 - Fair-Housing Compliance Check (Priority: P1)

Before publishing any listing content, the system checks it against the US
Fair Housing Act (42 U.S.C. §§ 3601–3619) prohibited categories (race, color,
religion, sex, familial status, national origin, disability) and flags any
terms or phrases that imply preference, discrimination, or exclusion based on
those categories. The agent reviews flagged content and can request revisions.

**Why this priority**: Fair-housing compliance is a legal requirement and the
primary differentiator from basic listing tools. Non-compliance carries
significant liability.

**Independent Test**: An agent can submit any generated description to the
compliance check and receive a pass/fail result with specific flagged terms
if any are found.

**Acceptance Scenarios**:

1. **Given** a generated description, **When** the agent runs a compliance
   check, **Then** the system either confirms the description passes or flags
   specific terms or phrases that may violate fair-housing regulations.
2. **Given** a flagged description, **When** the agent requests an automated
   revision, **Then** the system produces a revised version that removes or
   replaces the flagged content while preserving the description's quality and
   accuracy.
3. **Given** a flagged or unsatisfactory description, **When** the agent makes
   manual edits and re-submits for compliance checking, **Then** the system
   re-checks the edited version and each revision is saved as a distinct
   version with audit trail.
4. **Given** any description, **When** the compliance check runs, **Then** the
   result is logged with a timestamp for audit purposes.

---

### User Story 4 - Comparable-Market Analysis Draft (Priority: P2)

A real estate agent requests a draft comparable-market analysis (CMA) for an
ingested listing. The system pulls comparable sold and active listings from
its own ingested listing database to produce a market analysis. External MLS
data integration for CMA is deferred post-MVP (same timeline as MLS API
integration).

**Why this priority**: CMA drafting adds significant value for client
presentations and pricing decisions, but is less time-sensitive than the core
description workflow.

**Independent Test**: An agent with an ingested listing can request a CMA
draft and receive a structured market analysis with comparable properties
and a suggested price range.

**Acceptance Scenarios**:

1. **Given** an ingested listing with location and property details, **When**
   the agent requests a CMA draft, **Then** the system returns a structured
   analysis including comparable properties and a suggested price range.
2. **Given** insufficient comparable data in the area, **When** the agent
   requests a CMA, **Then** the system notes the limited data and provides
   the best available comparison.

---

### User Story 5 - Social & Email Marketing Kit (Priority: P2)

An agent requests a marketing kit for a listing. The system assembles
ready-to-use social media posts (for common platforms) and an email
template that the agent can customize and send.

**Why this priority**: A full marketing kit increases the value delivered per
listing, but the core description and compliance features must ship first.

**Independent Test**: An agent with a compliant description can request a
marketing kit and receive downloadable social posts and an email template
for that listing.

**Acceptance Scenarios**:

1. **Given** a listing with an approved description, **When** the agent
   requests a marketing kit, **Then** the system returns social media posts
   (for at least two platforms) and an email template featuring the listing.
2. **Given** a brokerage with brand templates configured (colors, logo, fonts),
   **When** an agent from that brokerage requests a marketing kit, **Then**
   the generated assets reflect the brokerage brand by default.
3. **Given** an agent who has set per-listing brand overrides, **When** they
   request a marketing kit for that listing, **Then** the assets use the
   overridden brand settings for that listing.

---

### User Story 6 - Multi-Language Output (Priority: P3)

An agent can request listing content in a language other than the original.
The system translates descriptions, highlights, and marketing copy into
supported languages while preserving accuracy and fair-housing compliance.

**Why this priority**: Multi-language support expands market reach but adds
significant complexity. It is deferred until the core experience is solid.

**Independent Test**: An agent with an English-language listing can request a
Spanish version and receive a complete, compliant description in Spanish.

**Acceptance Scenarios**:

1. **Given** an approved English description, **When** the agent requests a
   Spanish version, **Then** the system returns a complete description in
   Spanish that accurately conveys the same information.
2. **Given** a multi-language output, **When** the compliance check runs on
   it, **Then** fair-housing standards are applied in the target language's
   cultural context.

### User Story 7 - Web Dashboard & Listing Management (Priority: P1)

An agent accesses the system through a web-based dashboard. They can view
their listings, ingest new property data, generate descriptions, run compliance
checks, request CMAs, and assemble marketing kits — all through a single-page
application that communicates with the API.

**Why this priority**: The API alone is unusable for non-technical agents.
A functional UI is essential for the product to deliver value.

**Independent Test**: An agent can log in, see their listings dashboard,
click through to a listing, and perform the ingestion → description →
compliance check flow entirely through the browser.

**Acceptance Scenarios**:

1. **Given** an authenticated agent, **When** they navigate to the dashboard,
   **Then** they see a list of their listings with state, MLS ID, and creation
   date.
2. **Given** an agent on the dashboard, **When** they click "Import Listing",
   **Then** they see a form to enter MLS data and upload photos, and upon
   submission the new listing appears in their list.
3. **Given** an agent viewing a listing detail page, **When** they click
   "Generate Description", **Then** the description and highlights appear
   inline without a page reload.
4. **Given** an agent with a generated description, **When** they click
   "Check Compliance", **Then** the compliance result (pass/flag) is displayed
   with any flagged terms highlighted.
5. **Given** a compliant listing, **When** the agent clicks "Build Marketing
   Kit" or "Generate CMA", **Then** the generated assets are displayed with
   download options.

### Edge Cases

- What happens when the MLS data contains missing fields required for
  generation? The system should generate content from available data and
  note omitted sections.
- How does the system handle corrupt or unreadable photo uploads? Invalid
  images should be rejected with a clear message, and the listing should
  still be ingestible with MLS data alone.
- What happens when the compliance check cannot determine if a phrase is
  a violation? The system should flag it for human review rather than
  passing it silently.
- How does the system behave with very large listings (100+ photos)?
  Ingestion should succeed with clear progress feedback; generation should
  use a representative sample.

## Requirements *(mandatory)*

### Functional Requirements

- **REQ-MSP12-001**: System MUST allow agents to submit MLS property data
  and listing photos for ingestion.
- **REQ-MSP12-002**: System MUST validate MLS data completeness and return
  clear error messages for missing or invalid fields.
- **REQ-MSP12-003**: System MUST generate property descriptions from
  ingested MLS data and photos.
- **REQ-MSP12-004**: System MUST generate key highlights (3-5 bullets) for
  any ingested listing.
- **REQ-MSP12-005**: System MUST check generated content against
  fair-housing regulations and flag potential violations.
- **REQ-MSP12-006**: System MUST produce revised content that resolves
  flagged compliance issues.
- **REQ-MSP12-007**: System MUST log all compliance check results with
  timestamps for audit.
- **REQ-MSP12-008**: System MUST produce a CMA draft with comparable
  properties and a suggested price range.
- **REQ-MSP12-009**: System MUST assemble a marketing kit including social
  media posts and email templates for a listing.
- **REQ-MSP12-010**: System MUST support generation of listing content in
  at least one language beyond the source language.
- **REQ-MSP12-011**: System MUST preserve fair-housing compliance across
  all generated and translated content.
- **REQ-MSP12-012**: System MUST allow agents to view and retrieve all
  generated content per listing.
- **REQ-MSP12-013**: System MUST handle listings with only MLS data (no
  photos) and generate text-only descriptions.
- **REQ-MSP12-014**: System MUST clearly report ingestion errors, partial
  data, and cases where generation was limited by missing inputs.
- **REQ-MSP12-015**: System MUST distinguish at least three user roles (agent,
  marketing lead, transaction coordinator) with different access levels and
  feature visibility.
- **REQ-MSP12-016**: System MUST track each listing through a defined
  lifecycle (ingested → content prepared → compliance checked → published)
  with archived/removed terminal states, revision history, and versioning.
- **REQ-MSP12-017**: System MUST provide a web-based single-page application
  UI that allows agents to perform all listing workflows (ingestion,
  description generation, compliance check, CMA, marketing kit assembly)
  through a browser interface.

### Key Entities

- **Listing**: A property record with MLS data fields, associated photos,
  lifecycle state (ingested → content prepared → compliance checked →
  published; archived/removed terminal states), revision history, and version
  tracking. The core entity that all generation and analysis revolves around.
- **Agent Account**: A user profile representing a real estate agent, marketing
  lead, or transaction coordinator with associated role, brokerage
  affiliation, subscription status, and access to listings.
- **Brand Template**: Brokerage-level brand configuration (colors, logo, fonts)
  inherited by all agents in that brokerage, with optional per-listing
  overrides.
- **Description**: Generated copy for a listing, with version tracking for
  each revision cycle. May exist in multiple variants or languages.
- **Compliance Check**: A record of a fair-housing review for a piece of
  content, including pass/fail result, flagged terms, and timestamp.
- **Marketing Kit**: A bundle of social posts, email templates, and
  optionally other assets generated for a listing.
- **CMA Draft**: A comparable-market analysis document with comparable
  properties and pricing analysis.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Agents can complete listing ingestion to generated description
  in under 3 minutes for a listing with photos.
- **SC-002**: Descriptions and highlights are generated in under 30 seconds
  from the moment the agent requests them.
- **SC-003**: At least 90% of generated descriptions pass the fair-housing
  compliance check without requiring revision.
- **SC-004**: Compliance checks complete in under 10 seconds (see
  REQ-MSP12-007 for audit trail requirements).
- **SC-005**: Agents can produce a marketable listing package (description +
  highlights + compliance check) in under 5 minutes total, compared to an
  estimated 30+ minutes doing it manually.
- **SC-006**: The system supports at least 100 concurrent agents with p95
  latency staying within 1.5× of baseline for all endpoints and zero
  increase in error rate.
- **SC-007**: Compliance check false positive rate (content flagged that
  a human reviewer confirms is fine) is below 5%.
- **SC-008**: Multi-language outputs maintain ≥80% bilingual reviewer
  agreement (or automated BLEU ≥ 0.6) and pass the same fair-housing
  compliance checks as source-language outputs.

## Assumptions

- Agents have stable internet connectivity and a modern web browser.
- MLS data is entered manually via web forms or structured paste for MVP;
  automated MLS API integration is deferred post-MVP.
- MLS data is provided in a structured format (standard fields, not
  free-text).
- Listing photos are standard image formats (JPEG, PNG).
- The number of initial users is in the range of tens to hundreds, scaling
  to thousands over time.
- Fair-housing regulations refer to US federal Fair Housing Act as the
  baseline; additional state/local rules are a future enhancement.
- Agents are responsible for final review and publishing of all generated
  content; the system provides drafts and compliance checks, not legal
  certification.
- Multi-language support initially targets Spanish as the first additional
  language.
- A web-based UI is provided for agent workflows, served as a single-page
  application from the WebApi project. No native mobile app is in scope.
