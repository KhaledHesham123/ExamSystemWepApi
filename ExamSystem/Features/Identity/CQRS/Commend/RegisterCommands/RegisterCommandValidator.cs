using FluentValidation;

namespace ExamSystem.Features.Identity.CQRS.commend.RegisterCommands
{
    public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterCommandValidator()
        {
            RuleFor(x => x.FirstName).Matches("^[a-zA-Z]+$").WithMessage("First name must contain only letters");
            RuleFor(x => x.LastName).Matches("^[a-zA-Z]+$").WithMessage("Last name must contain only letters");
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password).MinimumLength(6).Matches("[A-Z]").Matches("[0-9]");
            RuleFor(x => x.ConfirmPassword)
                                          .Equal(x => x.Password)
                                          .WithMessage("Confirm password must match password");

        }
    }
}
