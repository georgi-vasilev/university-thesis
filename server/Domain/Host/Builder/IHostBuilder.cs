namespace Domain.Host.Builder
{
    using Common;
    using ErrorOr;

    public interface IHostBuilder : IBuilder<Host>
    {
        IHostBuilder WithContactInfo(ContactInfo contactInfo);
        IHostBuilder WithVenueId(Guid venueId);
        IHostBuilder WithId(Guid id);
        ErrorOr<Host> Build();
    }
}
