using ExamSystem.Features.Identity.Model;
using ExamSystem.Features.Quiz.CQRS.Commands;
using ExamSystem.Features.Quiz.CQRS.Queries;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ExamSystem.Features.Quiz.CQRS.Orchestrators
{
    public record StartQuizOrchestrator(Guid QuizId,Guid StudentId) : IRequest<Guid>;

    public class StartQuizCommandHandler : IRequestHandler<StartQuizOrchestrator, Guid>
    {
        private readonly IMediator mediator;
        private readonly UserManager<ApplicationUser> userManager;

        public StartQuizCommandHandler(IMediator mediator, UserManager<ApplicationUser> _UserManager)
        {
            this.mediator = mediator;
            userManager = _UserManager;
        }
        public async Task<Guid> Handle(StartQuizOrchestrator request, CancellationToken cancellationToken)
        {
            var quiz = await mediator.Send(new GetQuizbyidQuiry( request.QuizId ));

            var student = await userManager.FindByIdAsync(request.StudentId.ToString());

            if (quiz == null || student == null)
                throw new Exception("Invalid quiz or student ID");

            var attemptId = await mediator.Send(new StartQuizCommand(quiz,student));

            return attemptId.QuizId;


        }
    }



}
