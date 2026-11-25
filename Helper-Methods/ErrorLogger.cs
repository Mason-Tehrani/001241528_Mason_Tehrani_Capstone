using _001241528_Mason_Tehrani_Capstone.Data;
using _001241528_Mason_Tehrani_Capstone.Models;

namespace _001241528_Mason_Tehrani_Capstone.Helper_Methods
{
    public class ErrorLogger
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public ErrorLogger(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public async Task LogErrorAsync(
            string message,
            uint errorCode,
            string errorMsg)
        {
            using var scope = _scopeFactory.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var errorLog = new ErrorLog
            {
                Message = message,
                EntryDate = DateTimeOffset.UtcNow,
                ErrorCode = errorCode,
                ErrorMsg = errorMsg
            };

            context.ErrorLogs.Add(errorLog);

            await context.SaveChangesAsync();
        }
    }
}