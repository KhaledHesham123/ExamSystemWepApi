using System.ComponentModel.DataAnnotations;
using ExamSystem.Features.Identity.Model;
using ExamSystem.Features.Quiz.Model;
using ExamSystem.Shared;
//using ExamSystem.Features.Quiz;

namespace ExamSystem.Features.Diploma.Model
{
    public class Diploma:BaseEntity
    {
        [Required]
        [StringLength(20, MinimumLength = 3)]
        public string Name{ get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Guid CreatedByAdminId { get; set; }

        [Required]
        public string IconUrl { get; set; } = string.Empty;
        public Admin? CreatedByAdmin { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
       public ICollection<StudentDiploma> studentDiplomas { get; set; }=new HashSet<StudentDiploma>();
        public ICollection<ExamSystem.Features.Quiz.Model.Quiz> Quizzes { get; set; } = new HashSet<ExamSystem.Features.Quiz.Model.Quiz>();

    }
}
