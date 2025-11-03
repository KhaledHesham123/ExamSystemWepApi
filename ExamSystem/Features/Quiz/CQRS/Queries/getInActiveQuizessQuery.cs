using ExamSystem.Features.Quiz.DTOS;
using ExamSystem.Shared.SharedInterfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Features.Quiz.CQRS.Queries
{
    public record getInActiveQuizessQuery : IRequest<IEnumerable<ActiveQuizGraphDto>>;

    public class getInActiveQuizessQueryHandler : IRequestHandler<getInActiveQuizessQuery, IEnumerable<ActiveQuizGraphDto>>
    {
        private readonly IGenericRepository<Model.Quiz> quizRepo;

        public getInActiveQuizessQueryHandler(IGenericRepository<Model.Quiz> QuizRepo)
        {
            quizRepo = QuizRepo;
        }
        public async Task<IEnumerable<ActiveQuizGraphDto>> Handle(getInActiveQuizessQuery request, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            var inactiveQuizzes = await quizRepo.GetAll()
                .Where(q => q.EndDate < now && !q.IsDeleted)
                .ToListAsync(cancellationToken);
            if (inactiveQuizzes == null || !inactiveQuizzes.Any())
            {
                return new List<ActiveQuizGraphDto>(); // Return an empty list if no active exams found
            }
            var mappedQuizze = new List<ActiveQuizGraphDto>();


            foreach (var inactiveQuizze in inactiveQuizzes)
            {
                mappedQuizze.Add(new ActiveQuizGraphDto()
                {
                    QuizId = inactiveQuizze.Id,
                    QuizIdTitle = inactiveQuizze.Title

                });
            }
            return mappedQuizze;
        }
    }
}