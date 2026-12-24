namespace TravelingApp.Domain.Constants
{
    public static class DestinationCategories
    {
        public const string Beach = "beach";
        public const string Mountain = "mountain";
        public const string City = "city";
        public const string Nature = "nature";

        public static readonly IReadOnlyList<string> All = [Beach, Mountain, City, Nature];
    }
}
