using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using NUnit.Framework;
using TravelingApp.Api.Services;

namespace TravelingApp.UnitTest.Presentation.Services
{
    [TestFixture]
    public class CurrentUserTests
    {
        [Test]
        public void Id_Should_Be_The_Identifier_Of_The_Session()
        {
            var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "123")]));
            var accessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext { User = user } };

            new CurrentUser(accessor).Id.Should().Be("123");
        }

        [Test]
        public void Id_Should_Be_Null_Without_A_Request()
        {
            new CurrentUser(new HttpContextAccessor { HttpContext = null }).Id.Should().BeNull();
        }
    }
}
