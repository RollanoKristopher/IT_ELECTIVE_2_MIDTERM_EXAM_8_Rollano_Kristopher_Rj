using Check_in_Monitoring_System.Models;
using System.Collections.Generic;
using System.Linq;
 


namespace Check_in_Monitoring_System.Repositories
{
    public class UserRepository
    {
        private static List<User> users = new List<User>();

        public void AddUser(User user)
        {
            users.Add(user);
        }

        public User? ValidateLogin(string username, string password)
        {
            return users.FirstOrDefault(x => x.Username == username && x.Password == password);
        }

        public User? GetByUsername(string username)
        {
            return users.FirstOrDefault(x => x.Username == username);
        }
    }
}

