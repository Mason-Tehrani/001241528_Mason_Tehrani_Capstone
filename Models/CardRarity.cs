using System.ComponentModel.DataAnnotations;

namespace _001241528_Mason_Tehrani_Capstone.Models
{
    public class CardRarity
    {
        [Key]
        [Range(0, uint.MaxValue)]
        public uint RarityID { get; set; }

        [Required]
        public string RarityName { get; set; } = string.Empty;
    }
}
