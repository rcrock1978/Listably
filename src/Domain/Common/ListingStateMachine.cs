using Listably.Domain.Entities;
using Listably.Domain.Enums;

namespace Listably.Domain.Common;

public static class ListingStateMachine
{
    private static readonly Dictionary<ListingState, HashSet<ListingState>> ValidTransitions = new()
    {
        [ListingState.Draft] = [ListingState.Ingested, ListingState.Archived, ListingState.Removed],
        [ListingState.Ingested] = [ListingState.ContentPrepared, ListingState.Archived, ListingState.Removed],
        [ListingState.ContentPrepared] = [ListingState.ComplianceChecked, ListingState.Archived, ListingState.Removed],
        [ListingState.ComplianceChecked] = [ListingState.Published, ListingState.ContentPrepared, ListingState.Archived, ListingState.Removed],
        [ListingState.Published] = [ListingState.ContentPrepared, ListingState.Archived, ListingState.Removed],
        [ListingState.Archived] = [ListingState.Removed],
        [ListingState.Removed] = []
    };

    public static bool CanTransition(ListingState from, ListingState to)
        => ValidTransitions.TryGetValue(from, out var allowed) && allowed.Contains(to);

    public static Result Transition(this Listing listing, ListingState to)
    {
        if (!CanTransition(listing.State, to))
            return Result.Failure($"Cannot transition from {listing.State} to {to}");

        listing.State = to;
        listing.Version++;
        return Result.Success();
    }
}
