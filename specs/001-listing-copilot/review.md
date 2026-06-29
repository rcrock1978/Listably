# Reviewer Report: Listing Copilot

**Date**: 2026-06-29
**Feature**: Listing Copilot (`specs/001-listing-copilot/`)
**Reviewer**: OpenCode

## Executive Summary

The implementation builds and tests pass (51 .NET tests, 27 Python tests), and the major architectural scaffolding is in place. However, several functional gaps remain relative to the specification, plan, and constitution. The most critical issues are broken multi-tenant ingestion, missing role-based authorization enforcement, and an incomplete lifecycle state machine.

## Validation Run

| Check | Result |
|---|---|
| .NET build (`dotnet build -c Release`) | ✅ 0 warnings, 0 errors |
| .NET tests (`dotnet test -c Release --no-build`) | ✅ 51 passed |
| Python AI tests (`python -m pytest`) | ✅ 27 passed |

## Summary Metrics

| Category | Count |
|---|---|
| Functional requirements checked (REQ-MSP12-001..017) | 17 |
| User-story acceptance scenarios checked | 27 |
| Success criteria checked | 8 |
| Plan decisions checked | 12 |
| Constitution principles checked | 5 |
| Findings by gap type | missing: 10, partial: 6, contradicts: 2, unrequested: 0 |
| Findings by severity | CRITICAL: 2, HIGH: 7, MEDIUM: 6, LOW: 3 |

## Findings

| ID | Gap Type | Severity | Source | Evidence | Remaining Work |
|---|---|---|---|---|---|
| F1 | contradicts | **CRITICAL** | Constitution V, plan constraints | `ImportListingHandler.cs` hard-codes `TenantId = Guid.Empty` and passes `Guid.Empty` to `ExistsByMlsIdAsync` | Make ingestion multi-tenant: derive `TenantId` and `AgentAccountId` from the authenticated user/claims instead of `Guid.Empty`. |
| F2 | missing | **CRITICAL** | REQ-MSP12-015, US7/AC1 | `AuthMiddleware` validates JWT but no endpoint applies role-based authorization beyond `RequireAuthorization("AgentOrMarketing")` on marketing; listing/compliance/CMA endpoints use `RequireAuthorization()` only | Enforce `AgentOnly`, `MarketingOnly`, `Coordinator` policies on each endpoint so role-based feature visibility is real. |
| F3 | missing | HIGH | REQ-MSP12-016, plan, US1/AC2 | `ListingStateMachine` exists but handlers set `listing.State` directly (`GenerateDescriptionHandler`, `RunComplianceCheckHandler`) and there is no `Published` state transition endpoint | Implement the full lifecycle state machine with guarded transitions; add publish endpoint to reach terminal states. |
| F4 | partial | HIGH | REQ-MSP12-002, US1/AC2 | `ImportListingValidator` validates JSON fields but `ImportListingHandler` swallows all photo decode exceptions without returning errors to the caller | Return a clear per-photo validation/error result instead of silently skipping corrupt uploads. |
| F5 | partial | HIGH | REQ-MSP12-007, US3/AC4 | `RunComplianceCheckHandler` creates a `ComplianceCheck` entity but never persists it through a repository or `SaveChanges` in the shown handler; `ComplianceChecks` table has no FK constraint | Persist the compliance check record and add FK relationships to Listing/Description so audit log is durable. |
| F6 | missing | HIGH | REQ-MSP12-012, US7/AC5 | GET endpoints for descriptions/compliance/CMA/marketing exist but return raw EF entities; there is no `GetListingById` enrichment with generated content | Add retrieval endpoints/handler that return domain DTOs and support per-listing content retrieval. |
| F7 | missing | HIGH | REQ-MSP12-014, Edge Cases | No progress feedback mechanism for large photo ingestion (100+ photos); no API for status/partial progress | Add ingestion progress/status endpoint or async job with progress reporting for large uploads. |
| F8 | partial | HIGH | US3/AC3, REQ-MSP12-006 | `ReviseDescriptionHandler` exists but revision versioning and compliance re-check behavior must be verified and hardened | Verify and fix revision flow: each revision must be a new `Description` row with incremented `VersionNumber` and a linked compliance re-check. |
| F9 | missing | HIGH | Plan constraints, Constitution IV | `AiGuardrailBehavior` only redacts email/phone/SSN; no prompt-injection defense, output moderation, or grounding checks | Implement prompt-injection filtering, output moderation, and grounding verification in the guardrail behavior. |
| F10 | partial | MEDIUM | Constitution II | `Architecture.Tests` only test class-level dependencies; does not verify that `Domain` has no EF / ASP.NET references or that `Application` does not reference `Infrastructure` types | Strengthen ArchUnitNET rules to forbid framework references in inner layers and enforce interface-based AI ACL. |
| F11 | partial | MEDIUM | Constitution V, plan | RLS policies are in migration but there is no `app.tenant_id` session variable being set before queries in `AppDbContext` or middleware | Set `app.tenant_id` on the PostgreSQL connection before each query so RLS policies actually isolate tenants. |
| F12 | partial | MEDIUM | REQ-MSP12-008, US4/AC1 | `CmaServiceStub` returns canned data; real `CmaService` HTTP client calls Python but the Python CMA uses random/similar listings rather than querying the database | Implement database-backed comparable selection in the Python CMA service or document as stub. |
| F13 | missing | MEDIUM | REQ-MSP12-009, US5/AC1 | Marketing kit UI only supports Facebook/Instagram/X; spec requires "at least two platforms" plus email — meets minimum, but no download/copy action implemented | Add download/copy actions for social posts and email template in the UI. |
| F14 | partial | MEDIUM | REQ-MSP12-010, US6/AC1, US6/AC2 | Translation service exists, but no endpoint or handler wires `language` parameter into marketing kit translation; compliance target-language context is not demonstrated | Wire Spanish and target-language compliance checks end-to-end; add integration tests. |
| F15 | partial | LOW | SC-001, SC-002, SC-004, SC-005 | Performance benchmark assertions in CI exist as scaffolds but are not tied to actual timing measurements or gates | Add real performance tests/benchmarks that fail CI if latency thresholds are exceeded. |
| F16 | partial | LOW | SC-003, SC-007, SC-008 | Eval datasets exist (`ai/evals/`) but the Python tests use tiny synthetic datasets, not the spec-mandated ≥90% pass-rate / <5% false-positive / ≥80% agreement measurements | Expand eval datasets and assert the actual success-criteria thresholds. |
| F17 | partial | LOW | Plan, AGENTS.md | `appsettings.json` defaults to `UseStubs=true`; real HTTP clients exist but are never exercised in CI/tests | Add integration tests that run with `UseStubs=false` against a test instance of the Python service, or document stub-first strategy. |
| F18 | missing | MEDIUM | Plan project structure | `tests/Ai.Tests/` project referenced in plan does not exist as a .NET project; Python tests live under `ai/tests/` instead | Align with plan or update plan: either create `tests/Ai.Tests/` .NET wrapper or accept `ai/tests/` and document. |

## Detailed Analysis

### Authentication & Multi-tenancy (F1, F2, F11)

- `ImportListingHandler` uses `Guid.Empty` for both `TenantId` and the `ExistsByMlsIdAsync` tenant argument. This violates multi-tenancy intent and makes RLS ineffective because every row has the same empty tenant.
- `AuthMiddleware` reads role and tenant claims but only `MarketingEndpoints` uses named policies. The remaining endpoints call `.RequireAuthorization()` without role gating, so a `Coordinator` can invoke `POST /descriptions/generate`.
- RLS policies in the migration rely on `current_setting('app.tenant_id')::uuid`, yet no code sets that session variable before opening a connection.

### Compliance & Audit (F5, F8)

- `RunComplianceCheckHandler` constructs a `ComplianceCheck` entity but the handler does not call a repository `AddAsync` or `SaveChanges`. The record may never be persisted.
- `ReviseDescriptionHandler` must be verified: the spec requires each manual edit to create a new version and re-run compliance.

### State Machine (F3)

- `ListingState` enum exists, but handlers mutate `State` directly. There is no centralized `Publish` transition, no `Archived`/`Removed` endpoints, and no guard preventing invalid transitions.

### AI Guardrails (F9)

- `AiGuardrailBehavior` mutates request string properties via reflection. It does not scan for prompt-injection patterns, validate outputs, or check grounding/citations.

### UI (F7, F13)

- The single-page app supports all major workflows, but lacks progress indication for large uploads and lacks download/copy actions for marketing assets.

### Tests & Evals (F15, F16, F17)

- All existing tests pass, but coverage is shallow: no integration tests for real AI clients, no performance gates, and eval datasets are too small to validate success criteria.

## Recommended Remediation Order

1. **CRITICAL first**: fix multi-tenant ingestion (F1) and role-based authorization (F2).
2. **HIGH**: persist compliance checks with FKs (F5), enforce lifecycle state machine (F3), and harden AI guardrails (F9).
3. **MEDIUM**: enable RLS session variable (F11), strengthen architecture tests (F10), and back CMA with real comparables (F12).
4. **LOW**: expand eval datasets and CI performance gates (F15, F16).

## Files Referenced

- `src/Application/Features/Listings/Import/ImportListingHandler.cs`
- `src/WebApi/Middleware/AuthMiddleware.cs`
- `src/WebApi/Program.cs`
- `src/Application/Features/Compliance/RunCheck/RunComplianceCheckHandler.cs`
- `src/Application/Common/Behaviors/AiGuardrailBehavior.cs`
- `src/Infrastructure/Persistence/AppDbContext.cs`
- `src/Infrastructure/Migrations/20260629005736_InitialCreate.cs`
- `src/WebApi/wwwroot/js/app.js`
- `tests/Architecture.Tests/LayerDependencyTests.cs`
- `ai/services/cma/generate.py`
- `ai/evals/`
