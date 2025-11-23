using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emp.Module.ViewModel
{
    public class LoginDto
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
    }
    public class TokenRequest
    {
        public string RefreshToken { get; set; }
    }

    public class AuthResponse
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public DateTime Expiration { get; set; }
    }
}
