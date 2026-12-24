using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using NUnit.Framework;
using TravelingApp.Application.Features.Account.Commands.Login;
using TravelingApp.Application.Features.Account.Interfaces;
using TravelingApp.Domain.Entities;

namespace TravelingApp.UnitTest.Application.Features.Account.Commands
{
    [TestFixture]
    public class LoginCommandHandlerTests
    {
        private Mock<UserManager<User>> _userManagerMock = null!;
        private Mock<ITokenService> _tokenServiceMock = null!;
        private LoginCommandHandler _handler = null!;

        [SetUp]
        public void Setup()
        {
            var userStore = new Mock<IUserStore<User>>();
            _userManagerMock = new Mock<UserManager<User>>(
                userStore.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            _tokenServiceMock = new Mock<ITokenService>();
            _handler = new LoginCommandHandler(_userManagerMock.Object, _tokenServiceMock.Object);
        }

        [Test]
        public async Task Handle_Should_Return_UserId_Token_And_Role_When_Login_Succeeds()
        {
            var command = new LoginCommand { Username = "admin", Password = "Admin123!" };
            var user = new User { Id = "123", UserName = "admin", Email = "admin@test.com" };

            _userManagerMock.Setup(m => m.FindByNameAsync(command.Username!)).ReturnsAsync(user);
            _userManagerMock.Setup(m => m.CheckPasswordAsync(user, command.Password!))
                .ReturnsAsync(true);
            _userManagerMock.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(["Admin"]);
            _tokenServiceMock.Setup(t => t.CreateToken(user, new[] { "Admin" })).Returns("jwt");

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Data!.UserId.Should().Be("123");
            result.Data.Token.Should().Be("jwt");
            result.Data.Role.Should().Be("Admin");
        }

        [Test]
        public async Task Handle_Should_Return_Error_When_User_Not_Found()
        {
            var command = new LoginCommand { Username = "notfound@test.com", Password = "Admin123!" };

            _userManagerMock.Setup(m => m.FindByNameAsync(command.Username!)).ReturnsAsync((User?)null);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Errors.Should().ContainSingle();
        }

        [Test]
        public async Task Handle_Should_Return_Error_When_Invalid_Password()
        {
            var command = new LoginCommand { Username = "admin@test.com", Password = "wrongpass" };
            var user = new User { Id = "123", UserName = "admin@test.com", Email = "admin@test.com" };

            _userManagerMock.Setup(m => m.FindByNameAsync(command.Username!)).ReturnsAsync(user);
            _userManagerMock.Setup(m => m.CheckPasswordAsync(user, command.Password!))
                .ReturnsAsync(false);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Errors.Should().ContainSingle();
            result.Errors!.First().MemberNames.Should().Contain("Password");
        }

        [Test]
        public async Task Handle_Should_Not_Reveal_Whether_The_User_Exists()
        {
            var user = new User { Id = "123", UserName = "admin" };
            _userManagerMock.Setup(m => m.FindByNameAsync("admin")).ReturnsAsync(user);
            _userManagerMock.Setup(m => m.FindByNameAsync("unknown")).ReturnsAsync((User?)null);
            _userManagerMock.Setup(m => m.CheckPasswordAsync(user, "wrongpass")).ReturnsAsync(false);

            var wrongPassword = await _handler.Handle(new LoginCommand { Username = "admin", Password = "wrongpass" }, CancellationToken.None);
            var unknownUser = await _handler.Handle(new LoginCommand { Username = "unknown", Password = "wrongpass" }, CancellationToken.None);

            unknownUser.Should().BeEquivalentTo(wrongPassword);
        }

        [Test]
        public async Task Handle_Should_Throw_When_UserManager_Fails()
        {
            var command = new LoginCommand { Username = "admin@test.com", Password = "Admin123!" };

            _userManagerMock.Setup(m => m.FindByNameAsync(command.Username!))
                .ThrowsAsync(new Exception("Unexpected error"));

            var act = async () => await _handler.Handle(command, CancellationToken.None);
            await act.Should().ThrowExactlyAsync<Exception>();
        }
    }
}
