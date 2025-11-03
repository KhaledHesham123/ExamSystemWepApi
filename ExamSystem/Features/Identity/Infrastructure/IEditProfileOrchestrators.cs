namespace ExamSystem.Features.Identity.Infrastructure
{
    public interface IEditProfileOrchestrators
    {
        Task<bool> EditProfileAsync(Dtos.EditProfileDto command, Guid Id);
    }
}
