using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Models;
using Data.DataBase;
using Data.IRepositories;

namespace Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly MyCarsDbContext _dbContext;
        public UserRepository(MyCarsDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public void DeleteUser(int Id)
        {
            var user = _dbContext.Users.FirstOrDefault(x => x.Id == Id);

            if (user != null)
            {
                _dbContext.Users.Remove(user);
                _dbContext.SaveChanges();
            }

        }
        public List<User> GetAllUsers()
        {
            return _dbContext.Users.ToList();
        }
        public User GetByEmailOrLogin(string emailOrLogin)
        {
            var user = _dbContext
                .Users
                .FirstOrDefault(x => x.Login == emailOrLogin || x.AdresseMail == emailOrLogin);

            return user;
        }
        public User GetById(int id)
        {
            var user = _dbContext.Users.Find(id);

            return user;
        }
        public User InsertUser(User user)
        {
            _dbContext.Add(user);
            _dbContext.SaveChanges();

            return user;
        }

        public User UpdateUser(User user)
        {
            var userToUpdate = _dbContext.Users.FirstOrDefault(x => x.Id == user.Id);

            if (userToUpdate != null)
            {
                userToUpdate.Login = user.Login;
                userToUpdate.AdresseMail = user.AdresseMail;
                userToUpdate.Vehicules = user.Vehicules;
                userToUpdate.Nom = user.Nom;
                userToUpdate.Prenom = user.Prenom;
                userToUpdate.Password = user.Password;

                _dbContext.SaveChanges();

                return userToUpdate;
            }

            throw new Exception("User not found");
        }
    }
}
