using ExamSystem.Features.Diploma.Model;
using ExamSystem.Features.Quiz.Model;

namespace ExamSystem.Features.Identity.Model
{
    public class Student: ApplicationUser
    {
        public string StudentRole { get; set; } = string.Empty;
        public int TotalQuizzesTaken { get; set; }
        public decimal OverallScore { get; set; }

        public ICollection<StudentDiploma> studentDiplomas { get; set; }=new HashSet<StudentDiploma>();
        public ICollection<QuizAttempt> QuizAttempts { get; set; }=new HashSet<QuizAttempt>();
    }
}
