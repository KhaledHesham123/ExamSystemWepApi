namespace ExamSystem.Features.Diploma.Dtos
{
    public class DiplomaDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;

        public string? IconUrl { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
