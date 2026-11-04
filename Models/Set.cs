using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace _001241528_Mason_Tehrani_Capstone.Models
{
    [Index(nameof(SetName), nameof(SetCode), IsUnique = true)]
    public class Set
    {
        [Key]
        public Guid CardEntryId { get; set; }

        [Required]
        public string SetName { get; set; } = string.Empty;

        [Required]
        public string SetCode { get; set; } = string.Empty;
    }

    public class SetListDto
    {
        public string SetName { get; set; } = string.Empty;
        public string SetCode { get; set; } = string.Empty;
    }
}