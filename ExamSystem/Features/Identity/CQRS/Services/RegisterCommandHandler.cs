using ExamSystem.Data.Context;

using ExamSystem.Features.Identity.CQRS.commend.RegisterCommands;
using ExamSystem.Features.Identity.CQRS.Services;
using ExamSystem.Features.Identity.Model;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ExamSystem.Features.Identity.CQRS.Services
{
    internal sealed class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<Guid>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<RegisterCommandHandler> _logger;

        public RegisterCommandHandler(
            UserManager<ApplicationUser> userManager,
            ILogger<RegisterCommandHandler> logger)
        {
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<Result<Guid>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            try
            {

                var existingEmail = await _userManager.FindByEmailAsync(request.Email);
                if (existingEmail != null)
                    return Result.Failure<Guid>("Email already exists");


                var existingUsername = await _userManager.FindByNameAsync(request.UserName);
                if (existingUsername != null)
                    return Result.Failure<Guid>("Username already exists");

                var user = new Student
                {
                    UserName = request.UserName.Trim(),
                    Email = request.Email.Trim().ToLower(),
                    FirstName = request.FirstName.Trim(),
                    LastName = request.LastName.Trim(),
                    PhoneNumber = request.PhoneNumber.Trim(),
                    CreatedAt = DateTime.UtcNow,
                    StudentRole = "Student",
                    TotalQuizzesTaken = 0,
                    OverallScore = 0
                };

                var result = await _userManager.CreateAsync(user, request.Password);

                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToArray();
                    _logger.LogWarning("User registration failed for {Email}. Errors: {Errors}", request.Email, errors);
                    return Result.Failure<Guid>(errors);
                }

                await _userManager.AddToRoleAsync(user, "Student");

                _logger.LogInformation("User registered successfully: {Email} with ID: {UserId}", request.Email, user.Id);
                return Result.Success(user.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during user registration for email: {Email}", request.Email);
                return Result.Failure<Guid>("An error occurred during registration");
            }
        }
    }

}
