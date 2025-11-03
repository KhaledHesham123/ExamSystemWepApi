using ExamSystem.Features.Quiz.Model;
using ExamSystem.Shared.SharedInterfaces;
using MediatR;


namespace ExamSystem.Features.Question.CQRS.Commend
{
    public record DeleteAnswersCommend(ExamSystem.Features.Quiz.Model.Question question):IRequest<bool>;

    public class DeleteAnswersCommendHandler : IRequestHandler<DeleteAnswersCommend, bool>
    {
        private readonly IGenericRepository<StudentAnswer> studentAnswerRepo;
        private readonly IGenericRepository<AnswerOption> answerOptionRepo;

        public DeleteAnswersCommendHandler(IGenericRepository<StudentAnswer> StudentAnswerRepo ,IGenericRepository<AnswerOption> AnswerOptionRepo)
        {
            studentAnswerRepo = StudentAnswerRepo;
            answerOptionRepo = AnswerOptionRepo;
        }
        public async Task<bool> Handle(DeleteAnswersCommend request, CancellationToken cancellationToken)
        {
            var question = request.question; // الحرف الأول صغير زي ما في التعريف

            if (question.StudentAnswers.Any())
                foreach (var sa in question.StudentAnswers)
                {
                    
                    sa.IsDeleted = true; // تعيين علامة الحذف الناعم
                }

            if (question.AnswerOptions.Any())
            {
                foreach (var item in question.AnswerOptions)
                {
                   item.IsDeleted = true; // تعيين علامة الحذف الناعم
                }
            }

            var result1 = await studentAnswerRepo.SaveChangesAsync(cancellationToken); // حفظ التغييرات
            var result2 = await answerOptionRepo.SaveChangesAsync(cancellationToken); // حفظ التغييرات

            return (result1 + result2) > 0;


        }
    }
}
