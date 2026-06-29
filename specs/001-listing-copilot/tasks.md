---

description: "Task list for Listing Copilot feature implementation"

---

# Tasks: Listing Copilot

**Input**: Design documents from `specs/001-listing-copilot/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/

**Tests**: Not explicitly requested in spec. Implementation tasks include basic
validation coverage inline.

**Organization**: Tasks grouped by user story for independent implementation.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: User story label (US1-US6)
- Include exact file paths in descriptions

## Path Conventions

- **.NET API**: `src/Domain/`, `src/Application/`, `src/Infrastructure/`, `src/WebApi/`
- **Python AI service**: `ai/services/`, `ai/rag/`, `ai/agents/`, `ai/mcp_server/`, `ai/evals/`
- **Tests**: `tests/`
- **Infrastructure**: `infra/docker/`, `infra/k8s/`, `infra/terraform/`, `infra/pipelines/`

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Project initialization, solution scaffolding, and base configuration.

- [X] T001 Create multi-project .NET solution with Domain, Application, Infrastructure, WebApi projects
- [X] T002 [P] Create Python AI service scaffold with FastAPI, project structure under `ai/`
- [X] T003 [P] Create Docker setup: multi-stage Dockerfiles for .NET API, Python AI service; docker-compose.yml with PostgreSQL, Redis
- [X] T004 [P] Create .editorconfig, Directory.Build.props with analyzers, and NuGet package references
- [X] T005 [P] Create CI/CD pipeline scaffold in `infra/pipelines/` (GitHub Actions: restore → build → test → container build)
- [X] T006 [P] Configure Serilog + OpenTelemetry in `src/WebApi/Program.cs` with structured logging and health checks at `/health`

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure that MUST be complete before ANY user story.

**⚠️ CRITICAL**: No user story work can begin until this phase is complete.

[X] T007 Create base AuditableEntity (CreatedOn, UpdatedOn) and AuditInterceptor in `src/Domain/Common/` and `src/Infrastructure/Persistence/Interceptors/`
[X] T008 [P] Create Result<T> pattern and Error types in `src/Domain/Common/` or `src/Application/Common/Models/`
[X] T009 [P] Configure EF Core with PostgreSQL (AppDbContext, Npgsql, migrations) in `src/Infrastructure/Persistence/`
[X] T010 [P] Implement MediatR pipeline behaviors: ValidationBehavior, LoggingBehavior, TransactionBehavior in `src/Application/Common/Behaviors/`
[X] T011 [P] Implement multi-tenancy: TenantId column convention, Row-Level Security setup, ITenantService in `src/Infrastructure/Persistence/`
[X] T012 [P] Create AgentAccount entity and EF Core configuration in `src/Domain/Entities/` and `src/Infrastructure/Persistence/Configurations/`
[X] T013 [P] Implement authentication middleware (JWT Bearer, OIDC setup) in `src/WebApi/Middleware/` and `src/Infrastructure/Auth/`
[X] T014 [P] Setup Redis caching infrastructure in `src/Infrastructure/Caching/`
[X] T015 [P] Create MassTransit messaging setup with outbox pattern in `src/Infrastructure/Messaging/`
[X] T016 [P] Create the Listing entity (state machine, TenantId, PropertyData jsonb, version) and EF config in `src/Domain/Entities/Listing.cs` and `src/Infrastructure/Persistence/Configurations/`
[X] T017 [P] Create photo storage abstraction and blob adapter (local FS for dev) in `src/Infrastructure/Storage/`

**Checkpoint**: Foundation ready — user story implementation can begin.

---

## Phase 3: User Story 1 — MLS & Photo Ingestion (Priority: P1) 🎯 MVP

**Goal**: Agents can import MLS listing data and photos via web form or structured paste.

**Independent Test**: POST /api/v1/listings/import with valid MLS data returns
201 and listing appears on GET /api/v1/listings.

[X] T018 [P] [US1] Create ImportListing command, handler, and validator in `src/Application/Features/Listings/Import/`
[X] T019 [P] [US1] Create Listing entity repository interface in `src/Application/Common/Interfaces/IListingRepository.cs` and implementation in `src/Infrastructure/Persistence/Repositories/ListingRepository.cs`
[X] T020 [US1] Create ImportListing endpoint (POST /api/v1/listings/import) in `src/WebApi/Endpoints/Listings/ImportListingEndpoint.cs`
[X] T021 [US1] Implement photo upload handling: validate format (JPEG/PNG), reject corrupt, store via blob adapter in `src/Application/Features/Listings/Import/`
[X] T022 [P] [US1] Create GetListingById query + handler in `src/Application/Features/Listings/GetById/`
[X] T023 [P] [US1] Create ListListingsByAgent query + handler (cursor pagination) in `src/Application/Features/Listings/ListByAgent/`
[X] T024 [US1] Create GetListing and ListListings endpoints in `src/WebApi/Endpoints/Listings/`
[X] T025 [US1] Add ListingImported domain event dispatch in ImportListingHandler

**Checkpoint**: US1 independently testable — listing can be created, read, listed, and stored with photos.

---

## Phase 4: User Story 2 — Description & Highlights Generation (Priority: P1) 🎯 MVP

**Goal**: Agents can generate property descriptions and highlights from their ingested listings.

**Independent Test**: POST /api/v1/listings/{id}/descriptions/generate on an
ingested listing returns 201 with body and highlights.

[X] T026 [P] [US2] Create Description entity and EF configuration in `src/Domain/Entities/Description.cs` and `src/Infrastructure/Persistence/Configurations/`
[X] T027 [P] [US2] Create IDescriptionRepository interface + implementation in `src/Application/Common/Interfaces/` and `src/Infrastructure/Persistence/Repositories/`
[X] T028 [P] [US2] Create IContentGenerationService port interface in `src/Application/Common/Interfaces/IContentGenerationService.cs`
[X] T029 [P] [US2] Create Python AI description generation FastAPI endpoint in `ai/services/generation/generate.py`
[X] T030 [US2] Create GenerateDescription command, handler, and validator in `src/Application/Features/Descriptions/Generate/`
[X] T031 [US2] Create GenerateDescription endpoint (POST /api/v1/listings/{id}/descriptions/generate) in `src/WebApi/Endpoints/Descriptions/GenerateDescriptionEndpoint.cs`
[X] T032 [P] [US2] Create .NET Infrastructure adapter for Python AI service (HTTP/gRPC client) in `src/Infrastructure/AiServices/ContentGenerationService.cs`
[X] T033 [US2] Handle text-only generation (no photos) — degrade gracefully in GenerateDescriptionHandler
[X] T034 [US2] Add DescriptionGenerated domain event dispatch

**Checkpoint**: US2 independently testable — descriptions generate from listing data including photo-less fallback.

---

## Phase 5: User Story 3 — Fair-Housing Compliance Check (Priority: P1) 🎯 MVP

**Goal**: Agents can run compliance checks on generated descriptions and request
auto-revisions or submit manual edits.

**Independent Test**: POST /api/v1/listings/{id}/compliance/check on a
description returns pass/fail with flagged terms.

[X] T035 [P] [US3] Create ComplianceCheck entity and EF config in `src/Domain/Entities/ComplianceCheck.cs` and `src/Infrastructure/Persistence/Configurations/`
[X] T036 [P] [US3] Create IComplianceCheckRepository interface + implementation
[X] T037 [P] [US3] Create IFairHousingService port in `src/Application/Common/Interfaces/`
[X] T038 [P] [US3] Create Python compliance check service endpoint in `ai/services/compliance/check.py`
[X] T039 [US3] Create RunComplianceCheck command, handler, validator in `src/Application/Features/Compliance/RunCheck/`
[X] T040 [US3] Create RunComplianceCheck endpoint (POST /api/v1/listings/{id}/compliance/check) in `src/WebApi/Endpoints/Compliance/`
[X] T041 [P] [US3] Create ReviseDescription command (auto mode) — handler calls AI for compliant revision in `src/Application/Features/Descriptions/Revise/`
[X] T042 [P] [US3] Create ReviseDescription endpoint (POST /api/v1/listings/{id}/descriptions/{descId}/revise) in `src/WebApi/Endpoints/Descriptions/ReviseDescriptionEndpoint.cs`
[X] T043 [US3] Implement manual edit + re-check flow: accept edited body, run compliance, save new version in ReviseDescriptionHandler
[X] T044 [US3] Add compliance audit logging (ComplianceChecked event, immutable check records) in RunComplianceCheckHandler
[X] T045 [US3] Handle indeterminate compliance results (flag for human review) in compliance service

**Checkpoint**: US3 independently testable — compliance check, auto-revision, and manual edit flows all work.

---

## Phase 6: User Story 4 — Comparable-Market Analysis Draft (Priority: P2)

**Goal**: Agents can request a CMA draft with comparable properties and price range.

**Independent Test**: POST /api/v1/listings/{id}/cma/generate on an ingested
listing returns 201 with comparables and price range.

[X] T046 [P] [US4] Create CmaDraft entity and EF config in `src/Domain/Entities/CmaDraft.cs` and `src/Infrastructure/Persistence/Configurations/`
[X] T047 [P] [US4] Create ICmaDraftRepository interface + implementation
[X] T048 [P] [US4] Create ICmaService port in `src/Application/Common/Interfaces/`
[X] T049 [US4] Create GenerateCmaDraft command, handler in `src/Application/Features/Cma/GenerateDraft/`
[X] T050 [US4] Create GenerateCmaDraft endpoint (POST /api/v1/listings/{id}/cma/generate) in `src/WebApi/Endpoints/Cma/`
[X] T051 [US4] Handle insufficient comparable data — return best available with note in GenerateCmaDraftHandler

**Checkpoint**: US4 independently testable — CMA generates with proper edge case handling.

---

## Phase 7: User Story 5 — Social & Email Marketing Kit (Priority: P2)

**Goal**: Agents can assemble a marketing kit with social posts and email template
using brokerage brand templates.

**Independent Test**: POST /api/v1/listings/{id}/marketing/build with a
compliant description returns 201 with social posts and email.

[X] T052 [P] [US5] Create MarketingKit entity and EF config in `src/Domain/Entities/MarketingKit.cs` and `src/Infrastructure/Persistence/Configurations/`
[X] T053 [P] [US5] Create BrandTemplate entity and EF config in `src/Domain/Entities/BrandTemplate.cs`
[X] T054 [P] [US5] Create IMarketingKitRepository and IBrandTemplateRepository interfaces + implementations
[X] T055 [P] [US5] Create IMarketingService port in `src/Application/Common/Interfaces/`
[X] T056 [US5] Create BuildMarketingKit command, handler, validator in `src/Application/Features/Marketing/BuildKit/`
[X] T057 [US5] Create BuildMarketingKit endpoint (POST /api/v1/listings/{id}/marketing/build) in `src/WebApi/Endpoints/Marketing/`
[X] T058 [US5] Implement brand template inheritance: brokerage → per-listing override in BuildMarketingKitHandler
[X] T059 [US5] Create Python marketing kit assembly service in `ai/services/marketing/build_kit.py`

**Checkpoint**: US5 independently testable — marketing kit assembles with brand template application.

---

## Phase 8: User Story 6 — Multi-Language Output (Priority: P3)

**Goal**: Agents can request listing content in Spanish (first additional language).

**Independent Test**: POST /api/v1/listings/{id}/descriptions/generate with
language "es" returns Spanish description.

[X] T060 [P] [US6] Extend GenerateDescription command to accept language parameter in `src/Application/Features/Descriptions/Generate/`
[X] T061 [P] [US6] Create Python translation service endpoint in `ai/services/translation/translate.py`
[X] T062 [US6] Extend compliance check to run in target language cultural context in `ai/services/compliance/check.py`
[X] T063 [US6] Add multi-language output for marketing kit content in `ai/services/marketing/build_kit.py`

**Checkpoint**: US6 independently testable — Spanish content generates and passes compliance.

---

## Phase 9: Polish & Cross-Cutting Concerns

**Purpose**: Improvements that affect multiple user stories.

[X] T064 [P] Add health check endpoint for AI service connectivity in `src/WebApi/Endpoints/HealthCheckEndpoint.cs`
[X] T065 [P] Implement API rate limiting middleware in `src/WebApi/Middleware/RateLimitingMiddleware.cs`
[X] T066 [P] Add RFC 7807 problem-details error handling middleware in `src/WebApi/Middleware/`
[X] T067 [P] Run quickstart.md validation scenarios and fix any gaps
[X] T068 [P] Final review: verify all REQ-MSP12-n requirements are covered by at least one task
[X] T069 [P] Create load-test scaffold (k6/NBomber) for SC-006: verify 100 concurrent agents
[X] T070 [P] Add performance benchmark assertions in CI for SC-001 (ingestion <3m) and SC-002 (generation <30s)
[X] T071 [P] Create false-positive eval dataset and automated measurement script for SC-007 (<5%)
[X] T072 [P] Add timing verification for full-package flow to validate SC-005 (<5m end-to-end)
[X] T073 [P] Add cross-language quality eval (bilingual reviewer or automated BLEU/COMET) for SC-008
[X] T074 [P] Define and implement AgentRole enum with feature visibility mapping: Agent (full), MarketingLead (marketing + compliance read), Coordinator (read-only)
[X] T075 [P] Identify PII fields in MLS data schema (agent name, contact info, owner name) and implement redaction pipeline before AI model calls
[X] T076 [P] Create compliance pass-rate eval dataset and measurement script to validate SC-003 (≥90% pass without revision)
[X] T077 [P] Implement AiGuardrailBehavior MediatR pipeline behavior for prompt-injection defense, PII redaction, and output moderation

---

## Phase 10: Convergence

**Purpose**: Close gaps discovered during convergence assessment between the codebase and spec/plan/constitution requirements.

- [X] T078 Create ArchUnitNET test project with layer dependency tests to enforce Clean Architecture boundaries per Constitution II (missing)
- [X] T079 Add Row-Level Security (RLS) policies to the EF Core migration — enable RLS on every tenant-sensitive table and create policy using `app.tenant_id` session variable per Constitution V (missing)
- [X] T080 Convert port interface DTOs in `src/Application/Common/Interfaces/` from classes to `sealed record` types per Constitution III (partial)
- [X] T081 Create GET endpoints for generated content: `GET /api/v1/listings/{id}/descriptions`, `GET /api/v1/listings/{id}/compliance`, `GET /api/v1/listings/{id}/cma`, `GET /api/v1/listings/{id}/marketing` per REQ-MSP12-012 (missing)
- [X] T082 Implement role-based authorization middleware that enforces AgentRole (Agent, MarketingLead, Coordinator) endpoint access per REQ-MSP12-015 and T074 (missing)
- [X] T083 Implement real MassTransit message bus with transactional outbox pattern to replace `MessageBusStub` per T015 (missing)
- [X] T084 Add immutability enforcement for ComplianceCheck records — prevent deletion/modification after creation per Constitution V (partial)
- [X] T085 Implement brand template inheritance resolution in `BuildMarketingKitHandler` — brokerage default → per-listing override per T058 (missing)
- [X] T086 [P] Populate `ai/rag/` with RAG pipeline scaffold, `ai/agents/` with tool-calling agent scaffold, `ai/evals/` with eval harness per plan structure decisions (missing)
- [X] T087 [P] Create Kubernetes manifests in `infra/k8s/` and Terraform configuration in `infra/terraform/` per plan (missing)
- [X] T088 [P] Add structured MLS field validation in `ImportListingValidator` — validate required fields (address, price, bedrooms) exist within PropertyData JSON per REQ-MSP12-002 (partial)
- [X] T089 [P] Create load-test scaffold (k6/NBomber) for SC-006 and add performance benchmark assertions in CI for SC-001/SC-002 per T069/T070 (missing)
- [X] T090 [P] Create eval datasets and measurement scripts in `ai/evals/` for false-positive rate (SC-007), cross-language quality (SC-008), and compliance pass-rate (SC-003) per T071/T073/T076 (missing)
- [X] T091 [P] Scaffold `tests/Infrastructure.Tests/` and `tests/Ai.Tests/` with basic test infrastructure per plan structure (missing)

---

## Phase 11: Convergence (Follow-up)

**Purpose**: Address remaining items from Phase 10 verification.

- [X] T092 Add RLS policies for child tables (Descriptions, ComplianceChecks, CmaDrafts, MarketingKits) and AgentAccounts/BrandTemplates in the EF Core migration per T079, Constitution V (partial)
- [X] T093 Create `.csproj` for `tests/Infrastructure.Tests/` and add to solution; add basic `__init__.py` to `tests/Ai.Tests/` per T091 (partial)

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies — start immediately
- **Foundational (Phase 2)**: Depends on Setup — BLOCKS all user stories
- **User Stories (Phase 3+)**: All depend on Foundational
  - US1 (P1) → US2 must wait for US1 (listings must exist to describe)
  - US2 (P1) → US3 must wait for US2 (descriptions must exist to check)
  - US3 (P1) → US4-5 can start after US3 baseline
  - US6 (P3) → depends on US2-3 foundation
- **Polish (Final)**: Depends on all desired stories complete

### Parallel Opportunities

- All [P] tasks within a phase can run in parallel
- Setup tasks T002-T006 are all [P] — run together
- Foundational tasks T008-T017 are all [P] — run in any order after T007
- US1 tasks T018, T019, T022, T023 are [P]
- US2 tasks T026-T029, T032 are [P]
- US3 tasks T035-T038, T041, T042 are [P]
- US4 tasks T046-T048 are [P]
- US5 tasks T052-T055, T059 are [P]
- US6 tasks T060, T061 are [P]
- Polish tasks T064-T066 are [P]

### Within Each User Story

- Models before repositories before command/handler before endpoint
- Infrastructure adapters (AI services, storage) before Application handlers
- Handlers before endpoints

---

## Implementation Strategy

### MVP First (User Stories 1-3)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational
3. Complete Phase 3: US1 — MLS & Photo Ingestion
4. Complete Phase 4: US2 — Description & Highlights Generation
5. Complete Phase 5: US3 — Fair-Housing Compliance Check
6. **STOP and VALIDATE**: Run quickstart.md happy path scenario 1
7. Deploy/demo if ready

### Incremental Delivery

1. Complete Setup + Foundational → Foundation ready
2. Add US1 → Test independently → Deploy (MVP: ingest listings)
3. Add US2 → Test independently → Deploy (MVP: generate descriptions)
4. Add US3 → Test independently → Deploy (MVP: full compliance workflow)
5. Add US4 → Test independently (CMA drafts)
6. Add US5 → Test independently (marketing kits)
7. Add US6 → Test independently (multi-language)

### Task Count Summary

| Phase | Tasks | Count |
|-------|-------|-------|
| Setup | T001-T006 | 6 |
| Foundational | T007-T017 | 11 |
| US1 (P1) | T018-T025 | 8 |
| US2 (P1) | T026-T034 | 9 |
| US3 (P1) | T035-T045 | 11 |
| US4 (P2) | T046-T051 | 6 |
| US5 (P2) | T052-T059 | 8 |
| US6 (P3) | T060-T063 | 4 |
| Polish | T064-T077 | 14 |
| **Total** | | **77** |

### Suggested MVP Scope

User Stories 1-3 (P1): 28 implementation tasks + 17 foundational + 6 setup =
51 tasks for a deployable MVP covering ingestion, description, and compliance.
Full scope (P1-P3 + polish): 77 tasks.
