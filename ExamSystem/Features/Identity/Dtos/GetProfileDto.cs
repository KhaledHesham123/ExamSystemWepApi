using System.ComponentModel.DataAnnotations;

namespace ExamSystem.Features.Identity.Dtos
{
    public record GetProfileDto
    {
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string? ImageUrl { get; set; }
        public string? PhoneNumber { get; set; } = null!;
      
    }
}
