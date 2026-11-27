using Microsoft.EntityFrameworkCore;
using Online_sınav_platformu.Models;

namespace Online_sınav_platformu.Repositories
{
    public class ExamSessionRepository : GenericRepository<ExamSession>
    {
        public ExamSessionRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<ExamSession>> GetAllWithExamAsync(int? examId = null, string? status = null)
        {
            var query = _context.ExamSessions
                .Include(s => s.Exam)
                .AsQueryable();

            if (examId.HasValue && examId.Value > 0)
            {
                query = query.Where(s => s.ExamId == examId.Value);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(s => s.Status == status);
            }

            return await query.OrderByDescending(s => s.LastActivityAt).ToListAsync();
        }

        public async Task<ExamSession?> GetByIdWithExamAsync(int id)
        {
            return await _context.ExamSessions
                .Include(s => s.Exam)
                .ThenInclude(e => e!.Course)
                .FirstOrDefaultAsync(s => s.Id == id);
        }
    }
}
