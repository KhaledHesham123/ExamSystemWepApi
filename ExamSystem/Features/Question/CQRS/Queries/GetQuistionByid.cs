using ExamSystem.Features.Quiz.Model;
using ExamSystem.Shared.SharedInterfaces;
using ExamSystem.Shared.Specification;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QuestionEntity = ExamSystem.Features.Quiz.Model.Question;


namespace ExamSystem.Features.Question.CQRS.Queries
{
    public record GetQuistionByid(Guid id):IRequest<ExamSystem.Features.Quiz.Model.Question?>;

    public class GetQuistionByidHandler : IRequestHandler<GetQuistionByid, ExamSystem.Features.Quiz.Model.Question>
    {
        private readonly IGenericRepository<QuestionEntity> quistionRepo;

        public GetQuistionByidHandler(IGenericRepository<QuestionEntity> QuistionRepo)
        {
            quistionRepo = QuistionRepo;
        }
        public async Task<ExamSystem.Features.Quiz.Model.Question?> Handle(GetQuistionByid request, CancellationToken cancellationToken)
        {
            var question = await quistionRepo
              .GetAll()
              .Include(q => q.AnswerOptions)
              .Include(q => q.StudentAnswers)
              .FirstOrDefaultAsync(q => q.Id == request.id, cancellationToken);
            if (question==null)
            {
                return null;
            }
            return question;
        }
    }


}
