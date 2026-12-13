using Online_sınav_platformu.Models;

namespace Online_sınav_platformu.Repositories
{
    public class ExamSessionRepository : GenericRepository<ExamSession>
    {
        public ExamSessionRepository(AppDbContext context) : base(context)
        {
        }
    }
}
