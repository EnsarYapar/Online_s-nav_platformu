using System.ComponentModel.DataAnnotations;

namespace Online_sınav_platformu.Models
{
    public class Exam : BaseEntity
    {
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public int DurationMinutes { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int PassScore { get; set; }

        public int CourseId { get; set; }
        public Course? Course { get; set; }

        public ICollection<Question>? Questions { get; set; }
    }
}
