# Implementation Plan: Listing Copilot

**Branch**: `001-listing-copilot` | **Date**: 2026-06-29 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `specs/001-listing-copilot/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command. See `.specify/templates/plan-template.md` for the execution workflow.

## Summary

A multi-tenant web service that lets real estate agents import MLS listing data
and photos, then generates property descriptions, fair-housing compliance checks,
comparable-market analysis drafts, and marketing kits — with multi-language
output as a later enhancement.

## Technical Context

**Language/Version**: .NET 9 / C# 13 (core REST API); Python 3.12 (AI services)

**Primary Dependencies**:
- ASP.NET Core Minimal APIs, MediatR, FluentValidation, Entity Framework Core,
  Npgsql — .NET stack
- MassTransit + RabbitMQ/Azure Service Bus — async messaging
- Polly — resilience (retries, circuit breakers)
- Semantic Kernel (.NET) — LLM orchestration
- LangChain/LlamaIndex (Python) — AI service orchestration
- API versioning via URL path prefix (/api/v1/); contract-first schema in contracts/api.md
- Scalar OpenAPI UI — API documentation

**Storage**: PostgreSQL + pgvector (operational + vector store), Redis (caching,
sessions), Azure Blob / S3-compatible (photo storage)

**Testing**: xUnit + FluentAssertions (.NET), pytest (Python), ArchUnitNET
(architecture boundaries), NSubstitute (mocking, see research.md)

**Target Platform**: Linux containers on Kubernetes (AKS primary). Cloud-first
on Azure. docker-compose for local development.

**Project Type**: web-service (REST API backend + Python AI inference service)

**Performance Goals**:
- Listing ingestion: complete in < 3 min (including photo upload)
- Description generation: < 30 seconds p95
- Compliance check: < 10 seconds p95
- AI first-token latency: < 1.5 s
- API reads p95 < 200 ms, writes p95 < 400 ms

**Constraints**:
- Multi-tenant with row-level security; tenant key on every table
- All entities inherit AuditableEntity (CreatedOn, UpdatedOn via AuditInterceptor)
- Fair-housing compliance (US federal Fair Housing Act baseline)
- PII must be tagged, protected, and redacted before AI model calls
- All security-relevant actions logged in append-only audit log
- SOC 2 / GDPR / CCPA readiness by construction

**Scale/Scope**: 100+ concurrent agents initially, scaling to thousands. Tens
of thousands of listings.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle | Status | Evidence |
|-----------|--------|----------|
| I. SDD | ✅ Pass | Spec with traceable REQ-MSP12-n IDs; plan, data-model, contracts, quickstart all generated |
| II. Clean Architecture | ✅ Pass | Layer boundaries defined in plan; src/ structure follows Domain→Application→Infrastructure→WebApi |
| III. Vertical Slices & CQRS | ✅ Pass | Feature folders under Application/Features; separated command/query endpoints in contracts |
| IV. AI Amplifies Engineering | ✅ Pass | AI service behind ACL in Infrastructure; guardrails in pipeline behaviors; evaluations in research.md |
| V. Security by Design | ✅ Pass | Multi-tenant RLS in data model; audit logging on compliance checks; auth in API contracts; PII protection planned |

No violations — all five principles satisfied by spec + design artifacts.
Complexity tracking not required.

**Post-design re-check**: ✅ All gates pass.

## Project Structure

### Documentation (this feature)

```text
specs/001-listing-copilot/
├── spec.md              # Feature specification
├── plan.md              # This file (/speckit.plan command output)
├── research.md          # Phase 0 output (/speckit.plan command)
├── data-model.md        # Phase 1 output (/speckit.plan command)
├── quickstart.md        # Phase 1 output (/speckit.plan command)
├── contracts/           # Phase 1 output (/speckit.plan command)
└── tasks.md             # Phase 2 output (/speckit.tasks command)
```

### Source Code (repository root)

```text
# .NET REST API (primary)
src/
├── Domain/
│   ├── Entities/
│   │   ├── Listing.cs
│   │   ├── Description.cs
│   │   ├── ComplianceCheck.cs
│   │   ├── MarketingKit.cs
│   │   ├── CmaDraft.cs
│   │   ├── AgentAccount.cs
│   │   └── BrandTemplate.cs
│   ├── ValueObjects/
│   ├── Enums/           # ListingState, AgentRole, etc.
│   └── Events/          # Domain events
├── Application/
│   ├── Common/
│   │   ├── Interfaces/
│   │   ├── Behaviors/   # MediatR pipeline behaviors
│   │   └── Models/      # Pagination, Result<T>
│   └── Features/
│       ├── Listings/
│       │   ├── Import/
│       │   ├── GetById/
│       │   └── ListByAgent/
│       ├── Descriptions/
│       │   ├── Generate/
│       │   └── Revise/
│       ├── Compliance/
│       │   ├── RunCheck/
│       │   └── ReviseForCompliance/
│       ├── Cma/
│       │   └── GenerateDraft/
│       ├── Marketing/
│       │   └── BuildKit/
│       └── Templates/
│           └── Manage/
├── Infrastructure/
│   ├── Persistence/
│   │   ├── AppDbContext.cs
│   │   ├── Configurations/
│   │   ├── Interceptors/   # AuditInterceptor
│   │   └── Repositories/
│   ├── Messaging/
│   ├── AiServices/         # Adapters for LLM/agent calls
│   ├── Storage/            # Photo/image blob storage
│   └── Caching/
└── WebApi/
    ├── Endpoints/
    ├── Middleware/
    ├── Program.cs
    └── appsettings.json

# Python AI service
ai/
├── services/
│   ├── generation/         # Description, highlights
│   ├── compliance/         # Fair-housing checks
│   ├── cma/               # Comparable-market analysis
│   └── translation/       # Multi-language
├── rag/                   # Retrieval pipeline
├── agents/                # Tool-calling agents
├── mcp_server/            # MCP protocol server
├── evals/                 # Evaluation datasets & harness
└── requirements.txt

# UI (served as static files from WebApi)
ui/
├── index.html
├── css/
│   └── app.css
└── js/
    └── app.js

# Tests
tests/
├── Domain.Tests/
├── Application.Tests/
├── Infrastructure.Tests/
├── Api.Tests/            # Integration/contract tests
└── Ai.Tests/             # Python AI service tests

# Infrastructure
infra/
├── docker/
├── k8s/
├── terraform/
└── pipelines/
```

**Structure Decision**: Multi-project .NET solution (Clean Architecture layers)
+ separate Python service for AI, following the vertical slice pattern within
the Application layer. Single-page application front-end served as static files
from the WebApi project. No separate front-end server or build step required.

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

No violations. Complexity tracking not required.
