using ExamSystem.Features.Diploma.Dtos;
using ExamSystem.Shared.SharedInterfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Features.Diploma.CQRS.Queries
{
    public record GetMostActiveCategories : IRequest<IEnumerable<ActiveCategoryGraphDto>>;

    public class GetMostActiveCategoriesHandler : IRequestHandler<GetMostActiveCategories, IEnumerable<ActiveCategoryGraphDto>>
    {
        private readonly IGenericRepository<Model.Diploma> diplomaRepo;

        public GetMostActiveCategoriesHandler(IGenericRepository<Model.Diploma> DiplomaRepo)
        {
            diplomaRepo = DiplomaRepo;
        }
        public async Task<IEnumerable<ActiveCategoryGraphDto>> Handle(GetMostActiveCategories request, CancellationToken cancellationToken)
        {
            var Categories = await diplomaRepo
            .GetAll()
            .Include(d => d.Quizzes)
            .OrderByDescending(x => x.Quizzes.Count())
            .Take(5)
            .ToListAsync(cancellationToken);

            if (Categories == null || !Categories.Any())
            {
                return new List<ActiveCategoryGraphDto>(); // Return an empty list if no  Categories found
            }
            var mappedCategories = new List<ActiveCategoryGraphDto>();

            foreach (var category in Categories)
            {
                mappedCategories.Add(new ActiveCategoryGraphDto()
                {
                    CategoryId = category.Id,
                    CategoryName = category.Name,
                    QuizzesCount = category.Quizzes.Count
                });
            }

            return mappedCategories; // ⬅️ لازم ترجع


        }
    }
}
