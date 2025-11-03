using ExamSystem.Shared;
using ExamSystem.Shared.SharedInterfaces;
using MediatR;

namespace ExamSystem.Features.Quiz.CQRS.Queries
{
   
    public record GetQuizbyidWithincluds(Guid id) : IRequest<Model.Quiz>;

    public class GetQuizbyidWithincludsHandler : IRequestHandler<GetQuizbyidWithincluds, Model.Quiz>
    {
        private readonly IGenericRepository<Model.Quiz> _repo;
        public GetQuizbyidWithincludsHandler(IGenericRepository<Model.Quiz> repo)
        {
            _repo = repo;
        }
        public async Task<Model.Quiz> Handle(GetQuizbyidWithincluds request, CancellationToken cancellationToken)
        {
            var quiz = await _repo.GetByIdWithIncludeAsync(request.id, q => q.Questions,
                q => q.Questions.Select(qq => qq.AnswerOptions),
                q => q.Questions.Select(qq => qq.StudentAnswers));
            if (quiz == null || quiz.IsDeleted)
            {
                throw new NotFoundException("Quiz Not Found !!");
            }
            return quiz;
        }
    }
}
