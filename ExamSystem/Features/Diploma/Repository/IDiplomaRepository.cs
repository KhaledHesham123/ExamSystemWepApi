using ExamSystem.Features.Diploma.Dtos;
using ExamSystem.Shared;
using ExamSystem.Shared.SharedInterfaces;
using Microsoft.Identity.Client;
using DiplomaEntity = ExamSystem.Features.Diploma.Model.Diploma;

namespace ExamSystem.Features.Diploma.Repository
{
    public interface IDiplomaRepository : IGenericRepository<DiplomaEntity>
    {
        Task<IEnumerable<Model.Diploma>> GetMostActiveCategoriesAsync();

    }
}
