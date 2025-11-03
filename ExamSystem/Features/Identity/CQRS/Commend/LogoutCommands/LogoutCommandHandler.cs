using ExamSystem.Features.Identity.Model;
using MediatR;
using Microsoft.Extensions.Caching.Memory;

namespace ExamSystem.Features.Identity.CQRS.commend.LogoutCommands
{
    public class LogoutCommandHandler : IRequestHandler<LogoutCommand, Result>
    {
        private readonly IMemoryCache _memoryCache;
        private readonly ILogger<LogoutCommandHandler> _logger;

        public LogoutCommandHandler(
            IMemoryCache memoryCache,
            ILogger<LogoutCommandHandler> logger)
        {
            _memoryCache = memoryCache;
            _logger = logger;
        }

        public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            try
            {
             
                var cacheKey = $"blacklisted_token_{request.Token}";
                var tokenExpiry = DateTime.UtcNow.AddHours(24);

                _memoryCache.Set(cacheKey, true, tokenExpiry);

                _logger.LogInformation("User {UserId} logged out successfully", request.UserId);
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during logout for user {UserId}", request.UserId);
                return Result.Failure("An error occurred during logout");
            }
        }
    }
}
