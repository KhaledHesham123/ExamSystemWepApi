using ExamSystem.Features.Identity.CQRS.Commend;
using ExamSystem.Features.Identity.Dtos;
using ExamSystem.Features.Identity.Infrastructure;
using ExamSystem.Features.Identity.Model;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ExamSystem.Features.Identity.CQRS.Orchestrators
{
    public class EditProfileOrchestrators(UserManager<ApplicationUser> userManager ,IMediator mediator):IEditProfileOrchestrators
    {
      public async Task<bool> EditProfileAsync(EditProfileDto command,Guid Id)
        {
            var user = await userManager.FindByIdAsync(Id.ToString());
            if (user == null)
                throw new Exception("Not found User");
            user.FirstName = command.FirstName;
            user.LastName = command.LastName;
            user.PhoneNumber = command.PhoneNumber;
            if (command.ImageUrl != null)
            {
                
                var imagePath = await mediator.Send(new UploadImageCommend(Id, command.ImageUrl));
                user.Image = imagePath;


            }
            var result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
                throw new Exception("Failed to update profile");
          
            return true;
        }

    }
}
