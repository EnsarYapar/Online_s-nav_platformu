using System.ComponentModel.DataAnnotations;

namespace Online_sınav_platformu.Models
{
    public class Course : BaseEntity
    {
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(20)]
        public string Code { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public ICollection<Exam>? Exams { get; set; }
    }
}
