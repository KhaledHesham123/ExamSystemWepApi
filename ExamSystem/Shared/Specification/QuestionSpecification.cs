using ExamSystem.Features.Quiz.Model;

namespace ExamSystem.Shared.Specification
{
    public class QuestionSpecification:BaseSpecifications<Question>
    {
        public QuestionSpecification(Guid id):base(x=>x.Id==id)
        {
            addIncludes();
        }

        public void addIncludes()
        {
            _includes.Add(x => x.AnswerOptions);
            _includes.Add(x => x.StudentAnswers);
        }
    }
}
