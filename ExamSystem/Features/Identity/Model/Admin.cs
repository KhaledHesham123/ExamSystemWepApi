namespace ExamSystem.Features.Identity.Model
{
    public class Admin: ApplicationUser
    {
        public string AdminRole { get; set; } = string.Empty;

    }
}
