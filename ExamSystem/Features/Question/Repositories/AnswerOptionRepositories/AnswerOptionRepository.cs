using ExamSystem.Shared;
using ExamSystem.Shared.SharedInterfaces;
using AnswerOptionEntity = ExamSystem.Features.Quiz.Model.AnswerOption;

namespace ExamSystem.Features.Question.Repositories.AnswerOptionRepositories
{
    public class AnswerOptionRepository: GenericRepository<AnswerOptionEntity>, IAnswerOptionRepository
    {
        public AnswerOptionRepository(Data.Context.ApplicationDbContext applicationDb) : base(applicationDb)
        {
        }
    }
    
    
}
