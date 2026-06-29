using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Listably.Application.Features.Listings.ListByAgent;

public class ListListingsByAgentHandler : IRequestHandler<ListListingsByAgentQuery, Result<List<ListingSummary>>>
{
    private readonly IListingRepository _repository;
    private readonly ILogger<ListListingsByAgentHandler> _logger;

    public ListListingsByAgentHandler(IListingRepository repository, ILogger<ListListingsByAgentHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<Result<List<ListingSummary>>> Handle(
        ListListingsByAgentQuery request, CancellationToken cancellationToken)
    {
        _logger.LogDebug("Listing listings for agent {AgentId}, page={Page}, limit={Limit}",
            request.AgentId, request.Page, request.Limit);

        var listings = await _repository.GetByAgentAsync(
            request.AgentId, request.Page, request.Limit, cancellationToken);

        var summaries = listings.Select(l => new ListingSummary(
            l.Id, l.ExternalMlsId, l.State.ToString(), l.CreatedOn)).ToList();

        _logger.LogTrace("Found {Count} listings for agent {AgentId}", summaries.Count, request.AgentId);

        return Result.Success(summaries);
    }
}
