namespace _001241528_Mason_Tehrani_Capstone.Models
{
    public class UserAdminViewModel
    {
        public string Id { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public bool TwoFactorEnabled { get; set; }

        public bool LockoutEnabled { get; set; }

        public DateTimeOffset? CreationDate { get; set; }

        public DateTimeOffset? LastUpdateDate { get; set; }

        public List<string> Roles { get; set; } = new();

        public string RoleName => string.Join(", ", Roles);

        public bool IsAdmin => Roles.Contains(
            "Admin",
            StringComparer.OrdinalIgnoreCase
        );
    }
}