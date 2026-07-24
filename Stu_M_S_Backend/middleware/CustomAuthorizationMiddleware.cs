
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json;

namespace Authentication.Middleware
{
    public class CustomAuthorizationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        private readonly ILogger<CustomAuthorizationMiddleware> _logger;

        public CustomAuthorizationMiddleware(
            RequestDelegate next,
            IConfiguration configuration,
            ILogger<CustomAuthorizationMiddleware> logger)
        {
            _next = next;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // ✅ Handle preflight requests (OPTIONS)
            if (context.Request.Method == "OPTIONS")
            {
                context.Response.StatusCode = 200;
                await context.Response.WriteAsync(string.Empty);
                return;
            }

            // ============================================
            // SKIP AUTHENTICATION FOR SPECIFIC PATHS
            // ============================================

            // Skip for Swagger
            if (context.Request.Path.StartsWithSegments("/swagger") ||
                context.Request.Path.StartsWithSegments("/swagger-ui") ||
                context.Request.Path.StartsWithSegments("/swagger/v1/swagger.json"))
            {
                await _next(context);
                return;
            }

            // Skip for Login and Register
            if (context.Request.Path.StartsWithSegments("/api/auth/login") ||
                context.Request.Path.StartsWithSegments("/api/auth/register"))
            {
                await _next(context);
                return;
            }

            // ✅ Skip non-API paths
            if (!context.Request.Path.StartsWithSegments("/api"))
            {
                await _next(context);
                return;
            }

            // ============================================
            // CHECK FOR TOKEN
            // ============================================

            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();

            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                _logger.LogWarning($"Unauthenticated request to {context.Request.Path}");

                context.Response.StatusCode = 401;
                context.Response.ContentType = "application/json";

                var response = new
                {
                    success = false,
                    statusCode = 401,
                    message = "🔒 Authentication required. Please provide a valid JWT token.",
                    timestamp = DateTime.UtcNow,
                    path = context.Request.Path.Value
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
                return;
            }

            var token = authHeader.Substring("Bearer ".Length).Trim();

            // ============================================
            // VALIDATE TOKEN
            // ============================================

            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(
                    _configuration.GetValue<string>("AppSettings:Token")!);

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _configuration["AppSettings:Issuer"],
                    ValidAudience = _configuration["AppSettings:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero
                };

                var principal = tokenHandler.ValidateToken(token, validationParameters, out _);
                context.User = principal;

                // Check roles
                var endpoint = context.GetEndpoint();
                if (endpoint != null)
                {
                    var authorizeAttribute = endpoint.Metadata
                        .GetMetadata<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>();

                    if (authorizeAttribute != null && !string.IsNullOrEmpty(authorizeAttribute.Roles))
                    {
                        var requiredRoles = authorizeAttribute.Roles.Split(',')
                            .Select(r => r.Trim());

                        var userRoles = principal.Claims
                            .Where(c => c.Type == ClaimTypes.Role)
                            .Select(c => c.Value);

                        bool hasRequiredRole = requiredRoles.Any(r => userRoles.Contains(r));

                        if (!hasRequiredRole)
                        {
                            context.Response.StatusCode = 403;
                            context.Response.ContentType = "application/json";

                            var response = new
                            {
                                success = false,
                                statusCode = 403,
                                message = $"⛔ Access denied. Required roles: {authorizeAttribute.Roles}",
                                timestamp = DateTime.UtcNow,
                                path = context.Request.Path.Value
                            };

                            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
                            return;
                        }
                    }
                }

                await _next(context);
            }
            catch (SecurityTokenExpiredException)
            {
                context.Response.StatusCode = 401;
                context.Response.ContentType = "application/json";

                var response = new
                {
                    success = false,
                    statusCode = 401,
                    message = "⏰ Your session has expired. Please login again.",
                    timestamp = DateTime.UtcNow,
                    path = context.Request.Path.Value
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Token validation failed for {context.Request.Path}");

                context.Response.StatusCode = 401;
                context.Response.ContentType = "application/json";

                var response = new
                {
                    success = false,
                    statusCode = 401,
                    message = "❌ Invalid token. Please provide a valid JWT token.",
                    error = ex.Message,
                    timestamp = DateTime.UtcNow,
                    path = context.Request.Path.Value
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        }
    }
}