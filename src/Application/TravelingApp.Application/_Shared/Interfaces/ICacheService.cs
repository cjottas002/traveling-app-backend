namespace TravelingApp.Application._Shared.Interfaces
{
    public interface ICacheService
    {
        Task<T?> GetAsync<T>(string key);
        Task SetAsync<T>(string key, T value, double? slidingExpirationMinutes = null, double? absoluteExpirationRelativeToNowMinutes = null);
        Task RemoveByPrefixAsync(string prefix);
    }
}
