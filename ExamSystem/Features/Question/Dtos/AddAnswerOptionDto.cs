namespace ExamSystem.Features.Question.Dtos
{
    public class AddAnswerOptionDto
    {
        public Guid id { get; set; } = Guid.NewGuid();

        public string Text { get; set; } = string.Empty;
        public int Order { get; set; }
        public bool IsCorrect { get; set; }
        public string? ImageUrl { get; set; }
    }
}