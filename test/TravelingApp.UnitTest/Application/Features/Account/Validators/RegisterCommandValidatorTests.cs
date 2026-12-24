using FluentAssertions;
using NUnit.Framework;
using TravelingApp.Application.Features.Account.Commands.Register;

namespace TravelingApp.UnitTest.Application.Features.Account.Validators
{
    [TestFixture]
    public class RegisterCommandValidatorTests
    {
        private RegisterCommandValidator _validator = null!;

        [SetUp]
        public void Setup()
        {
            _validator = new RegisterCommandValidator();
        }

        [Test]
        public async Task Should_Pass_When_Valid()
        {
            var command = new RegisterCommand { Username = "newuser", Password = "Admin123!" };

            var result = await _validator.ValidateAsync(command);

            result.IsValid.Should().BeTrue();
        }

        [Test]
        public async Task Should_Fail_When_Username_Is_Empty()
        {
            var command = new RegisterCommand { Username = "", Password = "Admin123!" };

            var result = await _validator.ValidateAsync(command);

            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.PropertyName == "Username");
        }

        [Test]
        public async Task Should_Fail_When_Password_Is_Empty()
        {
            var command = new RegisterCommand { Username = "newuser", Password = "" };

            var result = await _validator.ValidateAsync(command);

            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.PropertyName == "Password");
        }

        [TestCase("Admin12", "al menos 8 caracteres")]
        [TestCase("admin123", "mayúscula")]
        [TestCase("ADMIN123", "minúscula")]
        [TestCase("Administrador", "número")]
        public async Task Should_Explain_What_The_Password_Lacks(string password, string expectedMessage)
        {
            var command = new RegisterCommand { Username = "newuser", Password = password };

            var result = await _validator.ValidateAsync(command);

            result.Errors.Should().ContainSingle(e => e.PropertyName == "Password")
                .Which.ErrorMessage.Should().Contain(expectedMessage);
        }

        [TestCase("josé")]
        [TestCase("new user")]
        public async Task Should_Fail_When_Username_Has_Characters_Identity_Rejects(string username)
        {
            var command = new RegisterCommand { Username = username, Password = "Admin123!" };

            var result = await _validator.ValidateAsync(command);

            result.Errors.Should().ContainSingle(e => e.PropertyName == "Username");
        }
    }
}
