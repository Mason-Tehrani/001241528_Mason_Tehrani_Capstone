using System.ComponentModel.DataAnnotations;

namespace _001241528_Mason_Tehrani_Capstone.Models
{
    public class CardQuality
    {
        [Required]
        [Range(0, uint.MaxValue)]
        public uint QualityID { get; set; }

        [Required]
        public string QualityName { get; set; } = string.Empty;
    }
}
