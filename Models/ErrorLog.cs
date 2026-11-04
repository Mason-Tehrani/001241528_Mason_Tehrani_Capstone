using System.ComponentModel.DataAnnotations;

namespace _001241528_Mason_Tehrani_Capstone.Models
{
    public class ErrorLog
    {
        [Key]
        public Guid ErrorId { get; set; } = Guid.NewGuid();

        [Required]
        public string Message { get; set; } = string.Empty;

        [Required]
        public DateTimeOffset EntryDate { get; set; }

        [Required]
        public uint ErrorCode{ get; set; } 

        [Required]
        public string ErrorMsg { get; set; }

    }
}
