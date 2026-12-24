using TravelingApp.Domain.Entities;

namespace TravelingApp.UnitTest.Support
{
    internal static class DestinationMother
    {
        public static Destination Create(string name = "Bergen", string category = "city") => new()
        {
            Name = name,
            Description = "Fiordos",
            Country = "Noruega",
            ImageUrl = "https://img",
            Category = category,
            CreatedBy = "1234567A"
        };
    }
}
