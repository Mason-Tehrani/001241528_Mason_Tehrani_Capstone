
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using System.Threading.RateLimiting;

namespace _001241528_Mason_Tehrani_Capstone.HelperMethods
{
    public static class RateLimiter
    {
        public static IServiceCollection AddCustomRateLimiting(
            this IServiceCollection services)
        {
            // Microsoft documentation:
            // https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit
            // https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit-samples?view=aspnetcore-11.0&viewFallbackFrom=aspnetcore-8.0


            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode =
                    StatusCodes.Status429TooManyRequests;

                // Global rate limiter
                options.GlobalLimiter =
                    PartitionedRateLimiter.Create<HttpContext, string>(context =>
                    {
                        var userId = context.User.FindFirstValue(
                            ClaimTypes.NameIdentifier);

                        var partitionKey = userId != null
                            ? $"user:{userId}"
                            : $"ip:{context.Connection.RemoteIpAddress}";

                        return RateLimitPartition.GetFixedWindowLimiter(
                            partitionKey: partitionKey,
                            factory: _ => new FixedWindowRateLimiterOptions
                            {
                                PermitLimit = 100,
                                Window = TimeSpan.FromMinutes(1),
                                QueueLimit = 0,
                                AutoReplenishment = true
                            });
                    });

                // Login rate limiter
                options.AddPolicy("LoginPolicy", context =>
                    CreatePostOnlyLimiter(
                        context,
                        5,
                        TimeSpan.FromMinutes(1)));

                // Registration rate limiter
                options.AddPolicy("RegisterPolicy", context =>
                    CreatePostOnlyLimiter(
                        context,
                        3,
                        TimeSpan.FromMinutes(5)));

                // Forgot password rate limiter
                options.AddPolicy("ForgotPasswordPolicy", context =>
                    CreatePostOnlyLimiter(
                        context,
                        3,
                        TimeSpan.FromMinutes(5)));

                // Reset password rate limiter
                options.AddPolicy("ResetPasswordPolicy", context =>
                    CreatePostOnlyLimiter(
                        context,
                        5,
                        TimeSpan.FromMinutes(5)));

                // YGOPRO api rate limiter
                options.AddPolicy("YGOPROPolicy", context =>
                    CreatePostOnlyLimiter(
                        context,
                        20,
                        TimeSpan.FromMinutes(1)));
            });

            return services;
        }

        // Reusable rate limiter for POST requests
        private static RateLimitPartition<string> CreatePostOnlyLimiter(
            HttpContext context,
            int permitLimit,
            TimeSpan window)
        {
            // Do not apply the endpoint-specific rate limit to GET requests
            if (!HttpMethods.IsPost(context.Request.Method))
            {
                return RateLimitPartition.GetNoLimiter("non-post");
            }

            var partitionKey =
                $"ip:{context.Connection.RemoteIpAddress}";

            return RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: partitionKey,
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = permitLimit,
                    Window = window,
                    QueueLimit = 0,
                    AutoReplenishment = true
                });
        }
    }
}