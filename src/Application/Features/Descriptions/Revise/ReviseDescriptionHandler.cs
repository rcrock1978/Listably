using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;
using Listably.Domain.Entities;
using Listably.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Listably.Application.Features.Descriptions.Revise;

public class ReviseDescriptionHandler : IRequestHandler<ReviseDescriptionCommand, Result<ReviseDescriptionResult>>
{
    private readonly IContentGenerationService _aiService;
    private readonly IFairHousingService _complianceService;
    private readonly ILogger<ReviseDescriptionHandler> _logger;

    public ReviseDescriptionHandler(
        IContentGenerationService aiService,
        IFairHousingService complianceService,
        ILogger<ReviseDescriptionHandler> logger)
    {
        _aiService = aiService;
        _complianceService = complianceService;
        _logger = logger;
    }

    public async Task<Result<ReviseDescriptionResult>> Handle(
        ReviseDescriptionCommand request, CancellationToken cancellationToken)
    {
        _logger.LogDebug("Starting description revision for listing {ListingId}, mode={Mode}", request.ListingId, request.Mode);

        if (request.Mode == "auto")
        {
            _logger.LogTrace("Auto-revision requested for listing {ListingId}", request.ListingId);
            var aiResult = await _aiService.GenerateAsync(
                new GenerateContentRequest { ListingId = request.ListingId },
                cancellationToken);

            if (aiResult.IsFailure)
            {
                _logger.LogWarning("Auto-revision failed for listing {ListingId}: {Error}", request.ListingId, aiResult.Error);
                return Result.Failure<ReviseDescriptionResult>(aiResult.Error!);
            }

            var desc = new Description
            {
                ListingId = request.ListingId,
                Body = aiResult.Value!.Body,
                Highlights = System.Text.Json.JsonSerializer.Serialize(aiResult.Value.Highlights),
                Source = DescriptionSource.AutoRevised,
                VersionNumber = 2
            };

            _logger.LogInformation("[CRUD] [CREATE] Auto-revision description {DescriptionId} created for listing {ListingId}",
                desc.Id, request.ListingId);

            return Result.Success(new ReviseDescriptionResult(
                desc.Id, desc.VersionNumber, desc.Source.ToString(),
                desc.Body, aiResult.Value.Highlights, desc.IsCompliant));
        }

        if (request.Body is null)
        {
            _logger.LogWarning("Manual revision failed for listing {ListingId}: body is required", request.ListingId);
            return Result.Failure<ReviseDescriptionResult>("Body is required for manual edit mode");
        }

        _logger.LogTrace("Running compliance check on manual revision for listing {ListingId}", request.ListingId);
        var complianceResult = await _complianceService.CheckAsync(
            new ComplianceRequest { Body = request.Body },
            cancellationToken);

        var revised = new Description
        {
            ListingId = request.ListingId,
            Body = request.Body,
            Highlights = System.Text.Json.JsonSerializer.Serialize(request.Highlights ?? []),
            Source = DescriptionSource.ManualEdit,
            VersionNumber = 3,
            IsCompliant = complianceResult.IsSuccess
        };

        _logger.LogInformation("[CRUD] [CREATE] Manual revision description {DescriptionId} created for listing {ListingId}, compliant={IsCompliant}",
            revised.Id, request.ListingId, revised.IsCompliant);

        return Result.Success(new ReviseDescriptionResult(
            revised.Id, revised.VersionNumber, revised.Source.ToString(),
            revised.Body, request.Highlights ?? [], revised.IsCompliant));
    }
}
