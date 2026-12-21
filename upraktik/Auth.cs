using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace upraktik
{
    public static class Auth
    {
        public static User TryLogin(string login, string password)
        {
            foreach (var u in DataStore.Users)
            {
                if (u.Login == login && u.Password == password)
                    return u;
            }
            return null;
        }
    }
}