# Listably — Listing Copilot

**LISTABLY** is an AI-powered listing copilot that helps real estate agents import MLS property data, generate professional descriptions, check fair-housing compliance, produce comparable-market analyses, and assemble marketing kits — all from a single web dashboard.

---

## Table of Contents

1. [What Is Listably?](#what-is-listably)
2. [Why Do We Need It?](#why-do-we-need-it)
3. [Who Is It For?](#who-is-it-for)
4. [Architecture & Design](#architecture--design)
5. [System Workflow](#system-workflow)
6. [User Stories & Feature Map](#user-stories--feature-map)
7. [Tech Stack](#tech-stack)
8. [Project Structure](#project-structure)
9. [How to Use](#how-to-use)
10. [API Contracts](#api-contracts)
11. [Data Model](#data-model)
12. [Security & Compliance](#security--compliance)
13. [Performance & Scalability](#performance--scalability)
14. [Development & Deployment](#development--deployment)
15. [Success Criteria](#success-criteria)

---

## What Is Listably?

Listably is a **multi-tenant web service** that automates the most time-consuming tasks real estate agents face when preparing a new listing:

| Feature | What It Does |
|---------|-------------|
| **MLS & Photo Ingestion** | Import property data and photos via web form or structured paste |
| **Description Generation** | Write professional property descriptions and key highlights using AI |
| **Fair-Housing Compliance** | Check content against US Fair Housing Act regulations and flag violations |
| **Auto & Manual Revision** | Automatically fix flagged content or allow manual edits with compliance re-check |
| **Comparable-Market Analysis** | Generate CMA drafts with comparable properties and price ranges |
| **Marketing Kit Assembly** | Build social media posts (Facebook, Instagram, X) and email templates |
| **Multi-Language Output** | Generate listing content in multiple languages with compliance preservation |
| **Web Dashboard** | Full-featured SPA dashboard for managing the entire listing workflow |

### Key Entities

- **Listing** — The core property record with MLS data, photos, and lifecycle state
- **Agent Account** — User profiles for agents, marketing leads, and coordinators
- **Brand Template** — Brokerage-level brand configuration (colors, logo, fonts) inherited by agents
- **Description** — Generated or manually edited copy, versioned per revision
- **Compliance Check** — Fair-housing review result with flagged terms and audit timestamp
- **CMA Draft** — Comparable-market analysis with comparable properties and price guidance
- **Marketing Kit** — Bundle of social posts and email templates

---

## Why Do We Need It?

### The Problem

Real estate agents spend an enormous amount of time on repetitive writing tasks:

- **30+ minutes** per listing writing descriptions, highlights, and marketing copy
- **High liability risk** from fair-housing violations in listing descriptions
- **Inconsistent quality** across agents and brokerages
- **Missed opportunities** from lack of multi-language and multi-channel marketing
- **Manual CMA preparation** that delays pricing decisions

### The Solution

Listably reduces listing preparation from **30+ minutes to under 5 minutes** by:

1. **Automating description generation** — AI writes professional, factual copy from MLS data
2. **Built-in compliance guardrails** — Every piece of content is checked against fair-housing regulations before use
3. **One-click marketing kits** — Generate social posts and email templates in seconds
4. **Brokerage brand consistency** — Brand templates enforce visual and tone guidelines
5. **Multi-language reach** — Expand to Spanish-speaking buyers with compliant translations

---

## Who Is It For?

| Persona | Role | Access |
|---------|------|--------|
| **Real Estate Agent** | Full access to listings, descriptions, compliance, CMA, marketing | Create, edit, publish |
| **Marketing Lead** | Marketing kit assembly and compliance read access | Build & view marketing |
| **Transaction Coordinator** | Read-only access to listing data and status | Monitor & coordinate |

---

## Architecture & Design

### High-Level Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                         Browser (SPA)                        │
│                   index.html / app.js / app.css              │
└──────────────────────────┬──────────────────────────────────┘
                           │ HTTP / JSON
                           ▼
┌──────────────────────────────────────────────────────────────┐
│                   .NET REST API (WebApi)                      │
│          ASP.NET Core Minimal APIs / MediatR / CQRS           │
├──────────────────────────────────────────────────────────────┤
│                   Application Layer                            │
│  ┌─────────┐ ┌──────────┐ ┌──────────┐ ┌─────────┐          │
│  │Listings │ │Descript. │ │Compliance│ │  CMA    │          │
│  │Import/  │ │Generate/ │ │RunCheck/ │ │Generate │          │
│  │Get/List │ │Revise    │ │ Bulk     │ │Draft    │          │
│  └────┬────┘ └────┬─────┘ └────┬─────┘ └────┬────┘          │
│       │           │            │             │                │
│       └───────────┴────────────┴─────────────┘                │
│                           │                                   │
│           ┌───────────────┴───────────────┐                   │
│           │       Pipeline Behaviors       │                   │
│           │  Validation → Logging → AI     │                   │
│           │  Guardrails → Transaction      │                   │
│           └───────────────────────────────┘                   │
├──────────────────────────────────────────────────────────────┤
│                   Infrastructure Layer                         │
│  ┌────────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐      │
│  │ PostgreSQL │ │  Redis   │ │   Blob   │ │MassTransit│      │
│  │  + pgvector│ │  Cache   │ │ Storage  │ │  + Outbox │      │
│  └────────────┘ └──────────┘ └──────────┘ └──────────┘      │
│  ┌────────────────────────────────────────────────────────┐  │
│  │  AI Service Adapters (HTTP clients / Stubs)             │  │
│  └────────────────────────┬───────────────────────────────┘  │
└───────────────────────────┼──────────────────────────────────┘
                            │ HTTP
                            ▼
┌──────────────────────────────────────────────────────────────┐
│               Python AI Service (FastAPI)                     │
│  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────────┐   │
│  │Generation│ │Compliance│ │   CMA    │ │ Translation  │   │
│  │  Service │ │  Check   │ │ Service  │ │   Service    │   │
│  └──────────┘ └──────────┘ └──────────┘ └──────────────┘   │
│  ┌──────────┐ ┌──────────┐ ┌──────────┐                    │
│  │RAG Pipe. │ │  Agents  │ │MCP Server│                    │
│  └──────────┘ └──────────┘ └──────────┘                    │
└──────────────────────────────────────────────────────────────┘
```

### Architectural Principles

The system follows **five core principles**:

| Principle | Description |
|-----------|-------------|
| **Spec-Driven Development** | Every requirement has a traceable ID; code ships only against spec entries |
| **Clean Architecture** | Strict inward-only dependencies: Domain ← Application ← Infrastructure ← WebApi |
| **Vertical Slices & CQRS** | Each feature is self-contained with its own command, handler, and endpoint |
| **AI Amplifies Engineering** | AI is behind an Anti-Corruption Layer; guardrails protect every call |
| **Security by Design** | Multi-tenant RLS, PII redaction, append-only audit logs, role-based auth |

### Key Design Decisions

**Why .NET + Python?** The .NET REST API handles business logic, data persistence, and user-facing endpoints. Python handles AI/LLM inference — a natural fit given the Python AI ecosystem (LangChain, LlamaIndex, PyTorch).

**Why CQRS with MediatR?** Commands mutate state, queries read from optimized models. Pipeline behaviors (validation, logging, guardrails, transactions) run automatically before every handler.

**Why a Separate Python Service?** AI inference is CPU/GPU-intensive. Decoupling allows independent scaling, different deployment strategies (GPU nodes), and technology-specific optimization.

---

## System Workflow

### Core User Flow

```
                ┌──────────────────────────┐
                │   Agent Logs In (OIDC)   │
                └───────────┬──────────────┘
                            ▼
                ┌──────────────────────────┐
                │   Dashboard: Lists       │
                │   All My Listings        │
                └───────────┬──────────────┘
                            │
               ┌────────────┴────────────┐
               │                         │
               ▼                         ▼
    ┌────────────────────┐   ┌──────────────────────┐
    │ Click "+ Import    │   │ Click Existing       │
    │ Listing"           │   │ Listing Card         │
    └────────┬───────────┘   └──────────┬───────────┘
             │                          │
             ▼                          ▼
    ┌────────────────────┐   ┌──────────────────────┐
    │ Fill MLS Data Form │   │ View Property Detail │
    │ Upload Photos      │   │                      │
    │ Submit             │   │ Action Tabs:         │
    └────────┬───────────┘   │ ┌──────────────────┐│
             │               │ │ Description      ││
             ▼               │ │ Compliance       ││
    ┌────────────────────┐   │ │ CMA              ││
    │ Listing Ingested   │   │ │ Marketing Kit    ││
    │ State: Ingested    │   │ └──────────────────┘│
    └────────┬───────────┘   └──────────┬───────────┘
             │                          │
             └──────────┬───────────────┘
                        ▼
            ┌──────────────────────────┐
            │ Click "Generate          │
            │ Description"             │
            └───────────┬──────────────┘
                        ▼
            ┌──────────────────────────┐
            │ AI Generates Description │
            │ + 3-5 Highlights         │
            └───────────┬──────────────┘
                        │
                        ▼
            ┌──────────────────────────┐
            │ Click "Check             │
            │ Compliance"              │
            └───────────┬──────────────┘
                        │
              ┌─────────┴─────────┐
              │                   │
              ▼                   ▼
    ┌──────────────────┐  ┌──────────────────┐
    │ ✅ Passed        │  │ ❌ Flagged       │
    │ State: Compliance│  │ Terms Highlighted│
    │ Checked          │  │ Action: Revise   │
    └────────┬─────────┘  └────────┬─────────┘
             │                     │
             │           ┌─────────┴─────────┐
             │           │ Auto or Manual    │
             │           │ Revision          │
             │           └─────────┬─────────┘
             │                     │
             │           ┌─────────┴─────────┐
             │           │ Re-run Compliance │
             │           │ Check             │
             │           └─────────┬─────────┘
             │                     │
             └──────┬──────────────┘
                    ▼
     ┌──────────────────────────────┐
     │ Options (any order):         │
     │ • Generate CMA               │
     │ • Build Marketing Kit        │
     │ • Translate to Spanish       │
     └──────────────────────────────┘
```

### Listing Lifecycle

```
                         ┌──────────┐
                         │  Draft   │
                         └────┬─────┘
                              │ Import
                              ▼
                      ┌──────────────┐
                      │   Ingested   │
                      └──────┬───────┘
                             │ Generate Description
                             ▼
                   ┌──────────────────┐
                   │ ContentPrepared  │
                   └──────┬───────────┘
                          │ Compliance Check
                          ▼
                 ┌────────────────────┐
                 │ ComplianceChecked  │
                 └──────┬─────────────┘
                        │ Publish
                        ▼
                  ┌───────────┐
                  │ Published │
                  └─────┬─────┘
                        │ Archive
                        ▼
                  ┌───────────┐
                  │ Archived  │
                  └───────────┘

  Removed: Terminal state from any non-published state
  Archived: Terminal state from Ingested, ContentPrepared, ComplianceChecked
```

---

## User Stories & Feature Map

| Priority | Story | Status | Key Endpoints |
|----------|-------|--------|---------------|
| **P1** | MLS & Photo Ingestion | ✅ Complete | `POST /api/v1/listings/import` |
| **P1** | Description & Highlights Generation | ✅ Complete | `POST /api/v1/listings/{id}/descriptions/generate` |
| **P1** | Fair-Housing Compliance Check | ✅ Complete | `POST /api/v1/listings/{id}/compliance/check` |
| **P1** | Web Dashboard & Listing Management | ✅ Complete | SPA served from `wwwroot/` |
| **P2** | Comparable-Market Analysis Draft | ✅ Complete | `POST /api/v1/listings/{id}/cma/generate` |
| **P2** | Social & Email Marketing Kit | ✅ Complete | `POST /api/v1/listings/{id}/marketing/build` |
| **P3** | Multi-Language Output | ✅ Complete | `POST /api/v1/translation/translate` |

---

## Tech Stack

### Frontend

| Technology | Purpose |
|------------|---------|
| Vanilla JavaScript (ES6) | Single-page application |
| HTML5 Templates | Client-side rendering |
| CSS3 Custom Properties | Theming and responsive design |
| Fetch API | HTTP client to backend |

### Backend (.NET REST API)

| Technology | Version | Purpose |
|------------|---------|---------|
| .NET | 10 | Application runtime |
| C# | 13 | Programming language |
| ASP.NET Core Minimal APIs | 10 | HTTP endpoint framework |
| MediatR | 14.1 | CQRS command/query dispatching |
| FluentValidation | 12.1 | Request validation |
| Entity Framework Core | 10.0 | ORM and data access |
| Npgsql | 10.0 | PostgreSQL provider |
| MassTransit | 9.1 | Message bus and outbox pattern |
| Serilog | 10.0 | Structured logging (JSON, daily rolling files) |
| FluentAssertions | — | Test assertions |
| NSubstitute | — | Test mocking |
| ArchUnitNET | — | Architecture boundary tests |

### AI Service (Python)

| Technology | Version | Purpose |
|------------|---------|---------|
| Python | 3.12 | Application runtime |
| FastAPI | ≥0.115 | HTTP service framework |
| LangChain | ≥0.3 | LLM orchestration |
| Pydantic | ≥2.10 | Data validation and models |
| Ollama | — | Local LLM inference (development) |
| OpenAI | — | Cloud LLM (production) |
| Anthropic | — | Cloud LLM alternative |

### Infrastructure

| Technology | Purpose |
|------------|---------|
| PostgreSQL + pgvector | Operational database + vector embeddings |
| Redis | Distributed caching |
| Docker | Local development containers |
| Kubernetes (AKS) | Production orchestration |
| Terraform | Infrastructure as Code |
| GitHub Actions | CI/CD pipelines |

---

## Project Structure

```
listably/
│
├── src/                          # .NET REST API
│   ├── Domain/                   # Entities, enums, value objects, events
│   │   ├── Entities/             # Listing, Description, ComplianceCheck, etc.
│   │   ├── Enums/                # ListingState, AgentRole, ComplianceStatus
│   │   └── Common/               # AuditableEntity, Result<T>, StateMachine
│   ├── Application/              # Use cases, CQRS handlers, validators
│   │   ├── Common/               # Interfaces, pipeline behaviors, models
│   │   └── Features/             # Listings, Descriptions, Compliance, CMA, Marketing
│   ├── Infrastructure/           # Persistence, caching, messaging, AI adapters
│   │   ├── Persistence/          # DbContext, migrations, repositories
│   │   ├── AiServices/           # HTTP clients + stubs for Python AI
│   │   ├── Messaging/            # MassTransit + message bus
│   │   ├── Caching/              # Redis cache service
│   │   └── Storage/              # File/blob storage
│   └── WebApi/                   # ASP.NET entry point, endpoints, middleware
│       ├── Endpoints/            # Minimal API route definitions
│       ├── Middleware/           # Auth, rate limiting, error handling, tenant
│       └── wwwroot/              # SPA static files (HTML, CSS, JS)
│
├── ai/                           # Python AI inference service
│   ├── services/                 # Generation, compliance, CMA, translation, marketing
│   ├── shared/                   # Config, models, LLM factory, logger
│   ├── rag/                      # Retrieval pipeline scaffold
│   ├── agents/                   # Tool-calling agents scaffold
│   ├── mcp_server/               # MCP protocol server scaffold
│   ├── evals/                    # Evaluation datasets and harness
│   └── tests/                    # Python service tests
│
├── tests/                        # .NET test projects
│   ├── Domain.Tests/             # Entity and domain logic tests
│   ├── Application.Tests/        # Handler and validator tests
│   ├── Infrastructure.Tests/     # Infrastructure adapter tests
│   ├── Architecture.Tests/       # Clean Architecture boundary tests
│   └── Api.Tests/                # Integration and contract tests
│
├── infra/                        # Infrastructure as code
│   ├── docker/                   # Dockerfiles and compose files
│   ├── k8s/                      # Kubernetes manifests
│   ├── terraform/                # Terraform configurations
│   └── pipelines/                # CI/CD pipeline definitions
│
├── specs/001-listing-copilot/    # Feature specification and design artifacts
└── .specify/memory/              # Project constitution and governance
```

---

## How to Use

### Quick Start (Local Development)

```bash
# 1. Start dependencies
docker compose up -d postgres redis

# 2. Run database migrations
dotnet ef database update -p src/Infrastructure -s src/WebApi

# 3. Start the API
dotnet run --project src/WebApi
```

The API is available at `http://localhost:5000` and the SPA dashboard at the same address. The Scalar API reference UI is at `http://localhost:5000/scalar/v1`.

### Generate an Auth Token (Development)

```bash
# The system ships with a TokenService helper:
POST /api/v1/auth/token
# Returns a JWT valid for 7 days with configurable roles
```

### End-to-End Demo Flow

**Step 1: Import a listing**
```bash
curl -X POST http://localhost:5000/api/v1/listings/import \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "externalMlsId": "MLS-001",
    "propertyData": {
      "address": "123 Main St",
      "city": "Springfield",
      "state": "IL",
      "price": 450000,
      "bedrooms": 3,
      "bathrooms": 2,
      "squareFeet": 1800
    }
  }'
```

**Step 2: Generate a description**
```bash
curl -X POST http://localhost:5000/api/v1/listings/$ID/descriptions/generate \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{"includeHighlights": true, "highlightCount": 5}'
```

**Step 3: Run a compliance check**
```bash
curl -X POST http://localhost:5000/api/v1/listings/$ID/compliance/check \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{"descriptionId": "$DESC_ID"}'
```

**Step 4: Generate a CMA**
```bash
curl -X POST http://localhost:5000/api/v1/listings/$ID/cma/generate \
  -H "Authorization: Bearer $TOKEN"
```

**Step 5: Build a marketing kit**
```bash
curl -X POST http://localhost:5000/api/v1/listings/$ID/marketing/build \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "descriptionId": "$DESC_ID",
    "platforms": ["facebook", "instagram"]
  }'
```

### Testing

```bash
# Run all .NET tests
dotnet test -c Release

# Run Python AI service tests
cd ai && python -m pytest
```

**Test coverage:** 51 .NET tests (domain logic, handlers, validators, architecture boundaries, API integration) + 27 Python tests (generation, compliance, CMA, translation, models)

---

## API Contracts

All endpoints are prefixed with `/api/v1` and require JWT Bearer authentication. Responses use JSON format; errors follow RFC 7807 problem-detail convention.

| Method | Endpoint | Description |
|--------|----------|-------------|
| `POST` | `/api/v1/listings/import` | Import MLS data and photos |
| `GET` | `/api/v1/listings` | List listings by agent (paginated) |
| `GET` | `/api/v1/listings/{id}` | Get listing detail |
| `POST` | `/api/v1/listings/{id}/descriptions/generate` | Generate description and highlights |
| `POST` | `/api/v1/listings/{id}/descriptions/{descId}/revise` | Auto or manual revision |
| `GET` | `/api/v1/listings/{id}/descriptions` | List descriptions for a listing |
| `POST` | `/api/v1/listings/{id}/compliance/check` | Run fair-housing compliance check |
| `GET` | `/api/v1/listings/{id}/compliance` | List compliance checks |
| `POST` | `/api/v1/listings/{id}/cma/generate` | Generate CMA draft |
| `GET` | `/api/v1/listings/{id}/cma` | List CMA drafts |
| `POST` | `/api/v1/listings/{id}/marketing/build` | Build marketing kit |
| `GET` | `/api/v1/listings/{id}/marketing` | List marketing kits |
| `GET` | `/health` | Health check endpoint |

---

## Data Model

### Entity Relationships

```
BrandTemplate (N) ── (1) Brokerage ── (N) AgentAccount
    │                                            │
    │                                            │ (has listings)
    └── (optional override)                      │
              │                                  ▼
              └─────────────────→ Listing ←─── ComplianceCheck (N)
                                        │              │
                                        ├──→ Description (N)
                                        │        │
                                        │        └──→ ComplianceCheck (N)
                                        │
                                        ├──→ MarketingKit (N)
                                        │
                                        └──→ CmaDraft (N)
```

### Core Entities

| Entity | Key Fields | Purpose |
|--------|-----------|---------|
| `Listing` | Id, TenantId, ExternalMlsId, PropertyData (jsonb), State, Version | Central property record |
| `AgentAccount` | Id, Email, Role, BrokerageId, ExternalIdentityId | User profile |
| `Description` | Id, ListingId, VersionNumber, Body, Highlights, Source | Generated copy |
| `ComplianceCheck` | Id, ListingId, Status, FlaggedTerms (jsonb), CheckedAt | Fair-housing audit |
| `CmaDraft` | Id, ListingId, ComparableProperties (jsonb), PriceRange | Market analysis |
| `MarketingKit` | Id, ListingId, SocialPosts (jsonb), EmailTemplate | Marketing assets |
| `BrandTemplate` | Id, BrokerageId, PrimaryColor, LogoUrl, FontFamily, Tone | Branding config |

### Listing State Machine

```
Draft → Ingested → ContentPrepared → ComplianceChecked → Published
                                                              │
                                              ┌───────────────┘
                                              ▼
                                         Archived / Removed
```

All entities inherit `AuditableEntity` with auto-managed `CreatedOn` and `UpdatedOn` timestamps.

---

## Security & Compliance

### Multi-Tenant Isolation

- **Row-Level Security (RLS)** enforced at the database level on every tenant-sensitive table
- `TenantId` is derived from the authenticated user's JWT claims — never from client input
- RLS policies filter through the `app.tenant_id` PostgreSQL session variable
- Child table isolation uses subqueries through their parent Listing relationship

### Authentication & Authorization

- **JWT-based authentication** with OIDC-compatible identity providers (Entra ID / Auth0)
- **Three user roles** with distinct permissions:

| Role | Listings | Descriptions | Compliance | CMA | Marketing |
|------|----------|--------------|------------|-----|-----------|
| Agent | Full CRUD | Create, Revise | Run checks | Generate | Build |
| Marketing Lead | View | View | View results | — | Build |
| Coordinator | View | View | View results | View | — |

### Fair-Housing Compliance

- Every generated description is checked against US Fair Housing Act prohibited categories
- Dual detection: **LLM-based** review (context-aware) + **rule-based** pattern matching (deterministic)
- Indeterminate results flagged for human review
- Append-only audit log preserves every compliance check result with timestamp

### PII Protection

- `AiGuardrailBehavior` MediatR pipeline behavior redacts emails, phone numbers, and SSNs before AI calls
- PII fields identified in MLS data schema and redacted before reaching model inference

### Audit Logging

- Compliance checks are immutable — cannot be modified or deleted after creation
- All state-changing actions are recorded in structured JSON logs
- Daily rotating log files with 90-day retention: `logs/listably-YYYYMMDD.json`
- CRUD create operations are additionally logged to dedicated `logs/crud/` files

---

## Performance & Scalability

### Targets

| Metric | Target |
|--------|--------|
| Listing ingestion (incl. photos) | < 3 minutes |
| Description generation (p95) | < 30 seconds |
| Compliance check (p95) | < 10 seconds |
| AI first-token latency | < 1.5 seconds |
| API reads (p95) | < 200 ms |
| API writes (p95) | < 400 ms |
| Concurrent agents | 100+ (scaling to thousands) |

### Architecture for Scale

- **Stateless API** — horizontal scaling via Kubernetes
- **Redis caching** — cache-aside pattern for frequently accessed data
- **MassTransit outbox** — reliable async messaging without durability gaps
- **Python AI service** — independently scalable, GPU nodes for inference
- **PostgreSQL + pgvector** — operational and vector queries in one database
- **Rate limiting** — 100 requests/minute per client to prevent abuse

---

## Development & Deployment

### CI/CD Pipeline

```
[Commit] → [Restore] → [Build] → [Test] → [AI Eval] → [SAST/SCA]
    → [Container Build + Sign] → [Deploy to Staging]
    → [Smoke/Contract Tests] → [Progressive Prod Rollout]
```

Gates in order:
1. Code compiles with zero warnings
2. All unit/integration tests pass
3. Architecture boundary tests pass (ArchUnitNET)
4. AI evaluation thresholds met
5. SAST/SCA/secret scanning passes
6. Container image signed (cosign)
7. Staging smoke tests pass
8. Production rollout via progressive exposure

### Local Development

```bash
# Start all services
docker compose up -d

# Run API only (with AI stubs)
dotnet run --project src/WebApi

# Run AI service only
cd ai && uvicorn main:app --reload

# Run all .NET tests
dotnet test -c Release --no-build

# Run Python tests
cd ai && python -m pytest
```

---

## Success Criteria

| Criterion | Target | Measured By |
|-----------|--------|-------------|
| **SC-001** | Ingestion → description in < 3 min | Load test scripts |
| **SC-002** | Generation < 30 seconds p95 | Performance benchmarks |
| **SC-003** | ≥ 90% pass compliance first try | Eval dataset + CI gate |
| **SC-004** | Compliance check < 10 seconds p95 | Performance benchmarks |
| **SC-005** | Full package in < 5 minutes | End-to-end timing script |
| **SC-006** | 100 concurrent agents, p95 < 1.5× baseline | k6 load tests |
| **SC-007** | False positive rate < 5% | Eval dataset + CI gate |
| **SC-008** | BLEU ≥ 0.6 or ≥ 80% reviewer agreement | Cross-language eval |

---

## Monitoring & Operations

### Logging

All system output is **structured JSON** with the following log destinations:

| Log | Location (local) | Format | Retention |
|-----|-----------------|--------|-----------|
| Main application log | `logs/listably-YYYYMMDD.json` | JSON (RenderedCompactJsonFormatter) | 90 days |
| CRUD create operations | `logs/crud/create-listably-YYYYMMDD.json` | JSON | 90 days |
| AI service log | `logs/ai/listably-ai-YYYYMMDD.json` | JSON | 90 days |
| AI CRUD operations | `logs/ai/crud/create-{entity}-YYYYMMDD.json` | JSON | 90 days |
| Console (stdout) | — | JSON | Container stdout |

### Health Checks

- `GET /health` — Liveness probe (returns 200 when API is operational)
- AI service health reported through `GET /health` on the Python service

---

## Glossary

| Term | Definition |
|------|------------|
| **MLS** | Multiple Listing Service — a database of property listings used by real estate agents |
| **CMA** | Comparable Market Analysis — a report comparing a property to similar sold/active listings |
| **Fair Housing Act** | US federal law (42 U.S.C. §§ 3601–3619) prohibiting discrimination in housing |
| **CQRS** | Command Query Responsibility Segregation — separate models for reads and writes |
| **RLS** | Row-Level Security — database-level tenant isolation |
| **JWT** | JSON Web Token — authentication token format |
| **OIDC** | OpenID Connect — authentication protocol built on OAuth 2.0 |
| **RAG** | Retrieval-Augmented Generation — AI pattern that grounds outputs in retrieved data |
| **MCP** | Model Context Protocol — standardized AI tool-calling interface |
| **Pgvector** | PostgreSQL extension for vector similarity search |
| **Brand Template** | Brokerage-level visual identity configuration (colors, fonts, logo) |
