using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Application.DTOs.Auth
{
    public class LoginResponseDto
    {
        public string Token { get; set; }
        public DateTime Expiration { get; set; }

        public string Username { get; set; }
        public string FullName { get; set; }

        public IList<string> Roles { get; set; }
    }
}
