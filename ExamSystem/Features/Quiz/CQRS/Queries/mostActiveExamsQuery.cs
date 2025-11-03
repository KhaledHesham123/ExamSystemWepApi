using ExamSystem.Features.Diploma.Dtos;
using ExamSystem.Features.Quiz.DTOS;
using ExamSystem.Shared.SharedInterfaces;
using ExamSystem.Shared.Specification;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Features.Quiz.CQRS.Queries
{
    public record mostActiveExamsQuery:IRequest<IEnumerable<ActiveQuizGraphDto>>;

    public class mostActiveExamsQueryHandler : IRequestHandler<mostActiveExamsQuery, IEnumerable<ActiveQuizGraphDto>>
    {
        private readonly IGenericRepository<Model.Quiz> quizRepo;

        public mostActiveExamsQueryHandler(IGenericRepository<Model.Quiz> QuizRepo)
        {
            quizRepo = QuizRepo;
        }
        public async Task<IEnumerable<ActiveQuizGraphDto>> Handle(mostActiveExamsQuery request, CancellationToken cancellationToken)
        {
            var quizess = await quizRepo
                .GetAll()
                .Where(q => !q.IsDeleted) // Exclude deleted quizzes
                .Include(q => q.QuizAttempts) // مهم عشان يجيب Attempts
                .ToListAsync(cancellationToken);
            if (quizess == null || !quizess.Any())
            {
                return new List<ActiveQuizGraphDto>(); // Return an empty list if no active exams found
            }

            var mappedQuizze = quizess.Select(g => new ActiveQuizGraphDto
            {
                AttemptsCount = g.QuizAttempts.Count,
                QuizId = g.Id,
                QuizIdTitle = g.Title
            })
             .OrderByDescending(x => x.AttemptsCount)
             .Take(5);


            return mappedQuizze;


        }
    }
}
