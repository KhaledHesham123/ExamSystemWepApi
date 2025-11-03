using ExamSystem.Shared;
using System.Text.Json.Serialization;

namespace ExamSystem.Features.Quiz.Model
{
    public class AnswerOption:BaseEntity
    {
        public string Text { get; set; } = string.Empty;
        public int Order { get; set; }
        public bool IsCorrect { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public Guid QuestionId { get; set; }
        [JsonIgnore]

        public Question? Question { get; set; }
    }
}
