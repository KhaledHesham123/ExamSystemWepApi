using ExamSystem.Features.Question.Model;
using ExamSystem.Features.Quiz.Model; 
using ExamSystem.Shared;
using System.Text.Json.Serialization;
namespace ExamSystem.Features.Quiz.Model

{
    public class Question :BaseEntity
    {
        public string Text { get; set; } = string.Empty;
        public QuestionType Type { get; set; }  
        public Guid QuizId { get; set; }
        [JsonIgnore] // ✅ هنا نمنع إرسال الـ Quiz جوه الـ Question

        public Quiz Quiz { get; set; }=null!;
        public int Points { get; set; }
      
        public ICollection<AnswerOption> AnswerOptions { get; set; }=new HashSet<AnswerOption>();
        public ICollection<StudentAnswer> StudentAnswers { get; set; } = new HashSet<StudentAnswer>();
      
    }
}
