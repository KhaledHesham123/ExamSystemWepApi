namespace ExamSystem.Features.Question.CQRS.Orchestrators.OrchestratorsContracts
{
    public interface IDeleteQuestionOrchestrator
    {
         Task<bool> DeleteQuestionAsync(Guid questionId);
    }
}
