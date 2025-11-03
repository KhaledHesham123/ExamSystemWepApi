using Microsoft.AspNetCore.Identity;

namespace ExamSystem.Features.Identity.Model
{
    public class ApplicationUser:IdentityUser<Guid>
    {
        public string FirstName { get; set; } = string.Empty;
        public string? Image { get; set; } 
        public string LastName { get; set; }= string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
