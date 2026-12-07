using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Models;

namespace Data.IRepositories
{
    public interface IUserRepository
    {
        List<User> GetAllUsers();
        User GetById(int Id);
        User GetByEmailOrLogin(string emailOrLogin);
        User InsertUser(User User);
        void DeleteUser(int Id);
        User UpdateUser(User user);
    }
}
