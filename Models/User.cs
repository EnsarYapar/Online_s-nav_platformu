namespace Online_sınav_platformu.Models
{
    public class User : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "Uye";
        public string PhotoUrl { get; set; } = "no-img.png";
    }
}
