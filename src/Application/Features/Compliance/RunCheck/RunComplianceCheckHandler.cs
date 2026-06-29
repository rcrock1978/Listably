using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;
using Listably.Domain.Entities;
using Listably.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Listably.Application.Features.Compliance.RunCheck;

public class RunComplianceCheckHandler : IRequestHandler<RunComplianceCheckCommand, Result<ComplianceCheckResult>>
{
    private readonly IFairHousingService _complianceService;
    private readonly IListingRepository _listingRepository;
    private readonly ILogger<RunComplianceCheckHandler> _logger;

    public RunComplianceCheckHandler(IFairHousingService complianceService, IListingRepository listingRepository,
        ILogger<RunComplianceCheckHandler> logger)
    {
        _complianceService = complianceService;
        _listingRepository = listingRepository;
        _logger = logger;
    }

    public async Task<Result<ComplianceCheckResult>> Handle(
        RunComplianceCheckCommand request, CancellationToken cancellationToken)
    {
        _logger.LogDebug("[CRUD] [CREATE] Starting compliance check for listing {ListingId}, description {DescriptionId}",
            request.ListingId, request.DescriptionId);

        var listing = await _listingRepository.GetByIdAsync(request.ListingId, cancellationToken);
        if (listing is null)
        {
            _logger.LogWarning("Compliance check failed: listing {ListingId} not found", request.ListingId);
            return Result.Failure<ComplianceCheckResult>("Listing not found");
        }

        var complianceRequest = new ComplianceRequest
        {
            DescriptionId = request.DescriptionId
        };

        _logger.LogTrace("Calling AI compliance service for listing {ListingId}", request.ListingId);
        var aiResult = await _complianceService.CheckAsync(complianceRequest, cancellationToken);
        if (aiResult.IsFailure)
        {
            _logger.LogWarning("AI compliance check failed for listing {ListingId}: {Error}", request.ListingId, aiResult.Error);
            return Result.Failure<ComplianceCheckResult>(aiResult.Error!);
        }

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
        {
            _logger.LogInformation("Compliance PASSED for listing {ListingId}, description {DescriptionId}",
                request.ListingId, request.DescriptionId);
            listing.State = ListingState.ComplianceChecked;
        }
        else
        {
            _logger.LogWarning("Compliance {Status} for listing {ListingId}, description {DescriptionId}: {TermCount} terms flagged",
                check.Status, request.ListingId, request.DescriptionId, aiResult.Value.FlaggedTerms.Count);
        }

        var terms = aiResult.Value.FlaggedTerms
            .Select(f => new FlaggedTermResult(f.Term, f.Reason)).ToList();

        return Result.Success(new ComplianceCheckResult(
            check.Id, check.Status.ToString(), terms, check.CheckedAt));
    }
}
