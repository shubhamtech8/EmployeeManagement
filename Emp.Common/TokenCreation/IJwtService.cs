using Emp.Module.DataModel;
using Emp.Module.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emp.Common.TokenCreation
{
    public interface IJwtService
    {
        string GenerateJWTToken(TblEmployee Employee);
    }
}
