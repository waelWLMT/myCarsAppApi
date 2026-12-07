using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dtos
{
    public class AuthRequestDto
    {
        public string LoginOrMail { get; set; }
        public string Password { get; set; }
    }
}
