using Core.Dtos;
using Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        [HttpPost]
        public AuthResponseDto Authenticate(AuthRequestDto authRequest)
        {
            throw new NotImplementedException();
        }
    }
}
