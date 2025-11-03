using ExamSystem.Features.Quiz.CQRS.Commands;
using ExamSystem.Features.Quiz.CQRS.Queries;
using ExamSystem.Features.Quiz.DTOS;
using ExamSystem.Features.Quiz.Model;
using MediatR;

namespace ExamSystem.Features.Quiz.CQRS.Orchestrators
{
    public record SubmitQuizOrchestrator(Guid studentid,Guid Quizid,IEnumerable<SubmitAnswerDto> Answers):IRequest<int>;

    public class SubmitQuizOrchestratorHandler : IRequestHandler<SubmitQuizOrchestrator, int>
    {
        private readonly IMediator mediator;

        public SubmitQuizOrchestratorHandler(IMediator mediator)
        {
            this.mediator = mediator;
        }
        public async Task<int> Handle(SubmitQuizOrchestrator request, CancellationToken cancellationToken)
        {
            var Quiz = await mediator.Send(new GetQuizbyidWithincluds(request.Quizid));
            int totalScore = 0;

            var studentAnswers = new List<StudentAnswer>();

            foreach (var Answer in request.Answers)
            {
                var question = Quiz.Questions.FirstOrDefault(q => q.Id == Answer.QuestionId);
                if (question == null) continue;

                var SelectedOption= question.AnswerOptions.FirstOrDefault(x=>x.Id==Answer.SelectedAnswerId); // bgeb mn il answer option il answer ele howa e5trha

                bool isCorrect = SelectedOption?.IsCorrect ?? false; // low null 7t flase

                if (isCorrect) totalScore = totalScore + question.Points;


                studentAnswers.Add(new StudentAnswer
                {
                    Id = Guid.NewGuid(),
                    StudentId = request.studentid,
                    QuizId = request.Quizid,
                    QuestionId = question.Id,
                    SelectedAnswerId = Answer.SelectedAnswerId,
                    AnsweredAt = DateTime.UtcNow,
                    IsCorrect = isCorrect
                });

            }
            await mediator.Send(new AddStudentAnswersCommand(studentAnswers));

            await mediator.Send(new UpdateQuizAttemptScoreCommand(request.studentid, request.Quizid, totalScore));

            return totalScore;

        }
    }
}
