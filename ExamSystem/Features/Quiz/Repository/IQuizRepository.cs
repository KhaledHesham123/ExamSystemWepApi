using ExamSystem.Shared.SharedInterfaces;


namespace ExamSystem.Features.Quiz.Repository
{
    public interface IQuizRepository:IGenericRepository<Model.Quiz>
    {
        Task<IEnumerable<Quiz.Model.Quiz>> GetActiveQuizzesAsync(DateTime now);
        Task<IEnumerable<Quiz.Model.Quiz>> GetInactiveQuizzesAsync(DateTime now);
    }
}
