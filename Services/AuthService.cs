using System.Data.Entity;
using System.Linq;
using Logistic.Helpers;
using Logistic.Repositories;

namespace Logistic.Services
{
    public class AuthService
    {
        public User Authenticate(string userName, string password)
        {
            using (var context = DbContextFactory.Create())
            {
                var normalizedUserName = (userName ?? string.Empty).Trim();

                var user = context.User
                    .Include(x => x.UserRole.Select(y => y.Role))
                    .FirstOrDefault(x =>
                        x.IsActive &&
                        (x.UserName == normalizedUserName || x.Email == normalizedUserName));

                if (user == null)
                {
                    return null;
                }

                return PasswordHelper.Verify(password, user.PasswordHash, user.PasswordSalt)
                    ? user
                    : null;
            }
        }
    }
}
