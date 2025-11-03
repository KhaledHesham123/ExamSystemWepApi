using ExamSystem.Shared.SharedInterfaces;
using ExamSystem.Shared.Specification;
using MediatR;
using QuestionEntity = ExamSystem.Features.Quiz.Model.Question; // <- صححنا المسار

namespace ExamSystem.Features.Question.CQRS.Commend
{
    public record DeleteQuestionCommend(ExamSystem.Features.Quiz.Model.Question question) :IRequest<bool>;

    public class DeleteQuestionCommendHandler : IRequestHandler<DeleteQuestionCommend, bool>
    {
        private readonly IGenericRepository<QuestionEntity> QuestioRepository;

        public DeleteQuestionCommendHandler(IGenericRepository<QuestionEntity> genericRepository)
        {
            this.QuestioRepository = genericRepository;
        }
        public async Task<bool> Handle(DeleteQuestionCommend request, CancellationToken cancellationToken)
        {
            

            if (request.question==null)
            {
                return false;
            }

            request.question.IsDeleted = true; // <- تعيين علامة الحذف الناعم
            var result = await QuestioRepository.SaveChangesAsync(cancellationToken); // <- حفظ التغييرات

            return result > 0;

        }
    }



}
