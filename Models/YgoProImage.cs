using System.ComponentModel.DataAnnotations;

namespace _001241528_Mason_Tehrani_Capstone.Models
{
    public class YgoProImage
    {
        [Key]
        public Guid CardImageId { get; set; } = Guid.NewGuid();

        [Required]
        public int YgoCardId { get; set; }

        [Required]
        public int ImageId { get; set; }

        [Required]
        [Url]
        public string ImageUrl { get; set; } = string.Empty;

        [Required]
        [Url]
        public string ImageUrlSmall { get; set; } = string.Empty;

        [Required]
        [Url]
        public string ImageUrlCropped { get; set; } = string.Empty;
    }
}