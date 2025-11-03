using ExamSystem.Features.Question.Dtos;
using ExamSystem.Features.Quiz.Model;
using ExamSystem.Shared.SharedInterfaces;
using ExamSystem.Shared.Specification;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QuestionEntity = ExamSystem.Features.Quiz.Model.Question; // <- صححنا المسار

namespace ExamSystem.Features.Question.CQRS.Commend
{
    public record UpdateAnswerOptionsCommend(QuestionEntity Question, IEnumerable<AnswerOptionDto> AnswerOptions)
     : IRequest<IEnumerable<AnswerOptionDto>>;
    public class UpdateAnswerOptionsCommendHandler : IRequestHandler<UpdateAnswerOptionsCommend, IEnumerable<AnswerOptionDto>>
    {
        private readonly IGenericRepository<AnswerOption> _answerOptionRepo;

        public UpdateAnswerOptionsCommendHandler(IGenericRepository<AnswerOption> AnswerOptionRepo)
        {
            _answerOptionRepo = AnswerOptionRepo;
        }
        public async Task<IEnumerable<AnswerOptionDto>> Handle(UpdateAnswerOptionsCommend request, CancellationToken cancellationToken)
        {
            var question = request.Question;

            if (question == null)
                throw new Exception("Question not provided");

            var existingOptions = await _answerOptionRepo
               .GetAll()
               .Where(x => x.QuestionId == question.Id)
               .ToListAsync(cancellationToken);


            var existingDict = existingOptions.ToDictionary(x=>x.Id, x=>x); // Create a dictionary for quick lookup
            // key = id && value = AnswerOption

            foreach (var optionDto in request.AnswerOptions)
            {
               existingDict.TryGetValue(optionDto.Id, out var existing);

                if (existing != null)
                {
                    // Update existing option
                    existing.Text = optionDto.Text ?? existing.Text;
                    existing.IsCorrect = optionDto.IsCorrect;
                    existing.ImageUrl= optionDto.ImageUrl?? existing.ImageUrl;
                    await _answerOptionRepo.UpdateAsync(existing);
                }
                else
                {
                    // Add new option
                    var newOption = new AnswerOption
                    {
                        Id = Guid.NewGuid(),
                        Text = optionDto.Text,
                        IsCorrect = optionDto.IsCorrect,
                        QuestionId = question.Id
                    };
                    await _answerOptionRepo.AddAsync(newOption);
                }
            }
            await _answerOptionRepo.SaveChangesAsync();

            return request.AnswerOptions;


        }
    }
}
