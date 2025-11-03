using ExamSystem.Features.Question.CQRS.Commend;
using ExamSystem.Features.Question.CQRS.Orchestrators.OrchestratorsContracts;
using ExamSystem.Features.Question.CQRS.Queries;
using MediatR;
using Microsoft.AspNetCore.Components.Forms;

namespace ExamSystem.Features.Question.CQRS.Orchestrators
{
    public class DeleteQuestionOrchestrator : IDeleteQuestionOrchestrator
    {
        private readonly IMediator _mediator;

        public DeleteQuestionOrchestrator(IMediator mediator)
        {
            this._mediator = mediator;
        }
        public async Task<bool> DeleteQuestionAsync(Guid questionId)
        {
            var question = await _mediator.Send(new GetQuistionByid(questionId));
            if (question == null)
            {
                return false; // السؤال مش موجود
            }

            // امسح الـAnswers الأول
            var deleteAnswersResult = await _mediator.Send(new DeleteAnswersCommend(question));

            // لو ما اتحذفوش الـAnswers ارجع false
            if (!deleteAnswersResult)
            {
                return false;
            }

            // امسح السؤال نفسه
            var deleteQuestionResult = await _mediator.Send(new DeleteQuestionCommend(question));

            return deleteQuestionResult;

        }
    }
}
