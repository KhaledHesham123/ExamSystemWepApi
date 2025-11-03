using ExamSystem.Features.Question.Dtos;
using ExamSystem.Features.Quiz.DTOS;
using ExamSystem.Features.Quiz.Model;
using ExamSystem.Shared;
using ExamSystem.Shared.SharedInterfaces;
using ExamSystem.Shared.Specification;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ExamSystem.Features.Quiz.CQRS.Queries
{
    public record GetAllQuizzesQuery(int pageSize,int pageindex,string? sortby= "createdAt"
        ,string? sortdirc= "desc",
        string? search=null)
        : IRequest<PaginatedListDto<QuizTOreturnDto>>;

    public class GetAllQuizzesQueryHandler : BaseQueryHandler, IRequestHandler<GetAllQuizzesQuery, PaginatedListDto<QuizTOreturnDto>>
    {
        private readonly IGenericRepository<Model.Quiz> quizRepo;

        public GetAllQuizzesQueryHandler(IGenericRepository<Quiz.Model.Quiz> QuizRepo)
        {
            quizRepo = QuizRepo;
        }
        public async Task<PaginatedListDto<QuizTOreturnDto>> Handle(GetAllQuizzesQuery request, CancellationToken cancellationToken)
        {
            ValidatePagination(request.pageindex, request.pageSize);

            //var quizzes = await _unitOfWork.QuizRepository.GetAllWithSpecAsync(spec);
            var quizzes = quizRepo
                 .GetAll()
                   .Include(x => x.Diploma)
                    .Include(x => x.QuizAttempts)
                     .Include(x => x.Questions)
                      .Where(q => !q.IsDeleted);

            if (quizzes == null || !quizzes.Any())
            {
                return new PaginatedListDto<QuizTOreturnDto>(); // Return an empty list if no quizzes found
            }

            quizzes = ApplySearch(quizzes, request.search, d => d.Title);

            quizzes = ApplySorting(quizzes, request.sortby ?? "createdAt", request.sortdirc ?? "desc", d => d.Id,
                new Dictionary<string, Expression<Func<Quiz.Model.Quiz, object>>>
                {
                    { "title", d => d.Title },
                    { "startDate", d => d.StartDate },
                    { "endDate", d => d.EndDate },
                    { "durationInMinutes", d => d.DurationInMinutes },
                    { "totalQuestions", d => d.TotalQuestion },
                    { "categoryName", d => d.Diploma.Name },
                    { "numberOfAttempts", d => d.QuizAttempts.Count }
                });

            quizzes = ApplyPagination(quizzes, request.pageindex, request.pageSize);

            var mappedQuizzes = new List<QuizTOreturnDto>();

            var questionDtos = new List<ExamSystem.Features.Question.Dtos.QuestionToReturnDto>();

            foreach (var quiz in quizzes)
            {
                // هنا بنعمل تحويل للأسئلة الخاصة بالـ Quiz

                foreach (var question in quiz.Questions)
                {

                    questionDtos.Add(new ExamSystem.Features.Question.Dtos.QuestionToReturnDto
                    {
                        Id = question.Id,
                        Text = question.Text,
                        Points = question.Points,
                        Type = question.Type.ToString(),
                    });
                }

                // هنا بنبني الـ QuizTOreturnDto ونضيفه للقائمة
                mappedQuizzes.Add(new QuizTOreturnDto
                {
                    Id = quiz.Id,
                    Title = quiz.Title,
                    StartDate = quiz.StartDate,
                    EndDate = quiz.EndDate,
                    DurationInMinutes = quiz.DurationInMinutes,
                    TotalQuestions = quiz.TotalQuestion,
                    IconUrl = quiz.IconUrl,
                    CategoryName = quiz.Diploma.Name,
                    Questions = questionDtos // الأسئلة اللي فوق
                });
            }

            return new PaginatedListDto<QuizTOreturnDto>
            {
                Items = mappedQuizzes,
                TotalCount = mappedQuizzes.Count,
                PageNumber = request.pageindex,
                PageSize = request.pageSize
            };

        }

    }
    
}
