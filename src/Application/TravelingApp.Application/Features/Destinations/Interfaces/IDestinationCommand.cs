namespace TravelingApp.Application.Features.Destinations.Interfaces
{
    public interface IDestinationCommand
    {
        string Name { get; }
        string Description { get; }
        string Country { get; }
        string ImageUrl { get; }
        string Category { get; }
    }
}
