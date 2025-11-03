using ExamSystem.Features.Identity.CQRS.commend.LoginCommands;
using ExamSystem.Features.Identity.Dtos;
using ExamSystem.Features.Identity.Model;
using ExamSystem.Shared.SharedInterfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ExamSystem.Features.Identity.CQRS.Services
{
    internal sealed class LoginCommandHandler : IRequestHandler<LoginCommand, Result<LoginResponse>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IGenericRepository<Student> _studentRepo;
        private readonly IGenericRepository<Admin> _adminRepo;
        public LoginCommandHandler(UserManager<ApplicationUser> userManager,
            IConfiguration configuration,
             IGenericRepository<Student> studentRepo,
           IGenericRepository<Admin> adminRepo)
        {
            _userManager = userManager;
            _configuration = configuration;
            _studentRepo = studentRepo;
            _adminRepo = adminRepo;

        }

        public async Task<Result<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
                return (Result<LoginResponse>)Result<LoginResponse>.Failure("Invalid credentials");

            var roles = await _userManager.GetRolesAsync(user);
            string userType = "User";
            var isStudent = await _studentRepo.GetAll().AnyAsync(s => s.Id == user.Id);
            var isAdmin = await _adminRepo.GetAll().AnyAsync(a => a.Id == user.Id);

            if (isStudent) userType = "Student";
            else if (isAdmin) userType = "Admin";

            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim(ClaimTypes.Name, user.UserName!),
            new Claim("FirstName", user.FirstName),
            new Claim("LastName", user.LastName),
            new Claim("UserType", userType)
        };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Secret"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenExpiry = request.RememberMe ?
                DateTime.Now.AddDays(30) :
                DateTime.Now.AddHours(2);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: tokenExpiry,
                signingCredentials: creds);

            return Result<LoginResponse>.Success(new LoginResponse
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                UserId = user.Id,
                Email = user.Email!,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Roles = roles.ToList(),
                UserType = userType,
                TokenExpiry = tokenExpiry
            });
        }
    }
}

