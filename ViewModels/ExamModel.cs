using System.ComponentModel.DataAnnotations;

namespace Online_sınav_platformu.ViewModels
{
    public class ExamModel : BaseModel
    {
        [Display(Name = "Sınav Başlığı")]
        [Required(ErrorMessage = "Sınav Başlığı Giriniz!")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        [Required(ErrorMessage = "Sınav Açıklaması Giriniz!")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Süre (Dakika)")]
        [Required(ErrorMessage = "Sınav Süresi Giriniz!")]
        [Range(1, 600, ErrorMessage = "Süre 1 ile 600 dakika arasında olmalıdır!")]
        public int DurationMinutes { get; set; }

        [Display(Name = "Başlangıç Tarihi")]
        [Required(ErrorMessage = "Başlangıç Tarihi Giriniz!")]
        public DateTime StartDate { get; set; }

        [Display(Name = "Bitiş Tarihi")]
        [Required(ErrorMessage = "Bitiş Tarihi Giriniz!")]
        public DateTime EndDate { get; set; }

        [Display(Name = "Geçme Notu")]
        [Required(ErrorMessage = "Geçme Notu Giriniz!")]
        [Range(0, 100, ErrorMessage = "Geçme notu 0 ile 100 arasında olmalıdır!")]
        public int PassScore { get; set; }

        [Display(Name = "Ders")]
        [Required(ErrorMessage = "Ders Seçiniz!")]
        public int CourseId { get; set; }

        [Display(Name = "Ders")]
        public string? CourseName { get; set; }

        [Display(Name = "Soru Sayısı")]
        public int QuestionCount { get; set; }
    }
}
