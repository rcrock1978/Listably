using Listably.Application.Common.Interfaces;
using Listably.Application.Features.Descriptions.Revise;
using Listably.Domain.Common;
using Listably.Domain.Enums;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Listably.Application.Tests;

public class ReviseDescriptionHandlerTests
{
    private readonly IContentGenerationService _aiService;
    private readonly IFairHousingService _complianceService;
    private readonly ReviseDescriptionHandler _handler;

    public ReviseDescriptionHandlerTests()
    {
        _aiService = Substitute.For<IContentGenerationService>();
        _complianceService = Substitute.For<IFairHousingService>();
        _handler = new ReviseDescriptionHandler(_aiService, _complianceService, NullLogger<ReviseDescriptionHandler>.Instance);
    }

    [Fact]
    public async Task Handle_AutoMode_ReturnsRevisedDescription()
    {
        _aiService.GenerateAsync(Arg.Any<GenerateContentRequest>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(new GenerateContentResponse
            {
                Body = "Revised description",
                Highlights = ["New highlight"]
            }));

        var command = new ReviseDescriptionCommand(
            Guid.NewGuid(), Guid.NewGuid(), "auto", null, null, null);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Revised description", result.Value!.Body);
        Assert.Equal(DescriptionSource.AutoRevised.ToString(), result.Value.Source);
    }

    [Fact]
    public async Task Handle_ManualMode_WithoutBody_ReturnsFailure()
    {
        var command = new ReviseDescriptionCommand(
            Guid.NewGuid(), Guid.NewGuid(), "manual", null, null, null);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
    }

    [Fact]
    public async Task Handle_ManualMode_WithBody_ReturnsRevisedDescription()
    {
        _complianceService.CheckAsync(Arg.Any<ComplianceRequest>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(new ComplianceResponse { Status = "Passed", FlaggedTerms = [] }));

        var command = new ReviseDescriptionCommand(
            Guid.NewGuid(), Guid.NewGuid(), "manual",
            "Manually edited description", ["Edited highlight"], null);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Manually edited description", result.Value!.Body);
        Assert.Equal(DescriptionSource.ManualEdit.ToString(), result.Value.Source);
    }
}
