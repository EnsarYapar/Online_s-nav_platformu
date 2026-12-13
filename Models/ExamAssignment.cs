namespace Online_sınav_platformu.Models
{
    public class ExamAssignment : BaseEntity
    {
        public int ExamId { get; set; }
        public Exam? Exam { get; set; }

        public string UserId { get; set; } = string.Empty;
        public AppUser? User { get; set; }
    }
}
