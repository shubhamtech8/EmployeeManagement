using Mapster;
using Emp.Module.DataModel;
using Emp.Module.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emp.Common
{
    public static class MappingConfiguration
    {
        public static void RegisterMappings()
        {
            TypeAdapterConfig<TblEmployee, GetEmployeeDto>.NewConfig();
            TypeAdapterConfig<LoginDto, TblEmployee>.NewConfig();
        }
    }
}
