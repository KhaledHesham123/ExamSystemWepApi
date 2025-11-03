using ExamSystem.Features.Question.CQRS.Commend;
using ExamSystem.Features.Question.CQRS.Queries;
using ExamSystem.Features.Question.Dtos;
using ExamSystem.Features.Quiz.CQRS.Queries;
using MediatR;
using QuestionEntity = ExamSystem.Features.Quiz.Model.Question; // <- صححنا المسار

namespace ExamSystem.Features.Question.CQRS.Orchestrators
{
    public record AddQuestionOrchestrator(AddQuistionDto AddQuistionDto ):IRequest<QuestionEntity>;

    public class AddQuestionOrchestratorHandler : IRequestHandler<AddQuestionOrchestrator, QuestionEntity>
    {
        private readonly IMediator _mediator;

        public AddQuestionOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<QuestionEntity> Handle(AddQuestionOrchestrator request, CancellationToken cancellationToken)
        {
            var quiz= await _mediator.Send(new GetQuizbyidQuiry(request.AddQuistionDto.QuizId), cancellationToken);
            if (quiz==null)
            {
                throw new ArgumentException("there is no Quiz wiht this id");
            }
            // 1️⃣ Add Question
            var question = await _mediator.Send(new AddQuistionCommend(request.AddQuistionDto), cancellationToken);

            // 2️⃣ Add its Answer Options
            foreach (var option in request.AddQuistionDto.AnswerOptions)
            {
                await _mediator.Send(new AddAnswerOptionCommand(question.Id, option), cancellationToken);
            }

            return question;
        }
    }

}
