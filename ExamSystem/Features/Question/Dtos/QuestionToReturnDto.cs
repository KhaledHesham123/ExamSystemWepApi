using ExamSystem.Features.Question.Model;
using ExamSystem.Features.Quiz.Model;

namespace ExamSystem.Features.Question.Dtos
{
    public class QuestionToReturnDto
    {
        public Guid Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // أو enum string
        public int Points { get; set; }

        public IEnumerable<AnswerOptionDto> AnswerOptions { get; set; }
            = new List<AnswerOptionDto>();
    }
}
