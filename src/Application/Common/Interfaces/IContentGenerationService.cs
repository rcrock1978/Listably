using Listably.Domain.Common;

namespace Listably.Application.Common.Interfaces;

public sealed record GenerateContentRequest
{
    public Guid ListingId { get; set; }
    public string PropertyData { get; set; } = "{}";
    public bool IncludeHighlights { get; set; }
    public int HighlightCount { get; set; } = 5;
    public string Language { get; set; } = "en-US";
}

public sealed record GenerateContentResponse
{
    public string Body { get; set; } = string.Empty;
    public List<string> Highlights { get; set; } = [];
}

public interface IContentGenerationService
{
    Task<Result<GenerateContentResponse>> GenerateAsync(GenerateContentRequest request, CancellationToken ct = default);
}
