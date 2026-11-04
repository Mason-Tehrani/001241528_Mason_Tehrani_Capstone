using System;
using System.Threading.Tasks;
using _001241528_Mason_Tehrani_Capstone.Data;
using _001241528_Mason_Tehrani_Capstone.Models;

namespace _001241528_Mason_Tehrani_Capstone.HelperMethods
{
    public class EntryLogger
    {
        private readonly ApplicationDbContext _context;

        public EntryLogger(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddEntryAsync(Guid userId, string description)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("A valid user ID is required.", nameof(userId));

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description is required.", nameof(description));

            var entry = new EntryLog
            {
                EntryLogID = Guid.NewGuid(),
                EntryDate = DateTimeOffset.UtcNow,
                UserID = userId,
                description = description
            };

            _context.EntryLogs.Add(entry);
            await _context.SaveChangesAsync();
        }
    }
}
