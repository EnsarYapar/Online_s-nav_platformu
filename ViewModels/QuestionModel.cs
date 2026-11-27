using System.ComponentModel.DataAnnotations;

namespace Online_sınav_platformu.ViewModels
{
    public class QuestionModel : BaseModel
    {
        [Display(Name = "Sınav")]
        [Required(ErrorMessage = "Sınav Seçiniz!")]
        public int ExamId { get; set; }

        [Display(Name = "Sınav")]
        public string? ExamTitle { get; set; }

        [Display(Name = "Soru Metni")]
        [Required(ErrorMessage = "Soru Metni Giriniz!")]
        public string QuestionText { get; set; } = string.Empty;

        [Display(Name = "A Şıkkı")]
        [Required(ErrorMessage = "A Şıkkı Giriniz!")]
        public string OptionA { get; set; } = string.Empty;

        [Display(Name = "B Şıkkı")]
        [Required(ErrorMessage = "B Şıkkı Giriniz!")]
        public string OptionB { get; set; } = string.Empty;

        [Display(Name = "C Şıkkı")]
        [Required(ErrorMessage = "C Şıkkı Giriniz!")]
        public string OptionC { get; set; } = string.Empty;

        [Display(Name = "D Şıkkı")]
        [Required(ErrorMessage = "D Şıkkı Giriniz!")]
        public string OptionD { get; set; } = string.Empty;

        [Display(Name = "Doğru Seçenek")]
        [Required(ErrorMessage = "Doğru Seçenek Seçiniz!")]
        public string CorrectOption { get; set; } = "A";

        [Display(Name = "Puan")]
        [Required(ErrorMessage = "Puan Giriniz!")]
        [Range(1, 100, ErrorMessage = "Puan 1 ile 100 arasında olmalıdır!")]
        public int Points { get; set; }
    }
}
