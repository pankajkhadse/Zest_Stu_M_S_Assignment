//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;
//using Microsoft.IdentityModel.Tokens;
//using System.Text.Json;

//namespace Authentication.Middleware
//{
//    public class CustomAuthorizationMiddleware
//    {
//        private readonly RequestDelegate _next;
//        private readonly IConfiguration _configuration;
//        private readonly ILogger<CustomAuthorizationMiddleware> _logger;

//        public CustomAuthorizationMiddleware(
//            RequestDelegate next,
//            IConfiguration configuration,
//            ILogger<CustomAuthorizationMiddleware> logger)
//        {
//            _next = next;
//            _configuration = configuration;
//            _logger = logger;
//        }

//        public async Task InvokeAsync(HttpContext context)
//        {
//            // ============================================
//            // STEP 1: Skip authentication for specific paths
//            // ============================================

//            // Skip for Swagger
//            if (context.Request.Path.StartsWithSegments("/swagger"))
//            {
//                await _next(context);
//                return;
//            }

//            // Skip for Login and Register
//            if (context.Request.Path.StartsWithSegments("/api/auth/login") ||
//                context.Request.Path.StartsWithSegments("/api/auth/register"))
//            {
//                await _next(context);
//                return;
//            }

//            // ============================================
//            // STEP 2: Check if token exists
//            // ============================================

//            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();

//            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
//            {
//                _logger.LogWarning($"Unauthenticated request to {context.Request.Path}");

//                context.Response.StatusCode = 401;
//                context.Response.ContentType = "application/json";

//                var response = new
//                {
//                    success = false,
//                    statusCode = 401,
//                    message = "🔒 Authentication required. Please provide a valid JWT token.",
//                    timestamp = DateTime.UtcNow,
//                    path = context.Request.Path
//                };

//                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
//                return;
//            }

//            var token = authHeader.Substring("Bearer ".Length).Trim();

//            // ============================================
//            // STEP 3: Validate the token
//            // ============================================

//            try
//            {
//                var tokenHandler = new JwtSecurityTokenHandler();
//                var key = Encoding.UTF8.GetBytes(
//                    _configuration.GetValue<string>("AppSettings:Token")!);

//                var validationParameters = new TokenValidationParameters
//                {
//                    ValidateIssuer = true,
//                    ValidateAudience = true,
//                    ValidateLifetime = true,
//                    ValidateIssuerSigningKey = true,
//                    ValidIssuer = _configuration["AppSettings:Issuer"],
//                    ValidAudience = _configuration["AppSettings:Audience"],
//                    IssuerSigningKey = new SymmetricSecurityKey(key),
//                    ClockSkew = TimeSpan.Zero // No grace period
//                };

//                // Validate the token
//                var principal = tokenHandler.ValidateToken(token, validationParameters, out _);
//                context.User = principal;

//                // ============================================
//                // STEP 4: Check roles (if required by the endpoint)
//                // ============================================

//                // Get the endpoint that is being accessed
//                var endpoint = context.GetEndpoint();
//                if (endpoint != null)
//                {
//                    // Check if the endpoint has [Authorize(Roles = "...")]
//                    var authorizeAttribute = endpoint.Metadata
//                        .GetMetadata<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>();

//                    if (authorizeAttribute != null && !string.IsNullOrEmpty(authorizeAttribute.Roles))
//                    {
//                        var requiredRoles = authorizeAttribute.Roles.Split(',')
//                            .Select(r => r.Trim());

//                        var userRoles = principal.Claims
//                            .Where(c => c.Type == ClaimTypes.Role)
//                            .Select(c => c.Value);

//                        // Check if user has ANY of the required roles
//                        bool hasRequiredRole = requiredRoles.Any(r => userRoles.Contains(r));

//                        if (!hasRequiredRole)
//                        {
//                            _logger.LogWarning($"User {principal.Identity?.Name} attempted to access {context.Request.Path} but lacks required roles: {authorizeAttribute.Roles}");

//                            context.Response.StatusCode = 403;
//                            context.Response.ContentType = "application/json";

//                            var response = new
//                            {
//                                success = false,
//                                statusCode = 403,
//                                message = $"⛔ Access denied. Required roles: {authorizeAttribute.Roles}. Your role: {string.Join(", ", userRoles)}",
//                                timestamp = DateTime.UtcNow,
//                                path = context.Request.Path
//                            };

//                            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
//                            return;
//                        }
//                    }
//                }

//                // All checks passed - continue to the endpoint
//                await _next(context);
//            }
//            catch (SecurityTokenExpiredException)
//            {
//                _logger.LogWarning($"Expired token used for {context.Request.Path}");

//                context.Response.StatusCode = 401;
//                context.Response.ContentType = "application/json";

//                var response = new
//                {
//                    success = false,
//                    statusCode = 401,
//                    message = "⏰ Your session has expired. Please login again.",
//                    timestamp = DateTime.UtcNow,
//                    path = context.Request.Path
//                };

//                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
//            }
//            catch (SecurityTokenInvalidSignatureException)
//            {
//                context.Response.StatusCode = 401;
//                context.Response.ContentType = "application/json";

//                var response = new
//                {
//                    success = false,
//                    statusCode = 401,
//                    message = "🔑 Invalid token signature. The token has been tampered with.",
//                    timestamp = DateTime.UtcNow,
//                    path = context.Request.Path
//                };

//                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
//            }
//            catch (SecurityTokenInvalidIssuerException)
//            {
//                context.Response.StatusCode = 401;
//                context.Response.ContentType = "application/json";

//                var response = new
//                {
//                    success = false,
//                    statusCode = 401,
//                    message = "🏢 Invalid token issuer. The token was issued by an unknown source.",
//                    timestamp = DateTime.UtcNow,
//                    path = context.Request.Path
//                };

//                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
//            }
//            catch (SecurityTokenInvalidAudienceException)
//            {
//                context.Response.StatusCode = 401;
//                context.Response.ContentType = "application/json";

//                var response = new
//                {
//                    success = false,
//                    statusCode = 401,
//                    message = "🎯 Invalid token audience. This token is not meant for this application.",
//                    timestamp = DateTime.UtcNow,
//                    path = context.Request.Path
//                };

//                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"Token validation failed for {context.Request.Path}");

//                context.Response.StatusCode = 401;
//                context.Response.ContentType = "application/json";

//                var response = new
//                {
//                    success = false,
//                    statusCode = 401,
//                    message = "❌ Invalid token. Please provide a valid JWT token.",
//                    error = ex.Message,
//                    timestamp = DateTime.UtcNow,
//                    path = context.Request.Path
//                };

//                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
//            }
//        }
//    }
//}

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