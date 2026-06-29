using Listably.Application.Common.Interfaces;
using Listably.Application.Features.Cma.GenerateDraft;
using Listably.Domain.Common;
using Listably.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Listably.Application.Tests;

public class GenerateCmaDraftHandlerTests
{
    private readonly ICmaService _cmaService;
    private readonly IListingRepository _repository;
    private readonly GenerateCmaDraftHandler _handler;

    public GenerateCmaDraftHandlerTests()
    {
        _cmaService = Substitute.For<ICmaService>();
        _repository = Substitute.For<IListingRepository>();
        _handler = new GenerateCmaDraftHandler(_cmaService, _repository, NullLogger<GenerateCmaDraftHandler>.Instance);
    }

    [Fact]
    public async Task Handle_ListingNotFound_ReturnsFailure()
    {
        _repository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((Listing?)null);

        var result = await _handler.Handle(new GenerateCmaDraftCommand(Guid.NewGuid()), CancellationToken.None);
        Assert.True(result.IsFailure);
    }

    [Fact]
    public async Task Handle_ValidListing_ReturnsCmaDraft()
    {
        var listingId = Guid.NewGuid();
        _repository.GetByIdAsync(listingId, Arg.Any<CancellationToken>())
            .Returns(new Listing { Id = listingId });

        _cmaService.GenerateAsync(Arg.Any<CmaRequest>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(new CmaResponse
            {
                ComparableProperties = [new ComparableProperty { Address = "456 Oak", Price = 425000m, Sqft = 1750, Distance = 0.3 }],
                SuggestedPriceRangeLow = 400000m,
                SuggestedPriceRangeHigh = 450000m,
                MarketNotes = "Stable market"
            }));

        var result = await _handler.Handle(new GenerateCmaDraftCommand(listingId), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Single(result.Value!.ComparableProperties);
        Assert.Equal(400000m, result.Value.SuggestedPriceRangeLow);
        Assert.Equal(450000m, result.Value.SuggestedPriceRangeHigh);
    }
}
