using AutoMapper;
using BLL.IServices;
using BLL.Sercices;
using Core.Dtos;
using Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        public UsersController(IUserService userService, IMapper mapper)
        {
            _userService = userService;
            _mapper = mapper;
        }
        
        [HttpGet]
        public List<UserReadDto> GetAllUsers() { 
        
            var users = _userService.GetAllUsers();

            var result = _mapper.Map<List<UserReadDto>>(users);

            return result;
        }
        [HttpGet]
        public UserReadDto GetUserById(int id) {
        
            var user = _userService.GetUserById(id);
            var result = _mapper.Map<UserReadDto>(user);

            return result;

        }

        [HttpPost]
        public UserReadDto AddUser(UserCreateDto userCreatedto) {

            var user = _mapper.Map<User>(userCreatedto);
            
            user = _userService.AddUser(user);

            var result = _mapper.Map<UserReadDto>(user);

            return result;
        
        }

        [HttpDelete]
        public void DeleteUser(int id) { 
        
            _userService.DeleteUser(id);
        }

    }
}
