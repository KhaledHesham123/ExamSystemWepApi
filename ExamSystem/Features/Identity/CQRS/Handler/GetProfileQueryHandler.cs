using ExamSystem.Features.Identity.CQRS.Queries;
using ExamSystem.Features.Identity.Dtos;
using ExamSystem.Features.Identity.Model;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ExamSystem.Features.Identity.CQRS.Handler
{
    public class GetProfileQueryHandler(UserManager<ApplicationUser> userManager) : IRequestHandler<GetProfileQuery, GetProfileDto>
    {
        private readonly UserManager<ApplicationUser> _UserManager = userManager;

        public async Task<GetProfileDto> Handle(GetProfileQuery request, CancellationToken cancellationToken)
        {
         var user=  await _UserManager.FindByIdAsync(request.Id.ToString());
            if (user == null)
                throw new Exception("Not found User");

            return new GetProfileDto()
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                ImageUrl = user.Image,
                PhoneNumber = user.PhoneNumber,
                

            };

        }
    }
}
