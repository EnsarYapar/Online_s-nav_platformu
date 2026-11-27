namespace Online_sınav_platformu.Models
{
    public class Course : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }

        public ICollection<Exam>? Exams { get; set; }
    }
}
