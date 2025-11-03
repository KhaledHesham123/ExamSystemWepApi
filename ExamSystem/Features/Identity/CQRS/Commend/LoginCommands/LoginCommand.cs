using ExamSystem.Features.Identity.Dtos;
using ExamSystem.Features.Identity.Model;
using MediatR;

namespace ExamSystem.Features.Identity.CQRS.commend.LoginCommands
{
    public sealed record LoginCommand : IRequest<Result<LoginResponse>>
    {
        public string Email { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
        public bool RememberMe { get; init; }
    }



}
