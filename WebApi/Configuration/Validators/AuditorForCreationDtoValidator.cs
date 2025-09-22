using Common.Models.Dtos.Pharma_RM;
using FluentValidation;

namespace WebApi.Configuration.Validators
{
    public class AuditorForCreationDtoValidator : AbstractValidator<AuditorForCreationDto>
    {
        public AuditorForCreationDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required")
                .MaximumLength(200).WithMessage("Name cannot exceed 200 characters");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Email must be a valid email address")
                .MaximumLength(200).WithMessage("Email cannot exceed 200 characters");

            RuleFor(x => x.Phone)
                .MaximumLength(15).WithMessage("Phone cannot exceed 15 characters")
                .Matches(@"^[\d\-\+\(\)\s]+$").WithMessage("Phone must contain only digits, spaces, hyphens, plus signs, and parentheses")
                .When(x => !string.IsNullOrEmpty(x.Phone));
        }
    }
}
