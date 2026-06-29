<!--
  Sync Impact Report

  Version change: 0.0.0 (unfilled template) → 1.0.0
  Bump rationale: First substantive version — all five principles defined,
  additional constraint and workflow sections filled, governance established.

  Modified principles:
    - (new) I. Spec-Driven Development (SDD)
    - (new) II. Clean Architecture & Dependency Rules
    - (new) III. Vertical Slices & CQRS
    - (new) IV. AI Amplifies Engineering
    - (new) V. Security, Privacy & Compliance by Design

  Added sections:
    - Additional Constraints (tech stack, coding conventions)
    - Development Workflow & Delivery (SDD lifecycle, CI/CD gates, migration commands)

  Removed sections: none

  Templates reviewed:
    - .specify/templates/plan-template.md        ✅ aligned (Constitution Check gate + Complexity Tracking referenced)
    - .specify/templates/spec-template.md        ✅ aligned (standard sections, no changes needed)
    - .specify/templates/tasks-template.md       ✅ aligned (task phases accommodate principle-driven work)

  Deferred: none — all placeholders resolved.
-->

# Listably Constitution

## Core Principles

### I. Spec-Driven Development (SDD)

All implementation starts from an executable specification. The spec — not ad-hoc
prompting — is the source of truth for scope, acceptance criteria, and business
rules.

- Every requirement MUST have a traceable ID (`REQ-MSP12-n` format) referenced by
  tasks, code, tests, and evaluation cases.
- Tests and AI evaluations are generated from and validated against the spec.
- No code change ships without a corresponding spec entry or an approved deviation.
- SDD lifecycle: define intent → encode as testable statements → plan → implement
  under oversight → validate against the spec in CI.

### II. Clean Architecture & Dependency Rules

Code follows Clean Architecture with strict inward-only dependencies:

- **Domain** — entities, value objects, aggregates, domain events, business rules.
  MUST NOT depend on any other layer or framework.
- **Application** — use cases as CQRS commands/queries, MediatR handlers, ports
  (interfaces), DTOs, FluentValidation validators. Depends only on Domain.
- **Infrastructure** — EF Core, message bus adapters, caching, external/AI service
  implementations. Depends on Application and Domain.
- **Presentation (WebApi)** — ASP.NET Core Minimal APIs, middleware, composition
  root. Thin endpoints that delegate to handlers.
- Architecture boundaries MUST be enforced by automated tooling (ArchUnitNET /
  solution layering tests). Silent erosion is not permitted.

### III. Vertical Slices & CQRS

Each feature is a self-contained vertical slice with its own handler, validator,
and endpoint, co-located under `Application/Features/<FeatureName>/`.

- Commands mutate state. Queries read from optimized models. They are never mixed.
- MediatR mediates every application request. Pipeline behaviors handle
  cross-cutting concerns: validation, logging, performance monitoring, transactions,
  caching, AI guardrails.
- Handlers return `Result<T>`. Success and failure paths are explicit.
- Auto-discovery registers handlers, validators, and endpoints — no manual wiring.

### IV. AI Amplifies Engineering

AI is a tool that amplifies software engineering; it does not replace it.
Better context beats bigger models.

- All AI-generated output MUST be grounded (RAG with citations) and evaluated
  against quality thresholds before surfacing.
- Every AI call passes through guardrails: prompt-injection defense, PII redaction,
  output moderation, and grounding checks (`AiGuardrailBehavior`).
- Model providers are behind an Adapter / Anti-Corruption Layer so routing,
  fallback, and cost controls are transparent to domain code.
- Prompts, models, and evaluation configs are versioned in the spec contracts.
- Retrieval quality, answer relevance/faithfulness, and task success are measured
  continuously. No AI change ships without passing eval thresholds.

### V. Security, Privacy & Compliance by Design

Security is designed in from day one, not retrofitted.

- Multi-tenant isolation MUST be enforced at every layer: row-level security,
  tenant key on every table, application-level authorization.
- PII MUST be tagged, protected at rest and in transit, and redacted before
  reaching AI models.
- All security-relevant and state-changing actions are recorded in an append-only
  audit log.
- By construction the system satisfies SOC 2 Type II, GDPR, and CCPA requirements.
- Supply chain: SCA/SAST/secret scanning and signed images in CI/CD. SBOM per
  build.
- Customer data is never used for training without explicit consent.

## Additional Constraints

### Technology Stack

- **Core runtime**: .NET 9 / C# 13 — ASP.NET Core Minimal APIs, MediatR,
  FluentValidation
- **AI services**: Python 3.12 (LLM orchestration, RAG, agents, MCP)
- **Database**: PostgreSQL + pgvector for operational and vector storage
- **Caching**: Redis (cache-aside, session, distributed)
- **Messaging**: Azure Service Bus / RabbitMQ via MassTransit + transactional
  outbox pattern
- **Auth**: OpenID Connect (Entra ID / Auth0), RBAC/ABAC

### Coding Conventions

- All entities MUST inherit from `AuditableEntity` (CreatedOn, UpdatedOn — auto-set
  via AuditInterceptor)
- All DTOs MUST be C# records (`sealed record`)
- All requests MUST be validated with FluentValidation; validator in the feature
  folder
- All API endpoints MUST use ASP.NET Core Minimal APIs, be thin, and delegate logic
  to handlers
- All handler return types use the `Result<T>` pattern
- Async database calls throughout (no sync EF Core queries)
- Files that MUST NOT be modified by agents: `bin/`, `obj/`, `Migrations/`,
  `*.csproj`, `appsettings.Production.json`

## Development Workflow & Delivery

### SDD Lifecycle

1. Define intent — capture the business problem and outcomes
2. Encode as testable statements — business rules and NFRs with traceable IDs
3. Plan with constraints — Clean Architecture, DDD boundaries, NFRs
4. Implement under oversight — generate code/tests against `tasks.md`
5. Validate against the spec — acceptance tests + AI evals gate every change in CI

### CI/CD Gates

Every change must pass (in order): restore → build → unit/integration tests →
AI evaluations → SAST/SCA/secret-scan → container build + sign (cosign) →
deploy to staging → smoke/contract tests → progressive prod rollout.

Architecture boundary tests (Clean Architecture layering) run as part of the
test suite. Any violation fails the build.

### Database Migrations

```bash
dotnet ef migrations add MigrationName -p src/Infrastructure -s src/WebApi
dotnet ef database update -p src/Infrastructure -s src/WebApi
```

Migrations run automatically in CI/CD with safe, backward-compatible,
expand-contract changes.

## Governance

- This constitution supersedes all other development practices. It is the
  non-negotiable foundation for code review, architecture decisions, and quality
  gates.
- Amendments require a documented proposal, review, and a version bump according
  to semantic versioning:
  - **MAJOR**: backward-incompatible principle removal or redefinition
  - **MINOR**: new principle or materially expanded guidance
  - **PATCH**: clarifications, wording, typo fixes
- Every PR MUST reference the constitution principles it satisfies. Complexity
  not justified by a principle MUST be flagged in the Complexity Tracking section
  of the plan template.
- Use `AGENTS.md` for runtime development guidance; the constitution is the
  permanent governing document.

**Version**: 1.0.0 | **Ratified**: 2026-06-29 | **Last Amended**: 2026-06-29
