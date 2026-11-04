using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace _001241528_Mason_Tehrani_Capstone.Data;
// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    [Display(Name = "Account Created On:"), Required]
    public DateTime CreationDate { get; set; }
    [Display(Name = "Account Last Updated On:"), Required]
    public DateTime LastUpdateDate { get; set; }
}