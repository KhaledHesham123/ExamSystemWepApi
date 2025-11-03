
using ExamSystem.Data.Context;
using ExamSystem.Features.Diploma.Infrastructure;
using ExamSystem.Features.Diploma.Repository;
using ExamSystem.Features.Identity.CQRS.commend.ForgotPasswordCommands;
using ExamSystem.Features.Identity.CQRS.commend.LoginCommands;
using ExamSystem.Features.Identity.CQRS.commend.LogoutCommands;
using ExamSystem.Features.Identity.CQRS.commend.RegisterCommands;
using ExamSystem.Features.Identity.CQRS.Orchestrators;
using ExamSystem.Features.Identity.CQRS.Services;
using ExamSystem.Features.Identity.Infrastructure;
using ExamSystem.Features.Identity.Model;
using ExamSystem.Features.Question.CQRS.Orchestrators;
using ExamSystem.Features.Question.CQRS.Orchestrators.OrchestratorsContracts;
using ExamSystem.Features.Question.Repositories.AnswerOptionRepositories;
using ExamSystem.Features.Question.Repositories.QuestionRepositories;
using ExamSystem.Features.Question.Repositories.StudentAnswerRepositories;
using ExamSystem.Features.Quiz.CQRS.Orchestrators;
using ExamSystem.Features.Quiz.CQRS.Orchestrators.OrchestratorsContracts;
using ExamSystem.Features.Quiz.Repository;
using ExamSystem.Shared;
using ExamSystem.Shared.Services;
using ExamSystem.Shared.SharedInterfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Reflection;
using System.Text;


namespace ExamSystem
{
    public class Program
    {
        public static  async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

         
            builder.Services.AddDbContext<ApplicationDbContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });


            builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
              .AddDefaultTokenProviders();


            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IDiplomaRepository, DiplomaRepository>();
            builder.Services.AddScoped<IAnswerOptionRepository, AnswerOptionRepository>();
            builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();
            builder.Services.AddScoped<IStudentAnswerRepository, StudentAnswerRepository>();
            builder.Services.AddScoped<IQuizRepository, QuizRepository>();

            builder.Services.AddScoped<IFileStorageService, FileStorageService>();

            builder.Services.AddScoped<IGetSystemReportOrchestrator,GetSystemReportOrchestrator>();
            builder.Services.AddScoped<IDeleteQuestionOrchestrator, DeleteQuestionOrchestrator>();
            
            builder.Services.AddScoped<IEditProfileOrchestrators, EditProfileOrchestrators>();

            builder.Services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly());
            });

            // Services
            builder.Services.AddControllers();
            builder.Services.AddMemoryCache();


            builder.Services.AddScoped<LoginCommandHandler>();
            builder.Services.AddScoped<RegisterCommandHandler>();
            builder.Services.AddScoped<ForgotPasswordCommandHandler>();
            builder.Services.AddScoped<ResetPasswordCommandHandler>();
            builder.Services.AddScoped<LogoutCommandHandler>();
            builder.Services.AddScoped<IEmailService, EmailService>();

            var jwtSettings = builder.Configuration.GetSection("Jwt");
            var key = Encoding.UTF8.GetBytes(jwtSettings["Secret"]!);

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidAudience = jwtSettings["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero
                };
            });



            builder.Services.AddScoped<IValidator<LoginCommand>, LoginCommandValidator>();
            builder.Services.AddScoped<IValidator<RegisterCommand>, RegisterCommandValidator>();
            builder.Services.AddScoped<IValidator<ResetPasswordCommand>, ResetPasswordCommandValidator>();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            app.UseMiddleware<ExceptionHandlingMiddleware>();

            app.UseStaticFiles();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(option => option.SwaggerEndpoint("/openapi/v1.json", "v1"));
            }

            app.UseHttpsRedirection();


            using var scope = app.Services.CreateScope();
            var service = scope.ServiceProvider;
            var _dbcontext = service.GetRequiredService<ApplicationDbContext>();


            try
            {
                _dbcontext.Database.Migrate();


            }
            catch (Exception ex)
            {

                var logger = service.GetRequiredService<ILogger<Program>>();
                logger.LogError(ex, "An Error Occurred During Apply the Migration");
            }

            app.UseAuthentication();

            app.UseAuthorization();


            app.MapControllers();
            await RoleSeeder.SeedRolesAsync(app.Services);

            app.Run();
        }
    }
}
