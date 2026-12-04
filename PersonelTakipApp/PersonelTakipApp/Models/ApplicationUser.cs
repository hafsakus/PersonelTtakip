using Microsoft.AspNetCore.Identity;

namespace PersonelTakipApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public AccountStatus AccountStatus { get; set; } = AccountStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // 1-1 ilişki: Her giriş hesabının en fazla 1 çalışan kartı olabilir
        public Employee? Employee { get; set; }
    }
}