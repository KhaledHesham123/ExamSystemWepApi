using ExamSystem.Features.Quiz.CQRS.Commands;
using ExamSystem.Features.Quiz.DTOS.Quiz;
using ExamSystem.Features.Quiz.Model;
using ExamSystem.Shared;
using ExamSystem.Shared.SharedInterfaces;
using MediatR;

namespace ExamSystem.Features.Quiz.CQRS.Handler
{
    public class EditQuizCommandHandler(IGenericRepository<Model.Quiz> genericRepository) : IRequestHandler<EditQuizCommand, RetrunCreateQuizDto>
    {
        public async Task<RetrunCreateQuizDto> Handle(EditQuizCommand request, CancellationToken cancellationToken)
        {
     var Quiz= await  genericRepository.GetByIdAsync(request.Id);
            if(Quiz==null)
            throw new NotFoundException($"No Quiz found with Id {request.Id}");
            Quiz.Title=request.editQuiz.Title;
            Quiz.Description=request.editQuiz.Description;
            Quiz.DurationInMinutes=request.editQuiz.DurationInMinutes;
            Quiz.TotalQuestion=request.editQuiz.TotalQuestion;
            Quiz.PassScore=request.editQuiz.PassScore;
            Quiz.Instructions=request.editQuiz.Instructions;
            Quiz.Order=request.editQuiz.Order;
            if (request.editQuiz.DiplomaId.HasValue)
            {
                Quiz.DiplomaId = request.editQuiz.DiplomaId.Value;
            }
            if (request.editQuiz.IconUrl != null)
            {
                
                if (!string.IsNullOrEmpty(Quiz.IconUrl))
                {
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", Quiz.IconUrl.TrimStart('/'));
                    if (File.Exists(oldPath))
                        File.Delete(oldPath);
                }

              
                Quiz.IconUrl = await UploadIconHelper.UploadIconAsync(request.editQuiz.IconUrl);
            }
          await genericRepository.UpdateAsync(Quiz);
            var Result =await genericRepository.SaveChangesAsync(cancellationToken);
            if(Result>0)
            {
                return new RetrunCreateQuizDto
                {
                    Title = Quiz.Title,
                    Description = Quiz.Description,
                    DurationInMinutes = Quiz.DurationInMinutes,
                    TotalQuestion = Quiz.TotalQuestion,
                    PassScore = Quiz.PassScore,
                    IconUrl = Quiz.IconUrl,
                    Instructions = Quiz.Instructions,
                    Order = Quiz.Order
                };
            }
            throw new Exception("Failed to update the Quiz");

        }
    }
}
