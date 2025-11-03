using ExamSystem.Features.Identity.Model;
using MediatR;

namespace ExamSystem.Features.Identity.CQRS.commend.ForgotPasswordCommands
{
    public sealed record ForgotPasswordCommand : IRequest<Result>
    {
        public string Email { get; init; } = string.Empty;
    }
}
