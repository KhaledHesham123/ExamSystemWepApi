using System.ComponentModel.DataAnnotations;

namespace ExamSystem.Features.Identity.Dtos
{
    public class EditProfileDto
    {
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public IFormFile? ImageUrl { get; set; }
        public string? PhoneNumber { get; set; } = null!;
     
       
    }
}