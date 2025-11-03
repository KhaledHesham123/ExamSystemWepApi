using ExamSystem.Features.Identity.CQRS.commend.ForgotPasswordCommands;
using ExamSystem.Features.Identity.CQRS.commend.LoginCommands;
using ExamSystem.Features.Identity.CQRS.commend.LogoutCommands;
using ExamSystem.Features.Identity.CQRS.commend.RegisterCommands;
using ExamSystem.Features.Identity.Model;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExamSystem.Features.Identity.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IValidator<LoginCommand> _loginValidator;
        private readonly IValidator<RegisterCommand> _registerValidator;
        private readonly IValidator<ResetPasswordCommand> _resetPasswordValidator;

        public AuthController(
            IMediator mediator,
            IValidator<LoginCommand> loginValidator,
            IValidator<RegisterCommand> registerValidator,
            IValidator<ResetPasswordCommand> resetPasswordValidator)
        {
            _mediator = mediator;
            _loginValidator = loginValidator;
            _registerValidator = registerValidator;
            _resetPasswordValidator = resetPasswordValidator;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginCommand command)
        {
            var validationResult = await _loginValidator.ValidateAsync(command);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result.Failure(validationResult.Errors.Select(e => e.ErrorMessage).ToArray()));
            }

            var result = await _mediator.Send(command);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return Unauthorized(result);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command)
        {
            var validationResult = await _registerValidator.ValidateAsync(command);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result.Failure(validationResult.Errors.Select(e => e.ErrorMessage).ToArray()));
            }

            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
                return BadRequest(result.Errors); 
            return Ok(new
            {
                Message = "Registration successful",
                UserId = result.Value 
            });
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordCommand command)
        {
            var result = await _mediator.Send(command);

            if (result.IsSuccess)
            {
                return Ok(new { Message = "If the email exists, a password reset link has been sent" });
            }

            return BadRequest(result);
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand command)
        {
            var validationResult = await _resetPasswordValidator.ValidateAsync(command);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result.Failure(validationResult.Errors.Select(e => e.ErrorMessage).ToArray()));
            }

            var result = await _mediator.Send(command);

            if (result.IsSuccess)
            {
                return Ok(new { Message = "Password reset successfully" });
            }

            return BadRequest(result);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userId))
            {
                return BadRequest(Result.Failure("Invalid request"));
            }

            var command = new LogoutCommand
            {
                UserId = Guid.Parse(userId),
                Token = token
            };

            var result = await _mediator.Send(command);

            if (result.IsSuccess)
            {
                return Ok(new { Message = "Logged out successfully" });
            }

            return BadRequest(result);
        }
    }
}
