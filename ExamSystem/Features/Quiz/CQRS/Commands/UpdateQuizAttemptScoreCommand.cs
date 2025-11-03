using ExamSystem.Features.Quiz.Model;
using ExamSystem.Shared.SharedInterfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Features.Quiz.CQRS.Commands
{
    public record UpdateQuizAttemptScoreCommand(Guid StudentId, Guid QuizId, int Score) : IRequest<bool>;

    public class UpdateQuizAttemptScoreCommandHandler : IRequestHandler<UpdateQuizAttemptScoreCommand, bool>
    {
        private readonly IGenericRepository<QuizAttempt> repository;

        public UpdateQuizAttemptScoreCommandHandler(IGenericRepository<QuizAttempt> genericRepository)
        {
            this.repository = genericRepository;
        }
        public async Task<bool> Handle(UpdateQuizAttemptScoreCommand request, CancellationToken cancellationToken)
        {
            var attempt = await repository
                .GetAll()
                .FirstOrDefaultAsync(a =>
                    a.StudentId == request.StudentId &&
                    a.QuizId == request.QuizId,
                    cancellationToken);

            if (attempt == null)
                throw new Exception("Quiz attempt not found");

            attempt.Score = request.Score;
            attempt.Status = QuizAttemptStatus.Completed; 
            attempt.CompletedAt = DateTime.UtcNow;

            var result = await repository.SaveChangesAsync(cancellationToken);

            return result > 0;

        }
    }
}
