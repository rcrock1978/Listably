using Listably.Domain.Common;
using MediatR;

namespace Listably.Application.Features.Listings.ListByAgent;

public record ListListingsByAgentQuery(Guid AgentId, int Page = 1, int Limit = 20)
    : IRequest<Result<List<ListingSummary>>>;

public record ListingSummary(Guid Id, string ExternalMlsId, string State, DateTime CreatedAt);
