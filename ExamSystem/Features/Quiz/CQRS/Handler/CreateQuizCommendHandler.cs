using ExamSystem.Features.Quiz.CQRS.Commands;
using ExamSystem.Features.Quiz.DTOS.Quiz;
using ExamSystem.Shared;
using ExamSystem.Shared.SharedInterfaces;
using MediatR;

namespace ExamSystem.Features.Quiz.CQRS.Handler
{
    public class CreateQuizCommendHandler(IGenericRepository<Model.Quiz> genericRepository) : IRequestHandler<CreateQuizCommand, RetrunCreateQuizDto>
    {
        public async Task<RetrunCreateQuizDto> Handle(CreateQuizCommand request, CancellationToken cancellationToken)
        {

           await genericRepository.AddAsync(new Model.Quiz
            {
                Id = Guid.NewGuid(),
                Title = request.quizDto.Title,
                Description = request.quizDto.Description,
                DiplomaId = request.quizDto.DiplomaId,
                DurationInMinutes = request.quizDto.DurationInMinutes,
                IconUrl =await UploadIconHelper.UploadIconAsync(request.quizDto.IconUrl),
                Instructions = request.quizDto.Instructions,
                Order = request.quizDto.Order,
                PassScore = request.quizDto.PassScore,
                TotalQuestion = request.quizDto.TotalQuestion,

            });

         var result=   await genericRepository.SaveChangesAsync(cancellationToken);
            if(result==0)
                throw new Exception("Failed to create quiz");
            return new RetrunCreateQuizDto
            {
                Title = request.quizDto.Title,
                Description = request.quizDto.Description,
                DurationInMinutes = request.quizDto.DurationInMinutes,
                IconUrl = await UploadIconHelper.UploadIconAsync(request.quizDto.IconUrl),
                Instructions = request.quizDto.Instructions,
                Order = request.quizDto.Order,
                PassScore = request.quizDto.PassScore,
                TotalQuestion = request.quizDto.TotalQuestion,
                 
            };

        }
    }
}
