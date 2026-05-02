using Backend.Models;
using FluentValidation;

namespace Backend.Validators;

public class CreateTenantValidator : AbstractValidator<TenantRequest>
{
    public CreateTenantValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Domain)
            .NotEmpty()
            .MaximumLength(150)
            .Matches(@"^[a-zA-Z0-9.-]+$")
            .WithMessage("Domain can only contain letters, numbers, dots, and hyphens.");

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(150);

        RuleFor(x => x.Phone)
            .NotEmpty()
            .MaximumLength(30);
    }
}
