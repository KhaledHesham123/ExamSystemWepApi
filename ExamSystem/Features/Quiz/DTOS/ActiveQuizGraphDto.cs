namespace ExamSystem.Features.Quiz.DTOS
{
    public class ActiveQuizGraphDto
    {
        public Guid QuizId { get; set; }
        public string QuizIdTitle { get; set; } = string.Empty;
        public int AttemptsCount { get; set; }
    }
}
