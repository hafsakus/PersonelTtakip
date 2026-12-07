using Microsoft.AspNetCore.Identity;

namespace PersonelTakipApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public AccountStatus AccountStatus { get; set; } = AccountStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Bi çslışanınen fazla 1 kartı var
        public Employee? Employee { get; set; }
    }
}