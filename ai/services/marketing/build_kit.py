import logging
from typing import Optional

from fastapi import APIRouter
from langchain_core.messages import HumanMessage, SystemMessage

from shared.models import MarketingKitRequest, MarketingKitResponse, SocialPost
from shared.llm import get_chat_model

logger = logging.getLogger(__name__)
router = APIRouter()


def _build_template_kit(request: MarketingKitRequest) -> MarketingKitResponse:
    posts = []
    for platform in request.platforms:
        content = _platform_template(platform, request)
        posts.append(SocialPost(platform=platform, content=content))

    email = (
        "<html><body style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>"
        "<h1>Just Listed — New Property Available</h1>"
        "<p>We're excited to present our newest listing to the market. "
        "This property offers exceptional value and is ready for showings.</p>"
        "<hr>"
        "<p>Contact your agent today to schedule a private tour.</p>"
        "<p style='color: #666; font-size: 12px;'>"
        "Presented by Listably | Professional Real Estate Services"
        "</p></body></html>"
    )

    return MarketingKitResponse(socialPosts=posts, emailTemplate=email)


def _platform_template(platform: str, request: MarketingKitRequest) -> str:
    platform = platform.lower()
    if platform == "facebook":
        return (
            "🏡 Just Listed! \n\n"
            "We are thrilled to bring this stunning property to the market. "
            "With exceptional features and a prime location, "
            "this home won't last long. \n\n"
            "Contact us today for a private showing! "
            "#JustListed #RealEstate #DreamHome"
        )
    elif platform == "instagram":
        return (
            "✨ New Listing Alert! ✨\n\n"
            "Step into your dream home. This beautiful property offers "
            "everything you've been looking for and more. "
            "Swipe up to schedule a tour! \n\n"
            "#NewListing #HomeSweetHome #RealEstate"
        )
    elif platform == "twitter" or platform == "x":
        return (
            "Just listed! A fantastic opportunity in a sought-after location. "
            "Schedule your showing today. #JustListed #RealEstate"
        )
    elif platform == "linkedin":
        return (
            "We are pleased to announce a new listing in our portfolio. "
            "This property represents an excellent opportunity for buyers "
            "seeking quality and value. Contact our team for details."
        )
    else:
        return (
            "Just listed! Check out this amazing property. "
            "Contact us for more details. #JustListed #RealEstate"
        )


async def _generate_with_llm(request: MarketingKitRequest) -> Optional[MarketingKitResponse]:
    try:
        model = get_chat_model(temperature=0.6)
    except (ValueError, ImportError) as e:
        logger.warning("LLM not available for marketing: %s", e)
        return None

    system = SystemMessage(
        content=(
            "You are a real estate marketing copywriter. Generate social media posts "
            "and an HTML email template for a property listing.\n\n"
            "Respond with JSON:\n"
            '{\n'
            '  "socialPosts": [\n'
            '    {"platform": "facebook", "content": "post text here"},\n'
            '    {"platform": "instagram", "content": "post text here"}\n'
            '  ],\n'
            '  "emailTemplate": "<html>email html here</html>"\n'
            '}\n\n'
            "Platforms requested: " + ", ".join(request.platforms) + "\n"
            "Each platform post should be 1-3 sentences, engaging, and include relevant hashtags. "
            "The email template should be a complete HTML document with inline styles, "
            "suitable for sending as a marketing email."
        )
    )
    human = HumanMessage(
        content=(
            f"Generate a marketing kit for listing {request.listingId} "
            f"with description {request.descriptionId}."
        )
    )

    try:
        response = await model.ainvoke([system, human])
    except Exception as e:
        logger.warning("LLM marketing call failed, falling back to template: %s", e)
        return None

    content = response.content.strip()
    if content.startswith("```"):
        content = content.split("\n", 1)[-1]
        content = content.rsplit("```", 1)[0]
    content = content.strip()

    try:
        import json
        data = json.loads(content)
        posts = [SocialPost(**p) for p in data.get("socialPosts", [])]
        return MarketingKitResponse(
            socialPosts=posts,
            emailTemplate=data.get("emailTemplate", ""),
        )
    except Exception as e:
        logger.error("Failed to parse LLM marketing response: %s", e)
        return None


@router.post("/build", response_model=MarketingKitResponse)
async def build_marketing_kit(request: MarketingKitRequest):
    llm_result = await _generate_with_llm(request)
    if llm_result and llm_result.socialPosts:
        return llm_result
    return _build_template_kit(request)
