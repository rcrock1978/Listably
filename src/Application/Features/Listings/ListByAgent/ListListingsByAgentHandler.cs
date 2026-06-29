using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;
using MediatR;

namespace Listably.Application.Features.Listings.ListByAgent;

public class ListListingsByAgentHandler : IRequestHandler<ListListingsByAgentQuery, Result<List<ListingSummary>>>
{
    private readonly IListingRepository _repository;

    public ListListingsByAgentHandler(IListingRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<ListingSummary>>> Handle(
        ListListingsByAgentQuery request, CancellationToken cancellationToken)
    {
        var listings = await _repository.GetByAgentAsync(
            request.AgentId, request.Page, request.Limit, cancellationToken);

        var summaries = listings.Select(l => new ListingSummary(
            l.Id, l.ExternalMlsId, l.State.ToString(), l.CreatedOn)).ToList();

        return Result.Success(summaries);
    }
}
