using Online_sınav_platformu.Models;

namespace Online_sınav_platformu.Repositories
{
    public class ExamRepository : GenericRepository<Exam>
    {
        public ExamRepository(AppDbContext context) : base(context)
        {
        }
    }
}
