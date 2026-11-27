using System.ComponentModel.DataAnnotations;

namespace Online_sınav_platformu.ViewModels
{
    public class CourseModel : BaseModel
    {
        [Display(Name = "Ders Kodu")]
        [Required(ErrorMessage = "Ders Kodu Giriniz!")]
        public string Code { get; set; } = string.Empty;

        [Display(Name = "Ders Adı")]
        [Required(ErrorMessage = "Ders Adı Giriniz!")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        public string? Description { get; set; }
    }
}
