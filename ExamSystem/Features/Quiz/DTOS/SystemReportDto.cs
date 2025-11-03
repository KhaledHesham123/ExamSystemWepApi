using ExamSystem.Features.Diploma.Dtos;

namespace ExamSystem.Features.Quiz.DTOS
{
    public class SystemReportDto
    {
        public int ActiveQuizess { get; set; }
        public int InactiveQuizess { get; set; }

        public IEnumerable<ActiveQuizGraphDto> MostActiveExams { get; set; } 
        public IEnumerable<ActiveCategoryGraphDto> MostActiveCategories { get; set; }
    }
}
