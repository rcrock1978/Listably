import logging

from fastapi import FastAPI
from shared.logger import configure_logging

from services.generation.generate import router as generation_router
from services.compliance.check import router as compliance_router
from services.cma.generate import router as cma_router
from services.translation.translate import router as translation_router
from services.marketing.build_kit import router as marketing_router

# Configure structured JSON logging
configure_logging(
    log_dir="logs/ai",
    level=logging.DEBUG,
    console=True,
    json_file=True,
    crud_routing=True,
)

logger = logging.getLogger("listably")
logger.info("Starting Listably AI Service v0.2.0")

app = FastAPI(title="Listably AI Service", version="0.2.0")

app.include_router(generation_router, prefix="/api/v1/generation", tags=["generation"])
app.include_router(compliance_router, prefix="/api/v1/compliance", tags=["compliance"])
app.include_router(cma_router, prefix="/api/v1/cma", tags=["cma"])
app.include_router(translation_router, prefix="/api/v1/translation", tags=["translation"])
app.include_router(marketing_router, prefix="/api/v1/marketing", tags=["marketing"])


@app.get("/health")
async def health():
    logger.debug("Health check requested")
    return {"status": "ok"}

# Log registered routes at startup
for route in app.routes:
    if hasattr(route, "methods") and route.path:
        logger.debug("Registered route: {methods} {path}", extra={"methods": route.methods, "path": route.path})

