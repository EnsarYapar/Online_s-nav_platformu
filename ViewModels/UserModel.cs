using System.ComponentModel.DataAnnotations;

namespace Online_sınav_platformu.ViewModels
{
    public class UserModel : BaseModel
    {
        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı Adı Giriniz!")]
        public string UserName { get; set; } = string.Empty;

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta Adresi Giriniz!")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Parola")]
        public string? Password { get; set; }

        [Display(Name = "Yetki")]
        [Required(ErrorMessage = "Yetki Seçiniz!")]
        public string Role { get; set; } = "Uye";

        [Display(Name = "Fotoğraf")]
        public string? PhotoUrl { get; set; }
    }
}
