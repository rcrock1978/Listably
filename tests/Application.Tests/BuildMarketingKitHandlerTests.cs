using Listably.Application.Common.Interfaces;
using Listably.Application.Features.Marketing.BuildKit;
using Listably.Domain.Common;
using Listably.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Listably.Application.Tests;

public class BuildMarketingKitHandlerTests
{
    private readonly IMarketingService _marketingService;
    private readonly IListingRepository _repository;
    private readonly IBrandTemplateRepository _brandTemplateRepo;
    private readonly BuildMarketingKitHandler _handler;

    public BuildMarketingKitHandlerTests()
    {
        _marketingService = Substitute.For<IMarketingService>();
        _repository = Substitute.For<IListingRepository>();
        _brandTemplateRepo = Substitute.For<IBrandTemplateRepository>();
        _handler = new BuildMarketingKitHandler(_marketingService, _repository, _brandTemplateRepo, NullLogger<BuildMarketingKitHandler>.Instance);
    }

    [Fact]
    public async Task Handle_ListingNotFound_ReturnsFailure()
    {
        _repository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((Listing?)null);

        var result = await _handler.Handle(
            new BuildMarketingKitCommand(Guid.NewGuid(), Guid.NewGuid(), ["facebook"], null),
            CancellationToken.None);

        Assert.True(result.IsFailure);
    }

    [Fact]
    public async Task Handle_ValidListing_ReturnsMarketingKit()
    {
        var listingId = Guid.NewGuid();
        _repository.GetByIdAsync(listingId, Arg.Any<CancellationToken>())
            .Returns(new Listing { Id = listingId });

        _marketingService.BuildKitAsync(Arg.Any<MarketingKitRequest>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(new MarketingKitResponse
            {
                SocialPosts = [new SocialPost { Platform = "facebook", Content = "Just listed!" }],
                EmailTemplate = "<html>template</html>"
            }));

        var result = await _handler.Handle(
            new BuildMarketingKitCommand(listingId, Guid.NewGuid(), ["facebook"], null),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Single(result.Value!.SocialPosts);
        Assert.Equal("facebook", result.Value.SocialPosts[0].Platform);
        Assert.Equal("<html>template</html>", result.Value.EmailTemplate);
    }
}
