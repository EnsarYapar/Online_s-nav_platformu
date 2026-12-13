using Microsoft.AspNetCore.Identity;

namespace Online_sınav_platformu.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string PhotoUrl { get; set; } = "no-img.png";
    }
}
