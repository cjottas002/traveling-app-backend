namespace TravelingApp.Application._Shared.Interfaces
{
    public interface ICacheableQuery
    {
        string CacheKey { get; }
        double? SlidingExpirationMinutes { get; }
        double? AbsoluteExpirationMinutes { get; }
    }
}
