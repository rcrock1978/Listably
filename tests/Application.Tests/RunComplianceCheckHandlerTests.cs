using Listably.Application.Common.Interfaces;
using Listably.Application.Features.Compliance.RunCheck;
using Listably.Domain.Common;
using Listably.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Listably.Application.Tests;

public class RunComplianceCheckHandlerTests
{
    private readonly IFairHousingService _complianceService;
    private readonly IListingRepository _repository;
    private readonly RunComplianceCheckHandler _handler;

    public RunComplianceCheckHandlerTests()
    {
        _complianceService = Substitute.For<IFairHousingService>();
        _repository = Substitute.For<IListingRepository>();
        _handler = new RunComplianceCheckHandler(_complianceService, _repository, NullLogger<RunComplianceCheckHandler>.Instance);
    }

    [Fact]
    public async Task Handle_ListingNotFound_ReturnsFailure()
    {
        _repository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((Listing?)null);

        var command = new RunComplianceCheckCommand(Guid.NewGuid(), Guid.NewGuid());
        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
    }

    [Fact]
    public async Task Handle_CleanDescription_ReturnsPassed()
    {
        var listingId = Guid.NewGuid();
        _repository.GetByIdAsync(listingId, Arg.Any<CancellationToken>())
            .Returns(new Listing { Id = listingId });

        _complianceService.CheckAsync(Arg.Any<ComplianceRequest>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(new ComplianceResponse
            {
                Status = "Passed",
                FlaggedTerms = []
            }));

        var command = new RunComplianceCheckCommand(listingId, Guid.NewGuid());
        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Passed", result.Value!.Status);
        Assert.Empty(result.Value.FlaggedTerms);
    }

    [Fact]
    public async Task Handle_FlaggedContent_ReturnsFlaggedWithTerms()
    {
        var listingId = Guid.NewGuid();
        _repository.GetByIdAsync(listingId, Arg.Any<CancellationToken>())
            .Returns(new Listing { Id = listingId });

        _complianceService.CheckAsync(Arg.Any<ComplianceRequest>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(new ComplianceResponse
            {
                Status = "Flagged",
                FlaggedTerms = [new FlaggedTerm { Term = "perfect for families", Reason = "familial status" }]
            }));

        var command = new RunComplianceCheckCommand(listingId, Guid.NewGuid());
        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Flagged", result.Value!.Status);
        Assert.Single(result.Value.FlaggedTerms);
        Assert.Equal("perfect for families", result.Value.FlaggedTerms[0].Term);
    }
}
