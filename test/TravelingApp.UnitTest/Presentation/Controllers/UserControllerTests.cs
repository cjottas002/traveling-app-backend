using System.Reflection;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using NUnit.Framework;
using TravelingApp.Api.Controllers;

namespace TravelingApp.UnitTest.Presentation.Controllers
{
    [TestFixture]
    public class UserControllerTests
    {
        [Test]
        public void Users_Should_Be_Restricted_To_Admin()
        {
            typeof(UserController).GetCustomAttribute<AuthorizeAttribute>()!.Roles.Should().Be("Admin");
        }
    }
}
