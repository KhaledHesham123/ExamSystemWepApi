using ExamSystem.Shared;
using ExamSystem.Shared.SharedInterfaces;
using MediatR;

namespace ExamSystem.Features.Quiz.CQRS.Queries
{
    public record GetQuizbyidQuiry(Guid id): IRequest<Model.Quiz>;

    public class GetQuizbyidQuiryHandler : IRequestHandler<GetQuizbyidQuiry, Model.Quiz>
    {
        private readonly IGenericRepository<Model.Quiz> _repo;
        public GetQuizbyidQuiryHandler(IGenericRepository<Model.Quiz> repo)
        {
            _repo = repo;
        }
        public async Task<Model.Quiz> Handle(GetQuizbyidQuiry request, CancellationToken cancellationToken)
        {
            var quiz = await _repo.GetByIdAsync(request.id);
            if (quiz == null || quiz.IsDeleted)
            {
                throw new NotFoundException("Quiz Not Found !!");
            }
            return quiz;
        }
    }



}
