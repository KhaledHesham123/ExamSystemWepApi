using ExamSystem.Features.Question.Dtos;
using ExamSystem.Shared.SharedInterfaces;
using MediatR;
using QuestionEntity = ExamSystem.Features.Quiz.Model.Question; // <- صححنا المسار

namespace ExamSystem.Features.Question.CQRS.Commend
{
    public record AddQuistionCommend(AddQuistionDto AddQuistionDto) :IRequest<QuestionEntity>;

    public class AddQuistionCommendHandler : IRequestHandler<AddQuistionCommend, QuestionEntity>
    {
        private readonly IGenericRepository<QuestionEntity> quistionRepo;

        public AddQuistionCommendHandler(IGenericRepository<QuestionEntity> QuistionRepo)
        {
            quistionRepo = QuistionRepo;
        }
        public async Task<QuestionEntity> Handle(AddQuistionCommend request, CancellationToken cancellationToken)
        {
            var dto = request.AddQuistionDto;

            if (string.IsNullOrWhiteSpace(dto.Text) || dto.Text.Length < 3 || dto.Text.Length > 20)
                throw new ArgumentException("Title must be between 3 and 20 alphabetic characters.");

            if (dto.Type == 0)
                throw new ArgumentException("Question type must be selected.");
            if(dto.Points <= 0)
                throw new ArgumentException("Points must be greater than zero.");
            if (dto.AnswerOptions == null || !dto.AnswerOptions.Any(x=>x.IsCorrect))
                if (dto.Type == 0)
                    throw new ArgumentException("Question type must be selected.");

            // 1️⃣ إنشاء السؤال
            var question = new QuestionEntity
            {
                Text = dto.Text,
                Points = dto.Points,
                Type = dto.Type,
                QuizId = dto.QuizId
            };

            await quistionRepo.AddAsync(question);
            await quistionRepo.SaveChangesAsync(cancellationToken);

            return question;
        }
    }


}
