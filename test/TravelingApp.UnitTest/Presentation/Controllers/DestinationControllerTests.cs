using System.ComponentModel.DataAnnotations;
using System.Reflection;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using TravelingApp.Api.Controllers;
using TravelingApp.Application.Features.Destinations.Commands.Create;
using TravelingApp.Application.Features.Destinations.Commands.Delete;
using TravelingApp.Application.Features.Destinations.Commands.Update;
using TravelingApp.Application.Features.Destinations.Dtos;
using TravelingApp.Application.Features.Destinations.Queries.GetById;
using TravelingApp.Application._Shared.Models;

namespace TravelingApp.UnitTest.Presentation.Controllers
{
    [TestFixture]
    public class DestinationControllerTests
    {
        private Mock<IMediator> _mediator = null!;
        private DestinationController _controller = null!;

        [SetUp]
        public void Setup()
        {
            _mediator = new Mock<IMediator>();
            _controller = new DestinationController(_mediator.Object);
        }

        [TearDown]
        public void TearDown()
        {
            _controller.Dispose();
        }

        [TestCase(true, 200)]
        [TestCase(false, 404)]
        public async Task GetById_Should_Answer_Not_Found_When_It_Does_Not_Exist(bool success, int status)
        {
            var id = Guid.NewGuid();
            _mediator.Setup(m => m.Send(It.Is<GetDestinationByIdQuery>(q => q.Id == id), It.IsAny<CancellationToken>()))
                .ReturnsAsync(CreateResponse<DestinationDto>(success));

            StatusOf(await _controller.GetById(id)).Should().Be(status);
        }

        [TestCase(true, 201)]
        [TestCase(false, 400)]
        public async Task Create_Should_Answer_Created_Or_Bad_Request(bool success, int status)
        {
            var command = new CreateDestinationCommand();
            _mediator.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(CreateResponse<DestinationDto>(success));

            StatusOf(await _controller.Create(command)).Should().Be(status);
        }

        [TestCase(true, 200)]
        [TestCase(false, 404)]
        public async Task Update_Should_Answer_Not_Found_When_It_Does_Not_Exist(bool success, int status)
        {
            var command = new UpdateDestinationCommand();
            _mediator.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(CreateResponse<DestinationDto>(success));

            StatusOf(await _controller.Update(command)).Should().Be(status);
        }

        [TestCase(true, 200)]
        [TestCase(false, 404)]
        public async Task Delete_Should_Answer_Not_Found_When_It_Does_Not_Exist(bool success, int status)
        {
            var id = Guid.NewGuid();
            _mediator.Setup(m => m.Send(It.Is<DeleteDestinationCommand>(c => c.Id == id), It.IsAny<CancellationToken>()))
                .ReturnsAsync(CreateResponse<ResponseDto>(success));

            StatusOf(await _controller.Delete(id)).Should().Be(status);
        }

        [TestCase(nameof(DestinationController.Create))]
        [TestCase(nameof(DestinationController.Update))]
        [TestCase(nameof(DestinationController.Delete))]
        public void Changes_Should_Be_Restricted_To_Administrators(string action)
        {
            var authorize = typeof(DestinationController).GetMethod(action)!.GetCustomAttribute<AuthorizeAttribute>();

            authorize.Should().NotBeNull();
            authorize!.Roles.Should().Be("Admin");
        }

        [TestCase(typeof(DestinationController))]
        [TestCase(typeof(UserController))]
        public void Protected_Controllers_Should_Require_A_Session(Type controller)
        {
            controller.GetCustomAttribute<AuthorizeAttribute>().Should().NotBeNull();
        }

        private static int? StatusOf(IActionResult result) => ((ObjectResult)result).StatusCode;

        private static FrameworkResponse<T> CreateResponse<T>(bool success) where T : ResponseDto =>
            new() { Errors = success ? [] : [new ValidationResult("Error")] };
    }
}
