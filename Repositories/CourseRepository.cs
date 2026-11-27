using Online_sınav_platformu.Models;

namespace Online_sınav_platformu.Repositories
{
    public class CourseRepository : GenericRepository<Course>
    {
        public CourseRepository(AppDbContext context) : base(context)
        {
        }
    }
}
