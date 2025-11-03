using ExamSystem.Features.Diploma.Model;

namespace ExamSystem.Shared.Specification
{
    public class DiplomaSpecification: BaseSpecifications<Diploma>
    {
        public DiplomaSpecification(Guid diplomaId) : base(d => d.Id == diplomaId)
        {
            
        }

        public DiplomaSpecification()
        {
            _includes.Add(d => d.studentDiplomas);
            _includes.Add(d => d.Quizzes);
        }


    }
}
