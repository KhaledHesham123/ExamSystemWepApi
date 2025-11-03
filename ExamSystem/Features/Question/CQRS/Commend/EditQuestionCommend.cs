using ExamSystem.Features.Question.CQRS.Queries;
using ExamSystem.Features.Question.Dtos;
using ExamSystem.Features.Quiz.Model;
using ExamSystem.Shared.SharedInterfaces;
using MediatR;
using QuestionEntity = ExamSystem.Features.Quiz.Model.Question; // <- صححنا المسار

namespace ExamSystem.Features.Question.CQRS.Commend
{
    public record EditQuestionCommend(EditQuestionDto EditQuestionDto):IRequest<QuestionToReturnDto>;

    public class EditQuestionCommendHandler:IRequestHandler<EditQuestionCommend,QuestionToReturnDto>
    {
        private readonly IGenericRepository<QuestionEntity> questionRepo;
        private readonly IMediator _mediator;

        public EditQuestionCommendHandler(IGenericRepository<QuestionEntity> QuestionRepo,IMediator mediator)
        {
            questionRepo = QuestionRepo;
            this._mediator = mediator;
        }
        public async Task<QuestionToReturnDto> Handle(EditQuestionCommend request, CancellationToken cancellationToken)
        {
            var Question= await _mediator.Send(new GetQuistionByid(request.EditQuestionDto.Id));
            if (Question == null)
            {
                throw new Exception("Question not found");
            }

            Question.Text = string.IsNullOrEmpty(request.EditQuestionDto.Text) ? Question.Text : request.EditQuestionDto.Text;


            Question.Points = request.EditQuestionDto.Points != 0?request.EditQuestionDto.Points:Question.Points;

            Question.Type = request.EditQuestionDto.Type != 0?request.EditQuestionDto.Type:Question.Type;

            Question.QuizId = request.EditQuestionDto.QuizId != Guid.Empty? request.EditQuestionDto.QuizId:Question.QuizId;

            var AnserOption = await _mediator.Send(new UpdateAnswerOptionsCommend(Question,request.EditQuestionDto.AnswerOptions));

            await questionRepo.UpdateAsync(Question);
            await questionRepo.SaveChangesAsync();

            var mappedQuestion = new QuestionToReturnDto()
            {
                Id = Question.Id,
                Points = Question.Points,
                Text = Question.Text,
                Type = Question.Type.ToString(),
                AnswerOptions = AnserOption
            };

           
            return mappedQuestion;



        }
    }



}
