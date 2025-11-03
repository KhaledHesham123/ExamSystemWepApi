using FluentValidation;
using ExamSystem.Features.Diploma.CQRS;
using System.IO;
using System.Linq;


namespace ExamSystem.Features.Diploma.CQRS.Commend
{
    public class UpdateDiplomaCommandValidator : AbstractValidator<UpdateDiplomaCommand>
    {
        private readonly string[] _allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxFileBytes = 2 * 1024 * 1024;

        public UpdateDiplomaCommandValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MinimumLength(3).WithMessage("Title must be at least 3 characters.")
                .MaximumLength(20).WithMessage("Title must be at most 20 characters.")
                .Matches(@"^[A-Za-z\s]+$").WithMessage("Title may contain alphabetic characters and spaces only.");

            When(x => x.Icon != null, () =>
            {
                RuleFor(x => x.Icon!.Length)
                    .LessThanOrEqualTo(MaxFileBytes)
                    .WithMessage("Icon file size must be 2 MB or less.");

                RuleFor(x => x.Icon!.FileName)
                    .Must(fn => _allowedExtensions.Contains(Path.GetExtension(fn).ToLowerInvariant()))
                    .WithMessage($"Icon must be one of: {string.Join(", ", _allowedExtensions)}");
            });

        }


    }
}
