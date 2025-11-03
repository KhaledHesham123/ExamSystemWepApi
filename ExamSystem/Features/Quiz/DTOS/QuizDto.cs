namespace ExamSystem.Features.Quiz.DTOS
{
    public class QuizDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public Guid DiplomaId { get; set; }
    }
}
