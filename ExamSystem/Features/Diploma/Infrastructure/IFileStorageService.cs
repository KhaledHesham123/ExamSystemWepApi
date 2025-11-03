namespace ExamSystem.Features.Diploma.Infrastructure
{
    public interface IFileStorageService
    {
        Task<string> SaveFileAsync(IFormFile file, string folder, CancellationToken cancellationToken);
        Task DeleteFileAsync(string filePath, CancellationToken cancellationToken);
    }
}
