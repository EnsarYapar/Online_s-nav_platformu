using System.ComponentModel.DataAnnotations;

namespace Online_sınav_platformu.Models
{
    public class Question : BaseEntity
    {
        public int ExamId { get; set; }
        public Exam? Exam { get; set; }

        [StringLength(500)]
        public string QuestionText { get; set; } = string.Empty;

        [StringLength(250)]
        public string OptionA { get; set; } = string.Empty;

        [StringLength(250)]
        public string OptionB { get; set; } = string.Empty;

        [StringLength(250)]
        public string OptionC { get; set; } = string.Empty;

        [StringLength(250)]
        public string OptionD { get; set; } = string.Empty;

        [StringLength(5)]
        public string CorrectOption { get; set; } = "A";

        public int Points { get; set; }
    }
}
