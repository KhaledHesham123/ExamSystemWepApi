using ExamSystem.Features.Question.Model;

namespace ExamSystem.Features.Question.Dtos
{
    public class EditQuestionDto
    {
        public Guid Id { get; set; }                
        public string Text { get; set; } = string.Empty;  
        public int Points { get; set; }            
        public QuestionType Type { get; set; }


        public List<AnswerOptionDto> AnswerOptions { get; set; } = new();  


        public Guid QuizId { get; set; }
    }
}
