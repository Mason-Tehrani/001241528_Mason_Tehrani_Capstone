using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Claims;
using System.Threading.RateLimiting;

namespace _001241528_Mason_Tehrani_Capstone.HelperMethods
{
    public static class RateLimiter
    {
        public static IServiceCollection ConfigureRateLimiting(
            this IServiceCollection services,
            IWebHostEnvironment environment)
        {
            bool isTesting = environment.IsEnvironment("Testing");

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
                                PermitLimit = isTesting ? 10000 : 100,
                                Window = TimeSpan.FromMinutes(1),
                                QueueLimit = 0,
                                AutoReplenishment = true
                            });
                    });

                // Login rate limiter
                options.AddPolicy("LoginPolicy", context =>
                    CreatePostOnlyLimiter(
                        context,
                        isTesting ? 1000 : 5,
                        TimeSpan.FromMinutes(1)));

                // Registration rate limiter
                options.AddPolicy("RegisterPolicy", context =>
                    CreatePostOnlyLimiter(
                        context,
                        isTesting ? 1000 : 5,
                        TimeSpan.FromMinutes(5)));

                // Forgot password rate limiter
                options.AddPolicy("ForgotPasswordPolicy", context =>
                    CreatePostOnlyLimiter(
                        context,
                        isTesting ? 1000 : 5,
                        TimeSpan.FromMinutes(5)));

                // Reset password rate limiter
                options.AddPolicy("ResetPasswordPolicy", context =>
                    CreatePostOnlyLimiter(
                        context,
                        isTesting ? 1000 : 5,
                        TimeSpan.FromMinutes(5)));

                // YGOPRO API rate limiter
                options.AddPolicy("YGOPROPolicy", context =>
                    CreatePostOnlyLimiter(
                        context,
                        isTesting ? 1000 : 20,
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
            // Do not apply endpoint-specific rate limits
            // to non-POST requests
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