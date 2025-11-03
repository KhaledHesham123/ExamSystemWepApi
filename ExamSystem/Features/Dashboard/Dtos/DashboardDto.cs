namespace ExamSystem.Features.Dashboard.Dtos
{
    public class DashboardDto 
    {
        public Guid StudentId { get; set; }
        public int TotalQuizzesTaken { get; set; } 
        public decimal OverallScore { get; set; }
        public int CorrectAnswers { get; set; }
      
      
    }
}
