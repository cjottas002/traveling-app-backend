using FluentAssertions;
using NUnit.Framework;
using TravelingApp.Application.Features.Destinations.Commands.Update;

namespace TravelingApp.UnitTest.Application.Features.Destinations.Validators
{
    [TestFixture]
    public class UpdateDestinationCommandValidatorTests
    {
        private readonly UpdateDestinationCommandValidator _validator = new();

        [Test]
        public async Task Should_Pass_When_Valid()
        {
            var result = await _validator.ValidateAsync(CreateCommand());

            result.IsValid.Should().BeTrue();
        }

        [Test]
        public async Task Should_Fail_When_Required_Fields_Are_Empty()
        {
            var result = await _validator.ValidateAsync(new UpdateDestinationCommand());

            result.Errors.Select(e => e.PropertyName).Distinct().Should().BeEquivalentTo("Id", "Name", "Country", "Category");
        }

        [Test]
        public async Task Should_Fail_With_An_Unknown_Category()
        {
            var result = await _validator.ValidateAsync(CreateCommand(category: "desert"));

            result.Errors.Should().ContainSingle(e => e.PropertyName == "Category");
        }

        [TestCase(200, true)]
        [TestCase(201, false)]
        public async Task Should_Limit_The_Name_To_The_Size_Of_The_Column(int length, bool isValid)
        {
            var result = await _validator.ValidateAsync(CreateCommand(name: new string('x', length)));

            result.IsValid.Should().Be(isValid);
        }

        private static UpdateDestinationCommand CreateCommand(string name = "Bergen", string category = "city") =>
            new() { Id = Guid.NewGuid(), Name = name, Country = "Noruega", Category = category };
    }
}
