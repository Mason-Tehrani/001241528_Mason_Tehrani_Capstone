using System.ComponentModel.DataAnnotations;

namespace _001241528_Mason_Tehrani_Capstone.Models
{
    public class CardRarity
    {
        [Required]
        [Range(0, uint.MaxValue)]
        public uint RarityID { get; set; }

        [Required]
        public string RarityName { get; set; } = string.Empty;
    }
}
