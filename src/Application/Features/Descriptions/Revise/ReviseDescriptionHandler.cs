using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;
using Listably.Domain.Entities;
using Listably.Domain.Enums;
using MediatR;

namespace Listably.Application.Features.Descriptions.Revise;

public class ReviseDescriptionHandler : IRequestHandler<ReviseDescriptionCommand, Result<ReviseDescriptionResult>>
{
    private readonly IContentGenerationService _aiService;
    private readonly IFairHousingService _complianceService;

    public ReviseDescriptionHandler(
        IContentGenerationService aiService,
        IFairHousingService complianceService)
    {
        _aiService = aiService;
        _complianceService = complianceService;
    }

    public async Task<Result<ReviseDescriptionResult>> Handle(
        ReviseDescriptionCommand request, CancellationToken cancellationToken)
    {
        if (request.Mode == "auto")
        {
            var aiResult = await _aiService.GenerateAsync(
                new GenerateContentRequest { ListingId = request.ListingId },
                cancellationToken);

            if (aiResult.IsFailure)
                return Result.Failure<ReviseDescriptionResult>(aiResult.Error!);

            var desc = new Description
            {
                ListingId = request.ListingId,
                Body = aiResult.Value!.Body,
                Highlights = System.Text.Json.JsonSerializer.Serialize(aiResult.Value.Highlights),
                Source = DescriptionSource.AutoRevised,
                VersionNumber = 2
            };

            return Result.Success(new ReviseDescriptionResult(
                desc.Id, desc.VersionNumber, desc.Source.ToString(),
                desc.Body, aiResult.Value.Highlights, desc.IsCompliant));
        }

        if (request.Body is null)
            return Result.Failure<ReviseDescriptionResult>("Body is required for manual edit mode");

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

        return Result.Success(new ReviseDescriptionResult(
            revised.Id, revised.VersionNumber, revised.Source.ToString(),
            revised.Body, request.Highlights ?? [], revised.IsCompliant));
    }
}
