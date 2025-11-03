using System.ComponentModel.DataAnnotations;

namespace ExamSystem.Features.Diploma.Dtos
{
    public class DiplomaCreateDto
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(20, MinimumLength = 3)]
        public string Name { get; set; }

        [Required]
        public IFormFile IconFile { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
