using ExamSystem.Features.Question.Dtos;

namespace ExamSystem.Features.Quiz.DTOS
{
    public class QuizTOreturnDto
    {
        public Guid Id { get; set; } 
        public string Title { get; set; } = string.Empty;
        public string IconUrl { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int DurationInMinutes { get; set; }
        public int TotalQuestions { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public IEnumerable<QuestionToReturnDto>? Questions { get; set; }=null;

    }
}
