using ExamSystem.Features.Identity.Model;
using MediatR;

namespace ExamSystem.Features.Identity.CQRS.commend.LogoutCommands
{
    public sealed record LogoutCommand : IRequest<Result>
    {

        public Guid UserId { get; init; }
        public string Token { get; init; } = string.Empty;

    }
}
