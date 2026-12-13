using Online_sınav_platformu.Models;

namespace Online_sınav_platformu.Repositories
{
    public class QuestionRepository : GenericRepository<Question>
    {
        public QuestionRepository(AppDbContext context) : base(context)
        {
        }
    }
}
