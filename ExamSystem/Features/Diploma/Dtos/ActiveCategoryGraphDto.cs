namespace ExamSystem.Features.Diploma.Dtos
{
    public class ActiveCategoryGraphDto
    {
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int QuizzesCount { get; set; }
    }
}
