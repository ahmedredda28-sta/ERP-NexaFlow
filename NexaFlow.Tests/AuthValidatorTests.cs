using FluentAssertions;
using NexaFlow.Core.DTOs.Auth;
using NexaFlow.Core.Validators.Auth;
using Xunit;

namespace NexaFlow.Tests
{
    public class AuthValidatorTests
    {
        [Fact]
        public void RegisterTenantValidator_InvalidEmail_ReturnsError()
        {
            var dto = new RegisterTenantDto
            {
                CompanyName = "Test Company",
                Plan = "Starter",
                AdminEmail = "not-an-email",
                AdminPassword = "Password1",
                AdminFirstName = "Jane",
                AdminLastName = "Doe"
            };

            var validator = new RegisterTenantValidator();
            var result = validator.Validate(dto);

            result.IsValid.Should().BeFalse();
            result.Errors.Should().ContainSingle(x => x.PropertyName == nameof(RegisterTenantDto.AdminEmail));
        }

        [Fact]
        public void LoginValidator_EmptyEmail_ReturnsError()
        {
            var dto = new LoginDto { Email = string.Empty, Password = "Password1" };
            var validator = new LoginValidator();
            var result = validator.Validate(dto);

            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(x => x.PropertyName == nameof(LoginDto.Email));
        }
    }
}
