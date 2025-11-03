using ExamSystem.Features.Question.Model;
using ExamSystem.Shared;
using System.Text.Json.Serialization;
namespace ExamSystem.Features.Quiz.Model
{
    public class Quiz:BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DurationInMinutes { get; set; }
        public int TotalQuestion { get; set; }
        public int PassScore { get; set; }
        public string IconUrl { get; set; } = string.Empty;
        public DateTime StartDate { get; set; } 
        public DateTime EndDate { get; set; }
        public Guid DiplomaId { get; set; }
        [JsonIgnore] // ✅ لتجنب التكرار داخل Quiz

        public Diploma.Model.Diploma Diploma { get; set; }=null!;
        public string Instructions { get; set; } = string.Empty;
        public int Order {  get; set; }
        public ICollection<Question> Questions { get; set; }=new HashSet<Question>();

        public ICollection<QuizAttempt> QuizAttempts { get; set; }=new HashSet<QuizAttempt>();

    }
}
