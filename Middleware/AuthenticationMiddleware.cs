using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace UserManagementAPI.Middleware
{
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _expectedToken;
        private readonly ILogger<AuthenticationMiddleware> _logger;

        public AuthenticationMiddleware(RequestDelegate next, IConfiguration config, ILogger<AuthenticationMiddleware> logger)
        {
            _next = next;
            _expectedToken = config["Auth:BearerToken"] ?? "mysecrettoken";
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Allow GET requests without a token (optional)
            if (HttpMethods.IsGet(context.Request.Method))
            {
                await _next(context);
                return;
            }

            if (!context.Request.Headers.TryGetValue("Authorization", out var authHeader))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { error = "Unauthorized: missing Authorization header." });
                return;
            }

            var value = authHeader.ToString();
            var parts = value.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            var isBearer = parts.Length == 2 && parts[0].Equals("Bearer", StringComparison.OrdinalIgnoreCase);
            var token = isBearer ? parts[1].Trim('"').Trim() : string.Empty;

            // Log what we received vs expected
            _logger.LogInformation("Authorization header raw: {auth}", value);
            _logger.LogInformation("Extracted token: {token}", token);
            _logger.LogInformation("Expected token: {expected}", _expectedToken);

            if (!isBearer || !string.Equals(token, _expectedToken, StringComparison.Ordinal))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { error = "Unauthorized: invalid token." });
                return;
            }

            await _next(context);
        }
    }

    public static class AuthenticationMiddlewareExtensions
    {
        public static IApplicationBuilder UseTokenAuthentication(this IApplicationBuilder app)
        {
            return app.UseMiddleware<AuthenticationMiddleware>();
        }
    }
}