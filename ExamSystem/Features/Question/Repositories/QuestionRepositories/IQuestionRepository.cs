using ExamSystem.Features.Quiz.Model;
using ExamSystem.Shared.SharedInterfaces;
using QuestionEntity = ExamSystem.Features.Quiz.Model.Question;

namespace ExamSystem.Features.Question.Repositories.QuestionRepositories
{
    public interface IQuestionRepository:IGenericRepository<QuestionEntity>
    {
    }
}
