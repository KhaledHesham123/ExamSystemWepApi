using ExamSystem.Features.Identity.Model;
using ExamSystem.Shared;

namespace ExamSystem.Features.Quiz.Model
{
    public class QuizAttempt
    {
       
        public Guid QuizId { get; set; }
        public Quiz Quiz { get; set; }=null!;
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int Score { get; set; }
        public TimeSpan TimeSpent { get; set; } 
        public bool WasAutoSubmitted { get; set; }
        public bool IsDeleted { get; set; }
        public int TotalQuestions { get; set; }
        public QuizAttemptStatus Status { get; set; }
        public ICollection<StudentAnswer> StudentAnswers { get; set; } = new HashSet<StudentAnswer>();

    }
}
