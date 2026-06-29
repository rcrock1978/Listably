# Listably

Fresh Speckit + OpenCode project. No source code yet.

## Workflow (run in order)

1. `/speckit.specify <feature description>` — creates `specs/<NNN>-feature-name/spec.md`
2. `/speckit.plan` — generates `plan.md`, `research.md`, `data-model.md`, `quickstart.md`, `contracts/`
3. `/speckit.tasks` — generates `tasks.md` with phases per user story
4. `/speckit.implement` — executes tasks from `tasks.md` in order
5. `/speckit.converge` — finds remaining gaps, appends new tasks (repeat until converged)

Additional commands: `/speckit.clarify`, `/speckit.analyze`, `/speckit.checklist`, `/speckit.constitution`, `/speckit.taskstoissues`

## Key paths

- Feature specs: `specs/<NNN>-feature-name/` (sequential numbering per `.specify/init-options.json`)
- Workflow config: `.specify/`
- OpenCode commands: `.opencode/commands/speckit.*.md`
- Constitution: `.specify/memory/constitution.md` (v1.0.0 ratified 2026-06-29)

## AGENTS.md management

Content between `<!-- SPECKIT START -->` and `<!-- SPECKIT END -->` is managed by the agent-context extension. Do not edit it manually — the extension updates it after `/speckit.plan`.

<!-- SPECKIT START -->
For additional context about technologies to be used, project structure,
shell commands, and other important information, read the current plan
at `specs/001-listing-copilot/plan.md`
<!-- SPECKIT END -->

## Notes

- SPA front-end served as static files from `src/WebApi/wwwroot/` — no separate build step.
- Extension hooks (`.specify/extensions.yml`) are enabled for `after_specify` and `after_plan` (agent-context update). They are optional.
- Tech stack: .NET 10 / C# 13 (REST API) + Python 3.12 (AI services), PostgreSQL + pgvector, Redis, Azure/AWS. See `research.md` for resolved decisions.
- Tests: `dotnet test -c Release` runs .NET tests; `cd ai && python -m pytest` runs Python AI tests.
