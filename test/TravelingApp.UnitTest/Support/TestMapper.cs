using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using TravelingApp.Application.Features.Destinations.Mappings;

namespace TravelingApp.UnitTest.Support
{
    internal static class TestMapper
    {
        public static IMapper Create()
        {
            return new MapperConfiguration(cfg => cfg.AddMaps(typeof(DestinationProfile).Assembly), new NullLoggerFactory()).CreateMapper();
        }
    }
}
