using FluentValidation;
using NexaFlow.Core.DTOs.Auth;

namespace NexaFlow.Core.Validators.Auth
{
    public class RegisterTenantValidator : AbstractValidator<RegisterTenantDto>
    {
        private static readonly string[] AllowedPlans = { "Starter", "Growth", "Enterprise" };

        public RegisterTenantValidator()
        {
            RuleFor(x => x.CompanyName)
                .NotEmpty().WithMessage("Company name is required")
                .MaximumLength(100).WithMessage("Company name must be 100 characters or fewer");

            RuleFor(x => x.Plan)
                .NotEmpty().WithMessage("Plan is required")
                .Must(plan => AllowedPlans.Contains(plan))
                .WithMessage("Plan must be Starter, Growth, or Enterprise");

            RuleFor(x => x.AdminEmail)
                .NotEmpty().WithMessage("Admin email is required")
                .EmailAddress().WithMessage("Admin email must be a valid email address");

            RuleFor(x => x.AdminPassword)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(8).WithMessage("Password must be at least 8 characters")
                .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter")
                .Matches("[0-9]").WithMessage("Password must contain at least one number");

            RuleFor(x => x.AdminFirstName)
                .NotEmpty().WithMessage("Admin first name is required");

            RuleFor(x => x.AdminLastName)
                .NotEmpty().WithMessage("Admin last name is required");
        }
    }
}
