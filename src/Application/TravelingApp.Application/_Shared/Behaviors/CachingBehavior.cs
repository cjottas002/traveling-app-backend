using MediatR;
using TravelingApp.Application._Shared.Interfaces;

namespace TravelingApp.Application._Shared.Behaviors
{
    public class CachingBehavior<TRequest, TResponse>(ICacheService cacheService) : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (request is not ICacheableQuery cacheableQuery)
                return await next(cancellationToken);

            var cached = await cacheService.GetAsync<TResponse>(cacheableQuery.CacheKey);
            if (cached is not null)
                return cached;

            var response = await next(cancellationToken);

            await cacheService.SetAsync(
                cacheableQuery.CacheKey,
                response,
                cacheableQuery.SlidingExpirationMinutes,
                cacheableQuery.AbsoluteExpirationMinutes);

            return response;
        }
    }
}
