using ExamSystem.Features.Quiz.Model;

namespace ExamSystem.Shared.Specification
{
    public class AnswerOptionSpecification:BaseSpecifications<AnswerOption>
    {
        public AnswerOptionSpecification(Guid questionId) :base(x => x.QuestionId == questionId)
        {
            
        }

    }
}
