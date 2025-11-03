using ExamSystem.Features.Identity.CQRS.Commend;
using ExamSystem.Features.Identity.Model;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ExamSystem.Features.Identity.CQRS.Handler
{
    public class UploadImageCommandHandler(UserManager<ApplicationUser> userManager,IWebHostEnvironment webHostEnvironment) : IRequestHandler<UploadImageCommend, string>
    {
        private readonly UserManager<ApplicationUser> _UserManager = userManager;
        private readonly IWebHostEnvironment _env = webHostEnvironment;

        public async Task<string> Handle(UploadImageCommend request, CancellationToken cancellationToken)
        {
        var user=  await _UserManager.FindByIdAsync(request.id.ToString());
            if(user==null) 
            throw new Exception("User Not Found");


            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Image");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(request.File.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await request.File.CopyToAsync(stream, cancellationToken);

            user.Image = $"/uploads/users/{fileName}";
            await _UserManager.UpdateAsync(user);

            return $"/uploads/users/{fileName}";


        }
    }
}
