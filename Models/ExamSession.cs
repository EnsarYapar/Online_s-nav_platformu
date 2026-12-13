using System.ComponentModel.DataAnnotations;

namespace Online_sınav_platformu.Models
{
    public class ExamSession : BaseEntity
    {
        public int ExamId { get; set; }
        public Exam? Exam { get; set; }

        [StringLength(50)]
        public string StudentUserName { get; set; } = string.Empty;

        [StringLength(100)]
        public string StudentFullName { get; set; } = string.Empty;

        public DateTime StartedAt { get; set; }
        public DateTime? EndedAt { get; set; }
        public DateTime LastActivityAt { get; set; }

        public int AnsweredCount { get; set; }
        public int TotalQuestions { get; set; }
        public int TabSwitchCount { get; set; }

        public int? Score { get; set; }
        public int? MaxScore { get; set; }
        public int? CorrectCount { get; set; }
        public int? WrongCount { get; set; }
        public bool? IsPassed { get; set; }

        [StringLength(30)]
        public string Status { get; set; } = "Devam Ediyor";

        [StringLength(500)]
        public string? ProctorNote { get; set; }
    }
}
