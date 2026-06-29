using Listably.Application.Common.Interfaces;
using Listably.Application.Features.Descriptions.Generate;
using Listably.Domain.Common;
using Listably.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Listably.Application.Tests;

public class GenerateDescriptionHandlerTests
{
    private readonly IListingRepository _repository;
    private readonly IContentGenerationService _aiService;
    private readonly GenerateDescriptionHandler _handler;

    public GenerateDescriptionHandlerTests()
    {
        _repository = Substitute.For<IListingRepository>();
        _aiService = Substitute.For<IContentGenerationService>();
        _handler = new GenerateDescriptionHandler(_repository, _aiService, NullLogger<GenerateDescriptionHandler>.Instance);
    }

    [Fact]
    public async Task Handle_ListingNotFound_ReturnsFailure()
    {
        _repository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((Listing?)null);

        var command = new GenerateDescriptionCommand(Guid.NewGuid());
        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("Listing not found", result.Error);
    }

    [Fact]
    public async Task Handle_ValidListing_ReturnsDescription()
    {
        var listingId = Guid.NewGuid();
        _repository.GetByIdAsync(listingId, Arg.Any<CancellationToken>())
            .Returns(new Listing { Id = listingId, PropertyData = "{}" });

        _aiService.GenerateAsync(Arg.Any<GenerateContentRequest>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(new GenerateContentResponse
            {
                Body = "Beautiful home",
                Highlights = ["Updated kitchen", "Hardwood floors"]
            }));

        var command = new GenerateDescriptionCommand(listingId, true, 5, "en-US");
        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("Beautiful home", result.Value.Body);
        Assert.Contains("Updated kitchen", result.Value.Highlights);
    }
}
