using Microsoft.EntityFrameworkCore;
using Online_sınav_platformu.Models;

namespace Online_sınav_platformu.Repositories
{
    public class ExamRepository : GenericRepository<Exam>
    {
        public ExamRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Exam>> GetAllWithCourseAsync()
        {
            return await _context.Exams
                .Include(e => e.Course)
                .Include(e => e.Questions)
                .ToListAsync();
        }
    }
}
