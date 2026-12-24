using System.Text.Json;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using NUnit.Framework;
using TravelingApp.Api.Middleware;

namespace TravelingApp.UnitTest.Presentation.Middleware
{
    [TestFixture]
    public class ValidationExceptionMiddlewareTests
    {
        [Test]
        public async Task Invoke_Should_Answer_Bad_Request_With_The_Validation_Errors()
        {
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();
            var middleware = new ValidationExceptionMiddleware(
                _ => throw new ValidationException([new ValidationFailure("Name", "El nombre es obligatorio")]));

            await middleware.Invoke(context);

            context.Response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            context.Response.Body.Position = 0;
            using var body = await JsonDocument.ParseAsync(context.Response.Body);
            body.RootElement.GetProperty("success").GetBoolean().Should().BeFalse();
            var error = body.RootElement.GetProperty("errors").EnumerateArray().Should().ContainSingle().Subject;
            error.GetProperty("errorMessage").GetString().Should().Be("El nombre es obligatorio");
            error.GetProperty("memberNames")[0].GetString().Should().Be("Name");
        }

        [Test]
        public async Task Invoke_Should_Not_Hide_Other_Exceptions()
        {
            var middleware = new ValidationExceptionMiddleware(_ => throw new InvalidOperationException());

            var act = () => middleware.Invoke(new DefaultHttpContext());

            await act.Should().ThrowAsync<InvalidOperationException>();
        }
    }
}
