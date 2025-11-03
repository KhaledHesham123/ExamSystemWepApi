namespace ExamSystem.Shared.SharedInterfaces
{
    public interface IEmailService
    {
        Task SendPasswordResetEmailAsync(string email, string token);
    }
}
