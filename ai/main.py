from fastapi import FastAPI

from services.generation.generate import router as generation_router
from services.compliance.check import router as compliance_router
from services.cma.generate import router as cma_router
from services.translation.translate import router as translation_router
from services.marketing.build_kit import router as marketing_router

app = FastAPI(title="Listably AI Service", version="0.2.0")

app.include_router(generation_router, prefix="/api/v1/generation", tags=["generation"])
app.include_router(compliance_router, prefix="/api/v1/compliance", tags=["compliance"])
app.include_router(cma_router, prefix="/api/v1/cma", tags=["cma"])
app.include_router(translation_router, prefix="/api/v1/translation", tags=["translation"])
app.include_router(marketing_router, prefix="/api/v1/marketing", tags=["marketing"])


@app.get("/health")
async def health():
    return {"status": "ok"}
