using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emp.Common.HashPassword
{
    public interface IPasswordHasher
    {
        string EncryptPassword(string password);
        bool VerifyPassword(string hashedPassword, string Password);

    }
}
