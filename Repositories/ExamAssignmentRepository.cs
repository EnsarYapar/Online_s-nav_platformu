using Online_sınav_platformu.Models;

namespace Online_sınav_platformu.Repositories
{
    public class ExamAssignmentRepository : GenericRepository<ExamAssignment>
    {
        public ExamAssignmentRepository(AppDbContext context) : base(context)
        {
        }
    }
}
