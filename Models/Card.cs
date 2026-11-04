using System.ComponentModel.DataAnnotations;

namespace _001241528_Mason_Tehrani_Capstone.Models
{
    public class Card
    {
        [Key]
        public Guid CardEntryId { get; set; }
        [Required]
        public Guid UserAccountId { get; set; }
        [Required]
        public int CardTableId { get; set; }
        [Required]
        public int CardRarityId { get; set; }
        [Required]
        public int CardQualityId { get; set; }
        [Required]
        [Range(0, uint.MaxValue)]
        public int CardQuantity { get; set; }

        public long YgoProId { get; set; }

        public int ImageId { get; set; }

        public string SetCode { get; set; }

    }
}
