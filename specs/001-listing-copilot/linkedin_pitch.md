# LinkedIn Pitch — Listably (120 seconds)

---

**Post:**

I'm excited to share **Listably** — an AI-powered listing copilot I architected and built that helps real estate agents go from MLS data to market-ready listings in under 5 minutes.

**The problem:** Agents spend 30+ minutes per listing writing descriptions, checking compliance, pricing against comparables, and assembling marketing content. That's 10+ hours a week lost to repetitive writing.

**What it does:**
- Agents import MLS data and photos through a web dashboard
- AI generates professional descriptions and 3-5 key highlights in seconds
- Every description runs through a dual fair-housing compliance check (LLM + rule-based)
- Agents can auto-revise flagged content or manually edit with compliance re-check
- One-click CMA drafts, marketing kits (social posts + email), and multi-language output

**The architecture:** .NET 10 / C# 13 REST API (Clean Architecture + CQRS with MediatR) paired with a Python 3.12 AI service (FastAPI + LangChain). PostgreSQL with pgvector, Redis caching, MassTransit messaging, and Serilog structured logging. 78 automated tests, ArchUnitNET-enforced layer boundaries, RLS-based multi-tenancy, and a full CI/CD pipeline.

**Key metric:** Reduced listing preparation workflow from 30+ minutes to under 5 minutes — a 6x improvement.

The feature is built, tested, and ready for staging deployment. Next up: performance validation at 100 concurrent agents and production hardening with OIDC auth.

#RealEstate #Proptech #SoftwareArchitecture #DotNet #Python #AI #CleanArchitecture #CQRS
