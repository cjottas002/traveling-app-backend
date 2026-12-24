using FluentAssertions;
using FluentValidation;
using NUnit.Framework;
using TravelingApp.Application.Features.Destinations.Queries.List;
using TravelingApp.Application.Features.Users.Queries.ListUsers;
using TravelingApp.Application.Models;

namespace TravelingApp.UnitTest.Application.Validators
{
    [TestFixture(typeof(ListUsersQuery), typeof(ListUsersQueryValidator))]
    [TestFixture(typeof(ListDestinationsQuery), typeof(ListDestinationsQueryValidator))]
    public class FrameworkRequestValidatorTests<TQuery, TValidator>
        where TQuery : FrameworkRequest, new()
        where TValidator : IValidator<TQuery>, new()
    {
        private readonly TValidator _validator = new();

        [Test]
        public async Task Should_Pass_With_Default_Values()
        {
            var result = await _validator.ValidateAsync(new TQuery());

            result.IsValid.Should().BeTrue();
        }

        [TestCase(0)]
        [TestCase(-1)]
        public async Task Should_Fail_When_PageIndex_Is_Lower_Than_One(int pageIndex)
        {
            var result = await _validator.ValidateAsync(new TQuery { PageIndex = pageIndex });

            result.Errors.Should().ContainSingle(e => e.PropertyName == "PageIndex");
        }

        [TestCase(0)]
        [TestCase(-1)]
        public async Task Should_Fail_When_PageSize_Is_Lower_Than_One(int pageSize)
        {
            var result = await _validator.ValidateAsync(new TQuery { PageSize = pageSize });

            result.Errors.Should().ContainSingle(e => e.PropertyName == "PageSize");
        }
    }
}
