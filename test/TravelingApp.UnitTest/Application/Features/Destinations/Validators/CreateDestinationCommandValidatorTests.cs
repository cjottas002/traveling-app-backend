using FluentAssertions;
using NUnit.Framework;
using TravelingApp.Application.Features.Destinations.Commands.Create;

namespace TravelingApp.UnitTest.Application.Features.Destinations.Validators
{
    [TestFixture]
    public class CreateDestinationCommandValidatorTests
    {
        private readonly CreateDestinationCommandValidator _validator = new();

        [TestCase("beach")]
        [TestCase("mountain")]
        [TestCase("city")]
        [TestCase("NATURE")]
        public async Task Should_Pass_With_A_Known_Category(string category)
        {
            var result = await _validator.ValidateAsync(CreateCommand(category: category));

            result.IsValid.Should().BeTrue();
        }

        [Test]
        public async Task Should_Fail_When_Required_Fields_Are_Empty()
        {
            var result = await _validator.ValidateAsync(new CreateDestinationCommand());

            result.Errors.Select(e => e.PropertyName).Distinct().Should().BeEquivalentTo("Name", "Country", "Category");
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

        private static CreateDestinationCommand CreateCommand(string name = "Bergen", string category = "city") =>
            new() { Name = name, Country = "Noruega", Category = category };
    }
}
