using ExamSystem.Features.Identity.Model;
using MediatR;

namespace ExamSystem.Features.Identity.CQRS.commend.ForgotPasswordCommands
{
    public sealed record ResetPasswordCommand : IRequest<Result>
    {
        public string Email { get; init; } = string.Empty;
        public string Token { get; init; } = string.Empty;
        public string NewPassword { get; init; } = string.Empty;
        public string ConfirmPassword { get; init; } = string.Empty;
    }
}
