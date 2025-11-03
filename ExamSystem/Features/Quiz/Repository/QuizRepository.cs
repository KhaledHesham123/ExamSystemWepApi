using ExamSystem.Shared;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Features.Quiz.Repository
{
    public class QuizRepository:GenericRepository<Quiz.Model.Quiz>,IQuizRepository
    {
        public QuizRepository(Data.Context.ApplicationDbContext applicationDb) : base(applicationDb)
        {

        }

        public async Task<IEnumerable<Quiz.Model.Quiz>> GetActiveQuizzesAsync(DateTime now)
        {
            return await _dbcontext.Quizzes
                .Where(q => q.StartDate <= now && q.EndDate >= now)
                .ToListAsync();
        }

        // 🟩 Inactive Quizzes
        public async Task<IEnumerable<Quiz.Model.Quiz>> GetInactiveQuizzesAsync(DateTime now)
        {
            return await _dbcontext.Quizzes
                .Where(q => q.EndDate < now)
                .ToListAsync();
        }


    }
    
    
}
