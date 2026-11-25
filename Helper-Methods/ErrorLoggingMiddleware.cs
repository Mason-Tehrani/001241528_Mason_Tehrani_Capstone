using Microsoft.AspNetCore.WebUtilities;

namespace _001241528_Mason_Tehrani_Capstone.Helper_Methods
{
    public class ErrorLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorLoggingMiddleware> _logger;

        public ErrorLoggingMiddleware(
            RequestDelegate next,
            ILogger<ErrorLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(
            HttpContext context,
            ErrorLogger errorLogger)
        {
            string message =
                $"{context.Request.Method} {context.Request.Path}";

            try
            {
                await _next(context);

                if (context.Response.StatusCode >= 400)
                {
                    await LogSafelyAsync(
                        errorLogger,
                        message,
                        (uint)context.Response.StatusCode,
                        ReasonPhrases.GetReasonPhrase(
                            context.Response.StatusCode));
                }
            }
            catch (Exception ex)
            {
                await LogSafelyAsync(
                    errorLogger,
                    message,
                    500,
                    ex.GetType().Name);

                throw;
            }
        }

        private async Task LogSafelyAsync(
            ErrorLogger errorLogger,
            string message,
            uint errorCode,
            string errorMsg)
        {
            try
            {
                await errorLogger.LogErrorAsync(
                    message,
                    errorCode,
                    errorMsg);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to save error log.");
            }
        }
    }
}