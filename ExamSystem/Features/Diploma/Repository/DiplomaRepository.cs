using ExamSystem.Data.Context;
using ExamSystem.Features.Diploma.Dtos;
using ExamSystem.Shared;
using ExamSystem.Shared.Specification;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Features.Diploma.Repository
{
    public class DiplomaRepository : GenericRepository<Model.Diploma>, IDiplomaRepository
    {
        public DiplomaRepository(ApplicationDbContext applicationDb) :base(applicationDb)
        {
            
        }

        public async Task<IEnumerable<Model.Diploma>> GetMostActiveCategoriesAsync()
        {
            var mostActiveCategories = await _dbcontext.Diplomas
                .Include(d => d.Quizzes) 
               
                .OrderByDescending(x => x.Quizzes.Count())
                .Take(5)
                .ToListAsync();

            return mostActiveCategories;
        }
    }


}

