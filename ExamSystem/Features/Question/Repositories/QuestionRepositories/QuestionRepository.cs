using ExamSystem.Data.Context;
using ExamSystem.Shared;
using QuestionEntity = ExamSystem.Features.Quiz.Model.Question; // <- صححنا المسار


namespace ExamSystem.Features.Question.Repositories.QuestionRepositories
{
    public class QuestionRepository:GenericRepository<QuestionEntity>, IQuestionRepository
    {
        public QuestionRepository(ApplicationDbContext applicationDb) : base(applicationDb)
        {
        }
    }
    
    
}
