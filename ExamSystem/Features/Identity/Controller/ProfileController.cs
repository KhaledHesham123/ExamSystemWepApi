using ExamSystem.Features.Identity.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExamSystem.Features.Identity.Controller
{
    [ApiController]
    [Route("[controller]")]
    public class ProfileController(IEditProfileOrchestrators editProfile ,IMediator mediator):ControllerBase
    {
        [HttpPut("EditProfile")]
        [Authorize]
        public async Task<IActionResult> EditProfile([FromForm] Dtos.EditProfileDto command)
        {
            var Id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid.TryParse(Id, out Guid userId);
            var result = await editProfile.EditProfileAsync(command, userId);
            return Ok(result);
        }

        [HttpGet("GetProfile")]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {
            var Id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid.TryParse(Id, out Guid userId);
            var result = await mediator.Send(new CQRS.Queries.GetProfileQuery(userId));
            return Ok(result);
        }
    }
}
