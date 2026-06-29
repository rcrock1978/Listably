#!/usr/bin/env python3
"""Generate a modern PowerPoint presentation for Listably client/stakeholder review."""

from pptx import Presentation
from pptx.util import Inches, Pt, Emu
from pptx.dml.color import RGBColor
from pptx.enum.text import PP_ALIGN, MSO_ANCHOR
from pptx.enum.shapes import MSO_SHAPE

prs = Presentation()
prs.slide_width = Inches(13.333)
prs.slide_height = Inches(7.5)

# ── Color palette ──
NAVY = RGBColor(0x0B, 0x1D, 0x3A)
TEAL = RGBColor(0x00, 0xA8, 0x9E)
WHITE = RGBColor(0xFF, 0xFF, 0xFF)
LIGHT_GRAY = RGBColor(0xF0, 0xF4, 0xF8)
DARK_TEXT = RGBColor(0x1A, 0x1A, 0x2E)
MEDIUM_GRAY = RGBColor(0x6B, 0x72, 0x88)
ACCENT_GOLD = RGBColor(0xF5, 0xA6, 0x23)


def add_bg(slide, color=NAVY):
    bg = slide.background
    fill = bg.fill
    fill.solid()
    fill.fore_color.rgb = color


def add_shape(slide, left, top, width, height, color):
    shape = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, left, top, width, height)
    shape.fill.solid()
    shape.fill.fore_color.rgb = color
    shape.line.fill.background()
    return shape


def add_rounded_shape(slide, left, top, width, height, color):
    shape = slide.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, left, top, width, height)
    shape.fill.solid()
    shape.fill.fore_color.rgb = color
    shape.line.fill.background()
    shape.shadow.inherit = False
    return shape


def add_text_box(slide, left, top, width, height, text, font_size=18, color=DARK_TEXT,
                 bold=False, alignment=PP_ALIGN.LEFT, font_name="Calibri"):
    txBox = slide.shapes.add_textbox(left, top, width, height)
    tf = txBox.text_frame
    tf.word_wrap = True
    p = tf.paragraphs[0]
    p.text = text
    p.font.size = Pt(font_size)
    p.font.color.rgb = color
    p.font.bold = bold
    p.font.name = font_name
    p.alignment = alignment
    return txBox


def add_bullet_slide(slide, left, top, width, height, items, font_size=16, color=DARK_TEXT):
    txBox = slide.shapes.add_textbox(left, top, width, height)
    tf = txBox.text_frame
    tf.word_wrap = True
    for i, item in enumerate(items):
        if i == 0:
            p = tf.paragraphs[0]
        else:
            p = tf.add_paragraph()
        p.text = item
        p.font.size = Pt(font_size)
        p.font.color.rgb = color
        p.font.name = "Calibri"
        p.space_after = Pt(8)
        p.level = 0
    return txBox


def add_section_header(slide, title, subtitle=""):
    add_bg(slide, NAVY)
    add_shape(slide, Emu(0), Inches(0), Inches(13.333), Inches(0.08), TEAL)
    add_text_box(slide, Inches(1), Inches(2.5), Inches(11.333), Inches(1.2),
                 title, font_size=44, color=WHITE, bold=True)
    if subtitle:
        add_text_box(slide, Inches(1), Inches(3.7), Inches(11.333), Inches(0.8),
                     subtitle, font_size=20, color=RGBColor(0xBB, 0xCC, 0xDD))


def add_feature_card(slide, left, top, width, icon, title, desc):
    card = add_rounded_shape(slide, left, top, width, Inches(2.2), WHITE)
    card.shadow.inherit = False
    add_text_box(slide, left + Inches(0.3), top + Inches(0.2), width - Inches(0.6), Inches(0.5),
                 icon, font_size=28, alignment=PP_ALIGN.CENTER)
    add_text_box(slide, left + Inches(0.3), top + Inches(0.7), width - Inches(0.6), Inches(0.4),
                 title, font_size=14, color=DARK_TEXT, bold=True, alignment=PP_ALIGN.CENTER)
    add_text_box(slide, left + Inches(0.3), top + Inches(1.1), width - Inches(0.6), Inches(1.0),
                 desc, font_size=11, color=MEDIUM_GRAY, alignment=PP_ALIGN.CENTER)


# ═══════════════════════════════════════════════════════════════
# SLIDE 1: TITLE
# ═══════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(prs.slide_layouts[6])  # blank
add_bg(slide, NAVY)
add_shape(slide, Emu(0), Inches(0), Inches(13.333), Inches(0.08), TEAL)

add_text_box(slide, Inches(1), Inches(1.5), Inches(11.333), Inches(1.2),
             "LISTABLY", font_size=60, color=WHITE, bold=True)
add_text_box(slide, Inches(1), Inches(2.8), Inches(11.333), Inches(0.8),
             "AI-Powered Listing Copilot for Real Estate Professionals",
             font_size=24, color=RGBColor(0xBB, 0xCC, 0xDD))
add_text_box(slide, Inches(1), Inches(4.2), Inches(11.333), Inches(0.6),
             "From MLS Data to Market-Ready Listings in Minutes",
             font_size=18, color=TEAL)
add_text_box(slide, Inches(1), Inches(5.5), Inches(11.333), Inches(0.5),
             "Stakeholder Overview  •  June 2026",
             font_size=14, color=MEDIUM_GRAY)


# ═══════════════════════════════════════════════════════════════
# SLIDE 2: THE PROBLEM
# ═══════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(prs.slide_layouts[6])
add_bg(slide, WHITE)
add_shape(slide, Emu(0), Inches(0), Inches(13.333), Inches(0.06), TEAL)

add_text_box(slide, Inches(1), Inches(0.5), Inches(11.333), Inches(0.8),
             "The Problem", font_size=36, color=DARK_TEXT, bold=True)

items = [
    "🔴  30+ minutes per listing writing descriptions, highlights, and marketing copy — by hand",
    "🔴  High liability risk from fair-housing violations in listing descriptions",
    "🔴  Inconsistent quality across agents and brokerages",
    "🔴  Missed opportunities from lack of multi-language and multi-channel marketing",
    "🔴  Manual CMA preparation delays pricing decisions",
]
add_bullet_slide(slide, Inches(1), Inches(1.6), Inches(11.333), Inches(4.5), items, font_size=18, color=DARK_TEXT)

add_shape(slide, Inches(1), Inches(6.2), Inches(11.333), Inches(0.06), TEAL)
add_text_box(slide, Inches(1), Inches(6.4), Inches(11.333), Inches(0.5),
             "Real estate agents waste 10+ hours per week on content that AI can generate in seconds.",
             font_size=14, color=MEDIUM_GRAY, alignment=PP_ALIGN.CENTER)


# ═══════════════════════════════════════════════════════════════
# SLIDE 3: THE SOLUTION
# ═══════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(prs.slide_layouts[6])
add_bg(slide, NAVY)
add_shape(slide, Emu(0), Inches(0), Inches(13.333), Inches(0.08), TEAL)

add_text_box(slide, Inches(1), Inches(0.5), Inches(11.333), Inches(0.8),
             "The Solution", font_size=36, color=WHITE, bold=True)
add_text_box(slide, Inches(1), Inches(1.3), Inches(11.333), Inches(0.5),
             "Reduce listing preparation from 30+ minutes to under 5 minutes",
             font_size=18, color=TEAL)

# Solution cards
solutions = [
    ("🤖", "AI Description\nGeneration", "Professional copy from\nMLS data in seconds"),
    ("🛡️", "Fair-Housing\nCompliance", "Automated checks against\nUS Fair Housing Act"),
    ("📊", "CMA Draft\nAutomation", "Comparable-market analysis\nwith price guidance"),
    ("📱", "Multi-Platform\nMarketing Kit", "Social posts + email\ntemplates in one click"),
    ("🌎", "Multi-Language\nSupport", "Spanish + more with\ncompliant translations"),
]
for i, (icon, title, desc) in enumerate(solutions):
    left = Inches(0.6 + i * 2.5)
    add_feature_card(slide, left, Inches(2.2), Inches(2.2), icon, title, desc)

add_text_box(slide, Inches(1), Inches(5.6), Inches(11.333), Inches(0.5),
             "All powered by a secure, multi-tenant architecture with built-in compliance guardrails",
             font_size=14, color=MEDIUM_GRAY, alignment=PP_ALIGN.CENTER)


# ═══════════════════════════════════════════════════════════════
# SLIDE 4: WHAT IS LISTABLY
# ═══════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(prs.slide_layouts[6])
add_bg(slide, WHITE)
add_shape(slide, Emu(0), Inches(0), Inches(13.333), Inches(0.06), TEAL)

add_text_box(slide, Inches(1), Inches(0.5), Inches(11.333), Inches(0.8),
             "What Is Listably?", font_size=36, color=DARK_TEXT, bold=True)

add_text_box(slide, Inches(1), Inches(1.4), Inches(11.333), Inches(1.0),
             "A multi-tenant web service that helps real estate agents import MLS property data, "
             "generate professional descriptions, check fair-housing compliance, "
             "produce comparable-market analyses, and assemble marketing kits — "
             "all from a single web dashboard.",
             font_size=18, color=DARK_TEXT)

# Three column layout
col_data = [
    ("🎯", "For Agents", "Save hours per listing\nIncrease listing quality\nReduce legal risk"),
    ("🏢", "For Brokerages", "Enforce brand consistency\nScale across teams\nCentralized compliance"),
    ("👥", "For Clients", "Better listing presentations\nFaster time-to-market\nMulti-channel exposure"),
]
for i, (icon, title, desc) in enumerate(col_data):
    left = Inches(0.8 + i * 4.0)
    card = add_rounded_shape(slide, left, Inches(2.8), Inches(3.5), Inches(3.5), LIGHT_GRAY)
    add_text_box(slide, left + Inches(0.3), Inches(2.9), Inches(2.9), Inches(0.7),
                 icon, font_size=40, alignment=PP_ALIGN.CENTER)
    add_text_box(slide, left + Inches(0.3), Inches(3.6), Inches(2.9), Inches(0.5),
                 title, font_size=20, color=DARK_TEXT, bold=True, alignment=PP_ALIGN.CENTER)
    add_text_box(slide, left + Inches(0.3), Inches(4.2), Inches(2.9), Inches(1.5),
                 desc, font_size=14, color=MEDIUM_GRAY, alignment=PP_ALIGN.CENTER)


# ═══════════════════════════════════════════════════════════════
# SLIDE 5: KEY FEATURES
# ═══════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(prs.slide_layouts[6])
add_bg(slide, NAVY)
add_shape(slide, Emu(0), Inches(0), Inches(13.333), Inches(0.08), TEAL)

add_text_box(slide, Inches(1), Inches(0.4), Inches(11.333), Inches(0.7),
             "Key Features", font_size=36, color=WHITE, bold=True)

features = [
    ("📥", "MLS & Photo Ingestion", "Import property data via web form or structured paste.\nUpload JPEG/PNG photos. Validates required fields."),
    ("📝", "Description Generation", "AI writes professional descriptions + 3-5 key highlights.\nText-only fallback when no photos available."),
    ("🛡️", "Fair-Housing Compliance", "Dual detection: LLM-based + rule-based pattern matching.\nAuto-revision + manual edit with re-check."),
    ("📈", "CMA Draft", "Generates comparable properties and suggested price range.\nHandles insufficient data with clear notes."),
    ("📱", "Marketing Kit", "Social posts (Facebook, Instagram, X) + HTML email.\nBrokerage brand template inheritance."),
    ("🌐", "Multi-Language", "Translation with fair-housing compliance preservation.\nSpanish as first supported additional language."),
]
for i, (icon, title, desc) in enumerate(features):
    col = i % 3
    row = i // 3
    left = Inches(0.6 + col * 4.2)
    top = Inches(1.4 + row * 2.8)
    card = add_rounded_shape(slide, left, top, Inches(3.8), Inches(2.5), RGBColor(0x12, 0x2D, 0x52))
    add_text_box(slide, left + Inches(0.3), top + Inches(0.15), Inches(3.2), Inches(0.5),
                 icon, font_size=24)
    add_text_box(slide, left + Inches(0.3), top + Inches(0.6), Inches(3.2), Inches(0.4),
                 title, font_size=15, color=WHITE, bold=True)
    add_text_box(slide, left + Inches(0.3), top + Inches(1.1), Inches(3.2), Inches(1.2),
                 desc, font_size=11, color=RGBColor(0xAA, 0xBB, 0xCC))


# ═══════════════════════════════════════════════════════════════
# SLIDE 6: HOW IT WORKS
# ═══════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(prs.slide_layouts[6])
add_bg(slide, WHITE)
add_shape(slide, Emu(0), Inches(0), Inches(13.333), Inches(0.06), TEAL)

add_text_box(slide, Inches(1), Inches(0.4), Inches(11.333), Inches(0.7),
             "How It Works", font_size=36, color=DARK_TEXT, bold=True)

# Flow steps
steps = [
    ("1", "Ingest", "Import MLS data\nand listing photos"),
    ("2", "Generate", "AI creates description\nand key highlights"),
    ("3", "Check", "Fair-housing compliance\nverification"),
    ("4", "Revise", "Auto-fix or\nmanual edit"),
    ("5", "Publish", "CMA, marketing kit,\nmulti-language output"),
]
for i, (num, title, desc) in enumerate(steps):
    left = Inches(0.8 + i * 2.5)
    # Circle with number
    circle = slide.shapes.add_shape(MSO_SHAPE.OVAL, left + Inches(0.7), Inches(1.5), Inches(0.7), Inches(0.7))
    circle.fill.solid()
    circle.fill.fore_color.rgb = TEAL
    circle.line.fill.background()
    tf = circle.text_frame
    tf.word_wrap = False
    p = tf.paragraphs[0]
    p.text = num
    p.font.size = Pt(22)
    p.font.color.rgb = WHITE
    p.font.bold = True
    p.font.name = "Calibri"
    p.alignment = PP_ALIGN.CENTER

    # Arrow between steps (except last)
    if i < len(steps) - 1:
        add_text_box(slide, left + Inches(1.5), Inches(1.6), Inches(1.0), Inches(0.5),
                     "→", font_size=28, color=TEAL, alignment=PP_ALIGN.CENTER)

    # Title and description
    add_text_box(slide, left, Inches(2.5), Inches(2.2), Inches(0.4),
                 title, font_size=18, color=DARK_TEXT, bold=True, alignment=PP_ALIGN.CENTER)
    add_text_box(slide, left, Inches(2.9), Inches(2.2), Inches(0.8),
                 desc, font_size=13, color=MEDIUM_GRAY, alignment=PP_ALIGN.CENTER)

# Bottom section: Web Dashboard
add_shape(slide, Inches(1), Inches(4.2), Inches(11.333), Inches(0.06), TEAL)
add_text_box(slide, Inches(1), Inches(4.5), Inches(11.333), Inches(0.5),
             "All through a Single-Page Application Dashboard", font_size=18, color=DARK_TEXT, bold=True, alignment=PP_ALIGN.CENTER)
add_text_box(slide, Inches(1.5), Inches(5.0), Inches(10.333), Inches(1.0),
             "Agents log in → Dashboard shows all listings → Click to import, describe, check compliance, "
             "generate CMA, or build a marketing kit → All actions update in real-time without page reloads",
             font_size=14, color=MEDIUM_GRAY, alignment=PP_ALIGN.CENTER)


# ═══════════════════════════════════════════════════════════════
# SLIDE 7: ARCHITECTURE OVERVIEW
# ═══════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(prs.slide_layouts[6])
add_bg(slide, NAVY)
add_shape(slide, Emu(0), Inches(0), Inches(13.333), Inches(0.08), TEAL)

add_text_box(slide, Inches(1), Inches(0.4), Inches(11.333), Inches(0.7),
             "Architecture Overview", font_size=36, color=WHITE, bold=True)

# Architecture layers (simplified block diagram)
layers = [
    ("Browser (SPA)", "Vanilla JS • HTML5 Templates • CSS3", TEAL),
    (".NET REST API", "ASP.NET Core • C# 13 • MediatR CQRS • FluentValidation", RGBColor(0x15, 0x3D, 0x6B)),
    ("Application Layer", "Vertical Slices • Pipeline Behaviors • Result<T> Pattern", RGBColor(0x1A, 0x4A, 0x7A)),
    ("Infrastructure", "EF Core • PostgreSQL • Redis • MassTransit • Blob Storage", RGBColor(0x20, 0x58, 0x8A)),
    ("Python AI Service", "FastAPI • LangChain • Pydantic • Ollama/OpenAI/Anthropic", RGBColor(0x26, 0x66, 0x9A)),
]
for i, (name, desc, color) in enumerate(layers):
    top = Inches(1.3 + i * 1.1)
    bar = add_rounded_shape(slide, Inches(0.8), top, Inches(11.7), Inches(0.9), color)
    add_text_box(slide, Inches(1.1), top + Inches(0.08), Inches(4.0), Inches(0.4),
                 name, font_size=16, color=WHITE, bold=True)
    add_text_box(slide, Inches(1.1), top + Inches(0.45), Inches(11.0), Inches(0.35),
                 desc, font_size=11, color=RGBColor(0xCC, 0xDD, 0xEE))

add_text_box(slide, Inches(1), Inches(6.8), Inches(11.333), Inches(0.4),
             "Clean Architecture • Strict inward-only dependencies • Enforced by ArchUnitNET tests",
             font_size=12, color=MEDIUM_GRAY, alignment=PP_ALIGN.CENTER)


# ═══════════════════════════════════════════════════════════════
# SLIDE 8: TECH STACK
# ═══════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(prs.slide_layouts[6])
add_bg(slide, WHITE)
add_shape(slide, Emu(0), Inches(0), Inches(13.333), Inches(0.06), TEAL)

add_text_box(slide, Inches(1), Inches(0.4), Inches(11.333), Inches(0.7),
             "Technology Stack", font_size=36, color=DARK_TEXT, bold=True)

stacks = [
    ("Backend", [
        ".NET 10 / C# 13",
        "ASP.NET Core Minimal APIs",
        "MediatR (CQRS)",
        "Entity Framework Core",
        "PostgreSQL + pgvector",
        "MassTransit + Outbox",
    ]),
    ("AI Service", [
        "Python 3.12",
        "FastAPI",
        "LangChain",
        "Ollama (dev) / OpenAI / Anthropic",
        "Pydantic v2",
        "RAG Pipeline",
    ]),
    ("Infrastructure", [
        "Redis (Caching)",
        "Docker / Docker Compose",
        "Kubernetes (AKS)",
        "Terraform",
        "GitHub Actions CI/CD",
        "Azure Blob / S3 Storage",
    ]),
    ("Quality", [
        "Serilog (Structured JSON Logs)",
        "xUnit + FluentAssertions",
        "ArchUnitNET (Architecture)",
        "NSubstitute (Mocking)",
        "pytest (Python)",
        "k6 Load Testing",
    ]),
]
for i, (title, items) in enumerate(stacks):
    left = Inches(0.6 + i * 3.15)
    card = add_rounded_shape(slide, left, Inches(1.3), Inches(2.9), Inches(5.5), LIGHT_GRAY)
    add_text_box(slide, left + Inches(0.2), Inches(1.4), Inches(2.5), Inches(0.5),
                 title, font_size=18, color=TEAL, bold=True, alignment=PP_ALIGN.CENTER)
    add_shape(slide, left + Inches(0.3), Inches(1.9), Inches(2.3), Inches(0.04), TEAL)
    for j, item in enumerate(items):
        add_text_box(slide, left + Inches(0.3), Inches(2.2 + j * 0.55), Inches(2.3), Inches(0.5),
                     f"✦  {item}", font_size=13, color=DARK_TEXT)


# ═══════════════════════════════════════════════════════════════
# SLIDE 9: SECURITY & COMPLIANCE
# ═══════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(prs.slide_layouts[6])
add_bg(slide, NAVY)
add_shape(slide, Emu(0), Inches(0), Inches(13.333), Inches(0.08), TEAL)

add_text_box(slide, Inches(1), Inches(0.4), Inches(11.333), Inches(0.7),
             "Security & Compliance", font_size=36, color=WHITE, bold=True)

sec_items = [
    ("🔐", "Multi-Tenant Isolation", "Row-Level Security on every table.\nTenant ID from JWT claims.\nRLS enforced at database level."),
    ("🛡️", "Fair-Housing Compliance", "LLM + rule-based dual detection.\nAppend-only audit log.\nImmutable compliance records."),
    ("👤", "Role-Based Access Control", "Three roles: Agent, Marketing Lead,\nCoordinator. Feature-level\nvisibility enforcement."),
    ("🔍", "PII Protection", "AI Guardrail pipeline behavior.\nEmail, phone, SSN redaction\nbefore model inference."),
    ("📋", "Audit Trail", "All compliance checks logged\nwith timestamps. Structured\nJSON logs, 90-day retention."),
]
for i, (icon, title, desc) in enumerate(sec_items):
    left = Inches(0.4 + i * 2.6)
    card = add_rounded_shape(slide, left, Inches(1.4), Inches(2.4), Inches(4.5), RGBColor(0x12, 0x2D, 0x52))
    add_text_box(slide, left + Inches(0.2), Inches(1.5), Inches(2.0), Inches(0.5),
                 icon, font_size=32, alignment=PP_ALIGN.CENTER)
    add_text_box(slide, left + Inches(0.2), Inches(2.0), Inches(2.0), Inches(0.5),
                 title, font_size=14, color=WHITE, bold=True, alignment=PP_ALIGN.CENTER)
    add_text_box(slide, left + Inches(0.2), Inches(2.6), Inches(2.0), Inches(2.0),
                 desc, font_size=11, color=RGBColor(0xBB, 0xCC, 0xDD), alignment=PP_ALIGN.CENTER)

add_text_box(slide, Inches(1), Inches(6.3), Inches(11.333), Inches(0.5),
             "SOC 2 / GDPR / CCPA readiness by construction  •  SAST/SCA/Secret scanning in CI/CD",
             font_size=13, color=MEDIUM_GRAY, alignment=PP_ALIGN.CENTER)


# ═══════════════════════════════════════════════════════════════
# SLIDE 10: LISTING LIFECYCLE
# ═══════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(prs.slide_layouts[6])
add_bg(slide, WHITE)
add_shape(slide, Emu(0), Inches(0), Inches(13.333), Inches(0.06), TEAL)

add_text_box(slide, Inches(1), Inches(0.4), Inches(11.333), Inches(0.7),
             "Listing Lifecycle", font_size=36, color=DARK_TEXT, bold=True)

states = [
    ("📄", "Draft", "LIGHT_GRAY"),
    ("📥", "Ingested", "TEAL"),
    ("✏️", "Content\nPrepared", "TEAL"),
    ("✅", "Compliance\nChecked", "TEAL"),
    ("🚀", "Published", "TEAL"),
    ("📦", "Archived", "MEDIUM_GRAY"),
    ("🗑️", "Removed", "MEDIUM_GRAY"),
]
for i, (icon, label, _) in enumerate(states):
    left = Inches(0.6 + i * 1.85)
    box = add_rounded_shape(slide, left, Inches(1.5), Inches(1.6), Inches(1.8), LIGHT_GRAY)
    add_text_box(slide, left, Inches(1.55), Inches(1.6), Inches(0.6),
                 icon, font_size=28, alignment=PP_ALIGN.CENTER)
    add_text_box(slide, left, Inches(2.2), Inches(1.6), Inches(0.8),
                 label, font_size=13, color=DARK_TEXT, bold=True, alignment=PP_ALIGN.CENTER)
    if i < len(states) - 1:
        add_text_box(slide, left + Inches(1.5), Inches(1.9), Inches(0.7), Inches(0.5),
                     "→", font_size=24, color=TEAL, alignment=PP_ALIGN.CENTER)

# Description of transitions
add_text_box(slide, Inches(0.8), Inches(3.6), Inches(11.733), Inches(0.8),
             "Listings progress through a defined state machine with version tracking and revision history.\n"
             "Each state transition is logged and audited. Archived and Removed are terminal states.",
             font_size=14, color=MEDIUM_GRAY, alignment=PP_ALIGN.CENTER)


# ═══════════════════════════════════════════════════════════════
# SLIDE 11: SUCCESS METRICS
# ═══════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(prs.slide_layouts[6])
add_bg(slide, NAVY)
add_shape(slide, Emu(0), Inches(0), Inches(13.333), Inches(0.08), TEAL)

add_text_box(slide, Inches(1), Inches(0.4), Inches(11.333), Inches(0.7),
             "Performance & Success Metrics", font_size=36, color=WHITE, bold=True)

metrics = [
    ("3 min", "Ingestion → Generated\nDescription", "Including photo upload"),
    ("30 sec", "Description Generation\n(p95 latency)", "From request to complete"),
    ("10 sec", "Compliance Check\n(p95 latency)", "LLM + rule-based analysis"),
    ("5 min", "Full Listing Package\nEnd to End", "vs. 30+ minutes manual"),
    ("100+", "Concurrent Agents\nSupported", "Scaling to thousands"),
    ("90%", "First-Pass Compliance\nPass Rate", "Minimum target threshold"),
]
for i, (value, title, desc) in enumerate(metrics):
    col = i % 3
    row = i // 3
    left = Inches(0.8 + col * 4.2)
    top = Inches(1.4 + row * 2.8)
    card = add_rounded_shape(slide, left, top, Inches(3.8), Inches(2.4), RGBColor(0x12, 0x2D, 0x52))
    add_text_box(slide, left, top + Inches(0.2), Inches(3.8), Inches(0.8),
                 value, font_size=40, color=TEAL, bold=True, alignment=PP_ALIGN.CENTER)
    add_text_box(slide, left + Inches(0.3), top + Inches(1.0), Inches(3.2), Inches(0.5),
                 title, font_size=14, color=WHITE, bold=True, alignment=PP_ALIGN.CENTER)
    add_text_box(slide, left + Inches(0.3), top + Inches(1.5), Inches(3.2), Inches(0.6),
                 desc, font_size=11, color=RGBColor(0xAA, 0xBB, 0xCC), alignment=PP_ALIGN.CENTER)


# ═══════════════════════════════════════════════════════════════
# SLIDE 12: TESTING & QUALITY
# ═══════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(prs.slide_layouts[6])
add_bg(slide, WHITE)
add_shape(slide, Emu(0), Inches(0), Inches(13.333), Inches(0.06), TEAL)

add_text_box(slide, Inches(1), Inches(0.4), Inches(11.333), Inches(0.7),
             "Testing & Quality Assurance", font_size=36, color=DARK_TEXT, bold=True)

add_text_box(slide, Inches(1), Inches(1.2), Inches(11.333), Inches(0.5),
             "78 automated tests across .NET and Python — every commit validated in CI",
             font_size=16, color=MEDIUM_GRAY)

test_areas = [
    ("51", "C# Tests", [
        "Domain logic and entities",
        "Handler command/query behavior",
        "FluentValidation rules",
        "Clean Architecture boundaries",
        "API integration & contracts",
    ]),
    ("27", "Python Tests", [
        "Description generation",
        "Compliance check logic",
        "CMA generation",
        "Translation quality",
        "Model validation",
    ]),
    ("CI Gates", "Pipeline Stages", [
        "Build → Test → AI Eval",
        "Architecture boundary check",
        "SAST / SCA / Secret scan",
        "Container build + sign",
        "Staging smoke tests",
    ]),
]
for i, (title, subtitle, items) in enumerate(test_areas):
    left = Inches(0.5 + i * 4.2)
    card = add_rounded_shape(slide, left, Inches(1.9), Inches(3.9), Inches(5.0), LIGHT_GRAY)
    if title.isdigit():
        add_text_box(slide, left, Inches(2.0), Inches(3.9), Inches(0.7),
                     title, font_size=36, color=TEAL, bold=True, alignment=PP_ALIGN.CENTER)
    else:
        add_text_box(slide, left + Inches(0.3), Inches(2.0), Inches(3.3), Inches(0.5),
                     title, font_size=22, color=TEAL, bold=True)
    add_text_box(slide, left + Inches(0.3), Inches(2.8), Inches(3.3), Inches(0.4),
                 subtitle, font_size=14, color=DARK_TEXT, bold=True)
    for j, item in enumerate(items):
        add_text_box(slide, left + Inches(0.3), Inches(3.3 + j * 0.5), Inches(3.3), Inches(0.5),
                     f"✓  {item}", font_size=13, color=MEDIUM_GRAY)


# ═══════════════════════════════════════════════════════════════
# SLIDE 13: PROJECT STATUS
# ═══════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(prs.slide_layouts[6])
add_bg(slide, NAVY)
add_shape(slide, Emu(0), Inches(0), Inches(13.333), Inches(0.08), TEAL)

add_text_box(slide, Inches(1), Inches(0.4), Inches(11.333), Inches(0.7),
             "Project Status", font_size=36, color=WHITE, bold=True)

add_text_box(slide, Inches(1), Inches(1.3), Inches(11.333), Inches(0.5),
             "Feature: Listing Copilot — Implementation Complete",
             font_size=20, color=TEAL)

status_items = [
    ("✅", "MLS & Photo Ingestion", "Complete with validation and error handling"),
    ("✅", "Description Generation", "Complete with AI + template fallback"),
    ("✅", "Fair-Housing Compliance", "Complete with dual detection and audit"),
    ("✅", "CMA Draft", "Complete with insufficient-data handling"),
    ("✅", "Marketing Kit", "Complete with brand template inheritance"),
    ("✅", "Multi-Language Output", "Complete with compliance preservation"),
    ("✅", "Web Dashboard", "Complete SPA for all workflows"),
    ("✅", "Security & Architecture", "RLS, RBAC, ArchUnitNET, structured logging"),
]
for i, (icon, title, desc) in enumerate(status_items):
    col = i % 2
    row = i // 2
    left = Inches(0.8 + col * 6.2)
    top = Inches(2.0 + row * 1.2)
    add_text_box(slide, left, top, Inches(0.5), Inches(0.5),
                 icon, font_size=20)
    add_text_box(slide, left + Inches(0.5), top - Inches(0.05), Inches(5.2), Inches(0.35),
                 title, font_size=15, color=WHITE, bold=True)
    add_text_box(slide, left + Inches(0.5), top + Inches(0.3), Inches(5.2), Inches(0.35),
                 desc, font_size=12, color=RGBColor(0xBB, 0xCC, 0xDD))

add_text_box(slide, Inches(1), Inches(6.5), Inches(11.333), Inches(0.5),
             "202 files  •  13,706 lines of code  •  0 build warnings  •  78 passing tests",
             font_size=12, color=MEDIUM_GRAY, alignment=PP_ALIGN.CENTER)


# ═══════════════════════════════════════════════════════════════
# SLIDE 14: NEXT STEPS
# ═══════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(prs.slide_layouts[6])
add_bg(slide, WHITE)
add_shape(slide, Emu(0), Inches(0), Inches(13.333), Inches(0.06), TEAL)

add_text_box(slide, Inches(1), Inches(0.5), Inches(11.333), Inches(0.8),
             "Next Steps", font_size=36, color=DARK_TEXT, bold=True)

steps = [
    ("🚀", "Deploy to Staging", "Deploy .NET API + Python AI service to\nKubernetes staging environment.\nRun integration smoke tests."),
    ("🧪", "Performance Validation", "Execute k6 load tests for 100 concurrent\nagents. Validate all success criteria\nlatency targets."),
    ("🔒", "Production Hardening", "Enable OIDC with Entra ID / Auth0.\nConfigure production PostgreSQL,\nRedis, and blob storage."),
    ("📱", "User Acceptance Testing", "Onboard pilot agents for hands-on\nvalidation. Collect feedback on\nUX and generated quality."),
    ("🌍", "Expand & Iterate", "Additional languages, MLS API\nintegration, mobile app, advanced\nanalytics dashboard."),
]
for i, (icon, title, desc) in enumerate(steps):
    left = Inches(0.5 + i * 2.55)
    card = add_rounded_shape(slide, left, Inches(1.6), Inches(2.35), Inches(4.5), LIGHT_GRAY)
    add_text_box(slide, left + Inches(0.2), Inches(1.7), Inches(2.0), Inches(0.5),
                 icon, font_size=32, alignment=PP_ALIGN.CENTER)
    add_text_box(slide, left + Inches(0.2), Inches(2.3), Inches(2.0), Inches(0.5),
                 title, font_size=14, color=DARK_TEXT, bold=True, alignment=PP_ALIGN.CENTER)
    add_text_box(slide, left + Inches(0.15), Inches(2.9), Inches(2.1), Inches(2.5),
                 desc, font_size=11, color=MEDIUM_GRAY, alignment=PP_ALIGN.CENTER)


# ═══════════════════════════════════════════════════════════════
# SLIDE 15: THANK YOU
# ═══════════════════════════════════════════════════════════════
slide = prs.slides.add_slide(prs.slide_layouts[6])
add_bg(slide, NAVY)
add_shape(slide, Emu(0), Inches(0), Inches(13.333), Inches(0.08), TEAL)

add_text_box(slide, Inches(1), Inches(2.0), Inches(11.333), Inches(1.2),
             "Thank You", font_size=52, color=WHITE, bold=True, alignment=PP_ALIGN.CENTER)
add_text_box(slide, Inches(1), Inches(3.3), Inches(11.333), Inches(0.8),
             "Listably — AI-Powered Listing Copilot",
             font_size=24, color=TEAL, alignment=PP_ALIGN.CENTER)
add_text_box(slide, Inches(2), Inches(4.5), Inches(9.333), Inches(0.5),
             "From MLS Data to Market-Ready Listings in Minutes",
             font_size=16, color=MEDIUM_GRAY, alignment=PP_ALIGN.CENTER)
add_text_box(slide, Inches(2), Inches(5.5), Inches(9.333), Inches(0.5),
             "Questions & Discussion",
             font_size=20, color=WHITE, alignment=PP_ALIGN.CENTER)


# ── Save ──
output_path = "/Users/rcrock1978/Documents/PROJECTS/Porfolio_013/Listably/specs/001-listing-copilot/Listably_Presentation.pptx"
prs.save(output_path)
print(f"Saved presentation to: {output_path}")
