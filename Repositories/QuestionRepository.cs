using Microsoft.EntityFrameworkCore;
using Online_sınav_platformu.Models;

namespace Online_sınav_platformu.Repositories
{
    public class QuestionRepository : GenericRepository<Question>
    {
        public QuestionRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Question>> GetAllWithExamAsync(int? examId = null)
        {
            var query = _context.Questions.Include(q => q.Exam).AsQueryable();
            if (examId.HasValue && examId.Value > 0)
            {
                query = query.Where(q => q.ExamId == examId.Value);
            }
            return await query.ToListAsync();
        }
    }
}
