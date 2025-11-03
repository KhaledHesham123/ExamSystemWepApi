using ExamSystem.Features.Question.Dtos;
using ExamSystem.Features.Quiz.Model;
using ExamSystem.Shared.SharedInterfaces;
using MediatR;

namespace ExamSystem.Features.Question.CQRS.Commend
{
    public record AddAnswerOptionCommand(Guid QuestionId, AddAnswerOptionDto OptionDto) : IRequest<AnswerOption>;

    public class AddAnswerOptionCommandHandler : IRequestHandler<AddAnswerOptionCommand, AnswerOption>
    {
        private readonly IGenericRepository<AnswerOption> _answerRepo;

        public AddAnswerOptionCommandHandler(IGenericRepository<AnswerOption> answerRepo)
        {
            _answerRepo = answerRepo;
        }

        public async Task<AnswerOption> Handle(AddAnswerOptionCommand request, CancellationToken cancellationToken)
        {
            var opt = request.OptionDto;

            if (string.IsNullOrWhiteSpace(opt.Text) && string.IsNullOrWhiteSpace(opt.ImageUrl))
                throw new ArgumentException("Answer option must have text or image.");

            var answerOption = new AnswerOption
            {
                QuestionId = request.QuestionId,
                Text = opt.Text,
                Order = opt.Order,
                IsCorrect = opt.IsCorrect,
                ImageUrl = opt.ImageUrl ?? string.Empty
            };

            await _answerRepo.AddAsync(answerOption);
            await _answerRepo.SaveChangesAsync(cancellationToken);

            return answerOption;
        }
    }

}
