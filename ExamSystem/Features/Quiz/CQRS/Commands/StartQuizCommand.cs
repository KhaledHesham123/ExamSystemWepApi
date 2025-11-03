using ExamSystem.Data.Context;
using ExamSystem.Features.Identity.Model;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Features.Quiz.CQRS.Commands
{
    public record StartQuizCommand(Model.Quiz Quiz,ApplicationUser User):IRequest<Model.QuizAttempt>;

    public class StartQuizCommandHandler : IRequestHandler<StartQuizCommand, Model.QuizAttempt>
    {
        private readonly ApplicationDbContext context;

        public StartQuizCommandHandler(ApplicationDbContext context)
        {
            this.context = context;
        }
        public async Task<Model.QuizAttempt> Handle(StartQuizCommand request, CancellationToken cancellationToken)
        {
            var quizAttempt = new Model.QuizAttempt
            {
                QuizId = request.Quiz.Id,
                StudentId = Guid.Parse(request.User.Id.ToString()),
                StartedAt = DateTime.UtcNow,
                Status = Model.QuizAttemptStatus.InProgress,
                TotalQuestions = request.Quiz.Questions.Count
                
            };

            context.QuizAttempts.Add(quizAttempt);

            await context.SaveChangesAsync(cancellationToken);

            //return Task.FromResult(quizAttempt);
            return quizAttempt;
        }
    }



}
