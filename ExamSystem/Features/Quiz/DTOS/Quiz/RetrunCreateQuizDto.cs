using System.ComponentModel.DataAnnotations;

namespace ExamSystem.Features.Quiz.DTOS.Quiz
{
    public class RetrunCreateQuizDto
    {
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        [Range(20, 180, ErrorMessage = "the max of duration 180 minutes and the min 20 minutes")]

        public int DurationInMinutes { get; set; }
        public int TotalQuestion { get; set; }
        public int PassScore { get; set; }
        public string IconUrl { get; set; } = null!;
        public string Instructions { get; set; } = string.Empty;
        public int Order { get; set; }
    }
}
