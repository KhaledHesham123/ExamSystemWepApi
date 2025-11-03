using ExamSystem.Features.Diploma.Model;
using ExamSystem.Features.Quiz.Model;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Shared.Specification
{
    public class QuizSpecification:BaseSpecifications<Quiz>
    {
        public QuizSpecification(string category) : base(q => q.Diploma.Name == category)
        {
            addIncluds();
        }
        public QuizSpecification()
        {
            addIncluds();
        }
        private void addIncluds() 
        {
            _includes.Add(x => x.Diploma);
            _includes.Add(x => x.QuizAttempts);
            _includes.Add(x => x.Questions);
        }


    }
}
