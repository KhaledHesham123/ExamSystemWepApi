namespace ExamSystem.Features.Quiz.DTOS
{
    public class QuizAttemptSummaryDto
    {
        public Guid Id { get; set; }
        public string ExamTitle { get; set; }
        public string Icon { get; set; }
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public DateTime?  DateOfAnswer { get; set; }
        public string Category { get; set; }
    }
}
