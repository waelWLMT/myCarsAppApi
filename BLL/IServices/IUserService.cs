using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Models;

namespace BLL.IServices
{
    public interface IUserService
    {
        User GetUserByLoginOrEmail(string loginOrEmail);
        User GetUserById(int id);
        List<User> GetAllUsers();
        User AddUser(User user);
        User UpdateUser(User user);
        void DeleteUser(int id);
    }
}
