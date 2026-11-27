using NETCore.Encrypt.Extensions;
using Online_sınav_platformu.Models;

namespace Online_sınav_platformu.Repositories
{
    public class UserRepository : GenericRepository<User>
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public string MD5Hash(string pass, string? salt)
        {
            var password = pass + (salt ?? string.Empty);
            return password.MD5();
        }
    }
}
