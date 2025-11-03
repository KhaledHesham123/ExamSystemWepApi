namespace ExamSystem.Features.Quiz.DTOS
{
    public class SubmitAnswerDto
    {
        public Guid QuestionId { get; set; }
        public Guid? SelectedAnswerId { get; set; }
    }
}
