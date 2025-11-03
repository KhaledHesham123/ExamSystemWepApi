using ExamSystem.Features.Quiz.Model;
using ExamSystem.Shared;

namespace ExamSystem.Features.Quiz.Model
{
    public class StudentAnswer:BaseEntity
    {
        public Guid StudentId { get; set; }
        public Guid QuizId { get; set; }
        public QuizAttempt? QuizAttempt { get; set; } 
        public Guid QuestionId { get; set; }
        public Question? Question { get; set; }

        public Guid? SelectedAnswerId { get; set; }
        public DateTime AnsweredAt { get; set; }
        public bool IsCorrect { get; set; }


    }
}
