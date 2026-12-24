using System.ComponentModel.DataAnnotations;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using TravelingApp.Api.Controllers;
using TravelingApp.Application.Features.Account.Commands.Login;
using TravelingApp.Application.Features.Account.Commands.Register;
using TravelingApp.Application.Features.Account.Dtos;
using TravelingApp.Application._Shared.Models;

namespace TravelingApp.UnitTest.Presentation.Controllers
{
    [TestFixture]
    public class AccountControllerTests
    {
        private readonly Mock<IMediator> _mediator = new();

        [TestCase(true, 200)]
        [TestCase(false, 401)]
        public async Task Login_Should_Answer_Unauthorized_When_It_Is_Rejected(bool success, int status)
        {
            var command = new LoginCommand();
            var response = CreateResponse<LoginDto>(success);
            _mediator.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(response);
            using var controller = new AccountController(_mediator.Object);

            var result = await controller.Login(command);

            result.Should().BeAssignableTo<ObjectResult>().Which.StatusCode.Should().Be(status);
            ((ObjectResult)result).Value.Should().BeSameAs(response);
        }

        [TestCase(true, 200)]
        [TestCase(false, 400)]
        public async Task Register_Should_Answer_Bad_Request_When_It_Is_Rejected(bool success, int status)
        {
            var command = new RegisterCommand();
            _mediator.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(CreateResponse<RegisterDto>(success));
            using var controller = new AccountController(_mediator.Object);

            var result = await controller.Register(command);

            result.Should().BeAssignableTo<ObjectResult>().Which.StatusCode.Should().Be(status);
        }

        private static FrameworkResponse<T> CreateResponse<T>(bool success) where T : ResponseDto =>
            new() { Errors = success ? [] : [new ValidationResult("Error")] };
    }
}
