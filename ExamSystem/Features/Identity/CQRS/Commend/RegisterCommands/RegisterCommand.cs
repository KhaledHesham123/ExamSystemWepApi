using ExamSystem.Features.Identity.Model;
using MediatR;

namespace ExamSystem.Features.Identity.CQRS.commend.RegisterCommands
{
    public sealed class RegisterCommand : IRequest<Result<Guid>>
    {
        public string UserName { get; init; } = string.Empty;
        public string FirstName { get; init; } = string.Empty; 
        public string LastName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string PhoneNumber { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
        public string ConfirmPassword {  get; init; } = string.Empty;
    }
}
