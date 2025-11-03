using ExamSystem.Data.Context;
using ExamSystem.Features.Quiz.DTOS;
using ExamSystem.Features.Quiz.Model;
using ExamSystem.Shared;
using ExamSystem.Shared.SharedInterfaces;
using ExamSystem.Shared.Specification;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using QuizModel = ExamSystem.Features.Quiz.Model.Quiz;


namespace ExamSystem.Features.Quiz.CQRS.Queries
{
    public record GetQuizByCategoryQury(string? Category, int pageSize, int pageindex,
        string? sortby = "createdAt"
        , string? sortdirc = "desc",
        string? search = null) : IRequest<PaginatedListDto<QuizTOreturnDto>>
    {
        public class GetQuizByCategoryQuryHandler : BaseQueryHandler , IRequestHandler<GetQuizByCategoryQury, PaginatedListDto<QuizTOreturnDto>>
        {
            private readonly IGenericRepository<QuizModel> quizRepo;

            public GetQuizByCategoryQuryHandler(IGenericRepository<Model.Quiz> QuizRepo)
            {
                quizRepo = QuizRepo;
            }
           

            async Task<PaginatedListDto<QuizTOreturnDto>> IRequestHandler<GetQuizByCategoryQury, PaginatedListDto<QuizTOreturnDto>>.Handle(GetQuizByCategoryQury request, CancellationToken cancellationToken)
            {
                ValidatePagination(request.pageindex, request.pageSize);

                if (string.IsNullOrEmpty(request.Category))
                {
                    return new PaginatedListDto<QuizTOreturnDto>(); // Return an empty list if category is null or empty
                }
                var quizzes = quizRepo
                   .GetAll()
                   .Include(q => q.Diploma) // عشان تجيب الـ Diploma.Name
                   .Where(q => q.Diploma.Name == request.Category);
                if (quizzes == null || !quizzes.Any())
                {
                    return new PaginatedListDto<QuizTOreturnDto>(); // Return an empty list if no quizzes found
                }

                quizzes =ApplySearch(quizzes, request.search, d => d.Title);

                quizzes = ApplySorting(quizzes, request.sortby ?? "createdAt", request.sortdirc ?? "desc", d => d.Id,
                    new Dictionary<string, Expression<Func<Quiz.Model.Quiz, object>>>
                    {
                     { "title", d => d.Title },
                     { "startDate", d => d.StartDate },
                     { "endDate", d => d.EndDate },
                     { "durationInMinutes", d => d.DurationInMinutes },
                     { "totalQuestions", d => d.TotalQuestion },
                     { "categoryName", d => d.Diploma.Name },
                    });

                var totalCount = await quizzes.CountAsync(cancellationToken);


                quizzes = ApplyPagination(quizzes, request.pageindex, request.pageSize);


                var mappedquizzes = await quizzes.Select(quiz => new QuizTOreturnDto
                {
                    Id = quiz.Id,
                    Title = quiz.Title,
                    StartDate = quiz.StartDate,
                    CategoryName=quiz.Diploma.Name,
                    DurationInMinutes=quiz.DurationInMinutes,
                    EndDate=quiz.EndDate,
                    IconUrl=quiz.IconUrl,
                    TotalQuestions=quiz.TotalQuestion

                }).ToListAsync(cancellationToken); ;

                return new PaginatedListDto<QuizTOreturnDto>
                {
                    PageSize = request.pageSize,
                    Items = mappedquizzes,
                    PageNumber =request.pageindex,
                    TotalCount= totalCount
                };
            }
        }
    }


}
