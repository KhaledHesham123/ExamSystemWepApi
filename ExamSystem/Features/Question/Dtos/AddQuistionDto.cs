using ExamSystem.Features.Question.Model;

namespace ExamSystem.Features.Question.Dtos
{
    public class AddQuistionDto
    {
        public Guid id { get; set; } = Guid.NewGuid();
        public string Text { get; set; } = string.Empty;
        public int Points { get; set; }
        public QuestionType Type { get; set; }

        public Guid QuizId { get; set; } // عشان تربط السؤال بالاختبار

        public List<AddAnswerOptionDto> AnswerOptions { get; set; } = new();
    }
}
