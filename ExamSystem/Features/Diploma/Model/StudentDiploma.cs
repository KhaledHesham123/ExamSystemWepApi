using ExamSystem.Features.Identity.Model;

namespace ExamSystem.Features.Diploma.Model
{
    public class StudentDiploma
    {
        public Guid StudentId { get; set; }
        public Guid DiplomaId { get; set; }

        public Student Student { get; set; } = null!;
        public Diploma Diploma { get; set; } = null!;
    }
}
