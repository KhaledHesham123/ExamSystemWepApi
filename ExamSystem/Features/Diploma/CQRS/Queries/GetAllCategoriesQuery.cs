using ExamSystem.Features.Diploma.Dtos;
using ExamSystem.Features.Diploma.Model;
using ExamSystem.Shared.SharedInterfaces;
using ExamSystem.Shared.Specification;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

namespace ExamSystem.Features.Diploma.CQRS.Queries
{
    public record GetAllCategoriesQuery:IRequest<IEnumerable<CategoryToReturnDto>>
    {
        public class GetAllCategoriesQueryHandler : IRequestHandler<GetAllCategoriesQuery, IEnumerable<CategoryToReturnDto>>
        {
            private readonly IGenericRepository<Model.Diploma> genericRepository;

            public GetAllCategoriesQueryHandler(IGenericRepository<Model.Diploma> genericRepository )
            {
                this.genericRepository = genericRepository;
            }
            public async Task<IEnumerable<CategoryToReturnDto>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
            {
               
                var categories = await genericRepository.GetAll().Include(x=> x.studentDiplomas).Include(x=> x.Quizzes).ToListAsync(cancellationToken);

                if (categories == null || !categories.Any())
                {
                    return new List<CategoryToReturnDto>(); // Return an empty list if no categories found
                }

                var mappedCategories = categories.Select(category => new CategoryToReturnDto
                {
                    Id = category.Id,
                    Name = category.Name,
                    Description = category.Description,
                    IconUrl = category.IconUrl,
                    TotalStudents = category.studentDiplomas?.Count ?? 0,
                    TotalQuizzes = category.Quizzes?.Count ?? 0
                });

                return mappedCategories;
            }
        }
    }


}
