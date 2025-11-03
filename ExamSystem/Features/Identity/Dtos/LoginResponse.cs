namespace ExamSystem.Features.Identity.Dtos
{
    public sealed record LoginResponse
    {
        public required string Token { get; init; }
        public required Guid UserId { get; init; }
        public required string Email { get; init; }
        public required string FirstName { get; init; }
        public required string LastName { get; init; }
        public required List<string> Roles { get; init; }
        public required string UserType { get; init; }
        public DateTime TokenExpiry { get; init; }
    }
}