using FluentAssertions;
using FluentValidation;
using NUnit.Framework;
using TravelingApp.Application.Features.Destinations.Queries.List;
using TravelingApp.Application.Features.Users.Queries.ListUsers;
using TravelingApp.Application._Shared.Models;

namespace TravelingApp.UnitTest.Application._Shared.Validators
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

        [TestCase("Id")]
        [TestCase("UpdatedAt, Id")]
        [TestCase(" ; ")]
        [TestCase(null)]
        public async Task Should_Pass_With_Sortable_Fields(string? orderBy)
        {
            var result = await _validator.ValidateAsync(new TQuery { OrderBy = orderBy });

            result.IsValid.Should().BeTrue();
        }

        [TestCase("Missing")]
        [TestCase("Id, Missing")]
        [TestCase("PasswordHash")]
        [TestCase("Id.Length")]
        public async Task Should_Fail_With_Other_Fields(string orderBy)
        {
            var result = await _validator.ValidateAsync(new TQuery { OrderBy = orderBy });

            result.Errors.Should().ContainSingle(e => e.PropertyName == "OrderBy")
                .Which.ErrorMessage.Should().Contain("Id").And.Contain("UpdatedAt");
        }

        [Test]
        public async Task Should_Fail_When_The_Page_Offset_Overflows()
        {
            var result = await _validator.ValidateAsync(new TQuery { PageIndex = int.MaxValue, PageSize = 100 });

            result.Errors.Should().ContainSingle(e => e.PropertyName == "PageIndex");
        }

        [TestCase(1)]
        [TestCase(100)]
        public async Task Should_Pass_With_PageSize_Limits(int pageSize)
        {
            var result = await _validator.ValidateAsync(new TQuery { PageSize = pageSize });

            result.IsValid.Should().BeTrue();
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(101)]
        public async Task Should_Fail_When_PageSize_Is_Out_Of_Range(int pageSize)
        {
            var result = await _validator.ValidateAsync(new TQuery { PageSize = pageSize });

            result.Errors.Should().ContainSingle(e => e.PropertyName == "PageSize");
        }
    }
}
