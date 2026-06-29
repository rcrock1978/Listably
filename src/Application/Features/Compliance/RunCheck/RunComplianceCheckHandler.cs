using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;
using Listably.Domain.Entities;
using Listably.Domain.Enums;
using MediatR;

namespace Listably.Application.Features.Compliance.RunCheck;

public class RunComplianceCheckHandler : IRequestHandler<RunComplianceCheckCommand, Result<ComplianceCheckResult>>
{
    private readonly IFairHousingService _complianceService;
    private readonly IListingRepository _listingRepository;

    public RunComplianceCheckHandler(IFairHousingService complianceService, IListingRepository listingRepository)
    {
        _complianceService = complianceService;
        _listingRepository = listingRepository;
    }

    public async Task<Result<ComplianceCheckResult>> Handle(
        RunComplianceCheckCommand request, CancellationToken cancellationToken)
    {
        var listing = await _listingRepository.GetByIdAsync(request.ListingId, cancellationToken);
        if (listing is null)
            return Result.Failure<ComplianceCheckResult>("Listing not found");

        var complianceRequest = new ComplianceRequest
        {
            DescriptionId = request.DescriptionId
        };

        var aiResult = await _complianceService.CheckAsync(complianceRequest, cancellationToken);
        if (aiResult.IsFailure)
            return Result.Failure<ComplianceCheckResult>(aiResult.Error!);

        var check = new ComplianceCheck
        {
            ListingId = request.ListingId,
            DescriptionId = request.DescriptionId,
            Status = aiResult.Value!.Status switch
            {
                "Flagged" => ComplianceStatus.Flagged,
                "NeedsReview" => ComplianceStatus.NeedsReview,
                _ => ComplianceStatus.Passed
            },
            FlaggedTerms = System.Text.Json.JsonSerializer.Serialize(aiResult.Value.FlaggedTerms),
            CheckedAt = DateTime.UtcNow,
            CheckedBy = "system"
        };

        if (check.Status == ComplianceStatus.Passed)
            listing.State = ListingState.ComplianceChecked;

        var terms = aiResult.Value.FlaggedTerms
            .Select(f => new FlaggedTermResult(f.Term, f.Reason)).ToList();

        return Result.Success(new ComplianceCheckResult(
            check.Id, check.Status.ToString(), terms, check.CheckedAt));
    }
}
