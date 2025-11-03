using FluentValidation;

namespace ExamSystem.Features.Diploma.CQRS.Commend
{
    public class CreateDiplomaCommandValidator :AbstractValidator<CreateDiplomaCommand>
    {
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxFileSize = 2 * 1024 * 1024;

        public CreateDiplomaCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Title is required.")
                .Length(3, 20).WithMessage("Title must be between 3 and 20 characters.")
                .Matches(@"^[a-zA-Z\s]+$").WithMessage("Title must contain only letters and spaces.");

            RuleFor(x => x.IconFile)
                .NotNull().WithMessage("Icon file is required.")
                .Must(f => f.Length <= MaxFileSize).WithMessage("Icon file size must be 2 MB or less.")
                .Must(f => _allowedExtensions.Contains(Path.GetExtension(f.FileName).ToLowerInvariant()))
                .WithMessage($"Icon must be one of: {string.Join(", ", _allowedExtensions)}");
        }

    }
}
