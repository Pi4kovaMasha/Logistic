using System.Collections.Generic;
using System.Linq;

namespace Logistic.Services
{
    public class CurrentUserService
    {
        private static readonly CurrentUserService _instance = new CurrentUserService();

        private CurrentUserService()
        {
            Roles = new List<string>();
        }

        public static CurrentUserService Instance
        {
            get { return _instance; }
        }

        public User CurrentUser { get; private set; }

        public List<string> Roles { get; private set; }

        public void SetCurrentUser(User user)
        {
            CurrentUser = user;
            Roles = user != null
                ? user.UserRole
                    .Where(x => x.Role != null)
                    .Select(x => x.Role.Name)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct()
                    .ToList()
                : new List<string>();
        }

        public void Clear()
        {
            CurrentUser = null;
            Roles = new List<string>();
        }
    }
}
