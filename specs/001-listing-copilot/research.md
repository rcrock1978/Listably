# Research: Listing Copilot

## Resolved Clarifications

### Test Doubles Strategy (.NET)

**Decision**: NSubstitute

**Rationale**: Clean, arrange-act-assert syntax with minimal ceremony. Active
maintenance, strong compatibility with xUnit, and no licensing restrictions.
The most commonly recommended mocking library for new .NET projects post-2023.

**Alternatives considered**:
- **Moq**: Long-standing market leader, but its 2023 license change (FAANG
  clause) created ecosystem uncertainty. Still viable for MIT-licensed OSS but
  avoided for new commercial projects as a precaution.
- **FakeItEasy**: Equally capable, but smaller community and fewer examples.
  Syntax is more verbose for complex setups.

## Technology Best Practices

### .NET 9 / Clean Architecture / CQRS

- Use Carter or minimal API files for endpoint modules — one file per feature
  slice keeps vertical slicing clean.
- MediatR pipeline behaviors for cross-cutting concerns: order matters —
  ValidationBehavior runs first, then Logging, then Transaction, then handler.
- Result<T> pattern as a discriminated union (success vs failure) — not
  exceptions for control flow. Use FluentResults or a custom OneOf-based
  implementation.
- Entity Framework Core: use compiled queries for hot paths; AsNoTracking for
  read-only queries; split queries cautiously (or disable via config).
- Auto-discovery via Scrutor or MediatR's built-in registration for handlers,
  validators, and pipeline behaviors.

### PostgreSQL + pgvector

- Use EF Core migrations with Npgsql. Migration naming convention:
  `YYYYMMDD_ShortDescription`.
- pgvector: index with IVFFlat (faster build, approximate) or HNSW (slower
  build, better recall). Start with IVFFlat for MVP.
- Row-level security (RLS) for multi-tenant isolation: enable per table, create
  a policy that sets `tenant_id` via `app.tenant_id` session variable.

### Python AI Service

- FastAPI for the Python service — async-native, OpenAPI generation, good
  performance.
- LangChain for orchestration (larger ecosystem); LlamaIndex as a fallback if
  RAG-specific abstractions are needed.
- Pydantic v2 for schema validation and settings management.
- uv for dependency management (fast pip-compatible resolver).

### CI/CD

- GitHub Actions with matrix builds for .NET (restore → build → test → publish).
- Python AI service: ruff for linting, mypy for type checking, pytest for
  tests, a separate eval job.
- Architecture boundary tests via ArchUnitNET in a dedicated test project;
  run as part of the regular test suite.
- Container build: multi-stage Dockerfiles, distroless base, non-root user,
  pinned base image digests, cosign signing.
