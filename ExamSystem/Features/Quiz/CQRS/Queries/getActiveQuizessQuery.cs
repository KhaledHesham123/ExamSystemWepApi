using ExamSystem.Features.Quiz.DTOS;
using ExamSystem.Features.Quiz.Model;
using ExamSystem.Shared.SharedInterfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Features.Quiz.CQRS.Queries
{
    public class getActiveQuizessQuery
    {
        public record getActiveQuizesssQuery : IRequest<IEnumerable<ActiveQuizGraphDto>>;


        public class getActiveQuizessQueryHandler : IRequestHandler<getActiveQuizesssQuery, IEnumerable<ActiveQuizGraphDto>>
        {
            private readonly IGenericRepository<Model.Quiz> quizrepository;

            public getActiveQuizessQueryHandler(IGenericRepository<Model.Quiz> Quizrepository )
            {
                quizrepository = Quizrepository;
            }
            public async Task<IEnumerable<ActiveQuizGraphDto>> Handle(getActiveQuizesssQuery request, CancellationToken cancellationToken)
            {
                var now = DateTime.UtcNow;
                var activeQuizzes = await quizrepository
                  .GetAll()
                  .Where(q => q.StartDate <= now && q.EndDate >= now && !q.IsDeleted)
                  .ToListAsync(cancellationToken);

                if (activeQuizzes == null || !activeQuizzes.Any())
                {
                    return new List<ActiveQuizGraphDto>(); // Return an empty list if no active exams found
                }

                var mappedQuizze = new List<ActiveQuizGraphDto>();
                foreach (var quiz in activeQuizzes)
                {
                    mappedQuizze.Add(new ActiveQuizGraphDto()
                    {
                        QuizId = quiz.Id,
                        QuizIdTitle = quiz.Title
                        // AttemptsCount=quiz.Attempts.Count ToDo
                    });

                }
                ;

                return mappedQuizze;
            }
        }
    }
}
