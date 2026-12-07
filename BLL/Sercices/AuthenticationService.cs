using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.IServices;
using Core.Models;
using Data.IRepositories;

namespace BLL.Sercices
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUserRepository _userRepository;

        public AuthenticationService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public User Authenticate(string username, string password)
        {
            var user = _userRepository.GetByEmailOrLogin(username);

            if (user != null && user.Password == password)
                return user;

            return null;
        }
    }
}
