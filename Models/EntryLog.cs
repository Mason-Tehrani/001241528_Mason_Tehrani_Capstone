using System.ComponentModel.DataAnnotations;

namespace _001241528_Mason_Tehrani_Capstone.Models
{
    public class EntryLog
    {
        [Key]
        public Guid EntryLogID { get; set; }

        [Required]
        public DateTimeOffset EntryDate { get; set; }
        [Required]
        public Guid UserID { get; set; }
        [Required]
        public string? description { get; set; }


    }
}
