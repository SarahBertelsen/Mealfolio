using Mealfolio.Models.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace Mealfolio.DataAccess.DataAccess
{
    public interface IUserDAO
    {
        public User CreateNewUser(User user);

        public User? GetUserByMail(string mail);
        public User? GetUserById(int id);
        public int GetListCountByUserId(int userId);

        public IEnumerable<User> getAllUsers();
        public void UpdateUser(User user);

        public void DeleteUserById(int id);
    }
}
