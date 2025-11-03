namespace ExamSystem.Features.Question.Dtos
{
    public class AnswerOptionDto
    {
        public Guid Id { get; set; }         // Id للخيار
        public string Text { get; set; } = string.Empty;
        public int Order { get; set; }
        public bool IsCorrect { get; set; }  // ممكن تخفيه لو مش عايز يبان للـ client
        public string? ImageUrl { get; set; }
    }
}
