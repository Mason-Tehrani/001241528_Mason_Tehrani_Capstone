using System.ComponentModel.DataAnnotations;

namespace _001241528_Mason_Tehrani_Capstone.Models
{
    public class EntryLog
    {
        public Guid EntryLogID { get; set; }

        [Required]
        public DateTimeOffset EntryDate { get; set; }

        public


    }
}
