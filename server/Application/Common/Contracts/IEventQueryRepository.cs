namespace Application.Common.Contracts
{
    using Application.Events.Common;
    using Application.Events.Queries.GetEventDetails;
    using Application.Events.Queries.GetEvents;
    using Domain.Event;
    using ErrorOr;
    using Models;

    public interface IEventQueryRepository
    {
        Task<ErrorOr<GetEventDetailsOutputModel>> GetDetailsAsync(Guid eventId, CancellationToken cancelletionToken);
        Task<ErrorOr<PaginatedResult<GetEventsOutputModel>>> GetEventsByHostAsync(
            Guid hostId,
            int pageIndex,
            int pageSize,
            EventOrdering ordering,
            CancellationToken cancellationToken);
        Task<ErrorOr<List<GetEventsOutputModel>>> GetEventsByVenueAsync(Guid venueId, CancellationToken cancelletionToken);
        /// <summary>
        /// Get active events
        /// </summary>
        /// <param name="pageIndex">integer</param>
        /// <param name="pageSize">integer</param>
        /// <param name="ordering">Enumeration</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<PaginatedResult<Event>> GetActiveEventsAsync(
            int pageIndex,
            int pageSize,
            EventOrdering ordering,
            CancellationToken cancellationToken);

        Task<PaginatedResult<Event>> GetEventsInDateRangeAsync(
            DateTime startDateUtc,
            DateTime endDateUtc,
            int pageIndex,
            int pageSize,
            EventOrdering ordering,
            CancellationToken cancellationToken);
    }
}
