namespace Application.Common.Events
{
    public interface IEventPublisher
    {
        Task PublishAsync<T>(T domainEvent, CancellationToken ct = default);
    }
}
