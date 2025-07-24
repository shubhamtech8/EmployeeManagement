using Emp.Repository.IRepository;
using Emp.Repository.Repository;
using Emp.Services.IService;
using Emp.Services.Services;
using Emp.Repository.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Emp.Service
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddEmployeeDependencies(this IServiceCollection services,
            IConfiguration configuration)
        {
            //services.AddDbContext<EMSDbContext>(options =>
            //    options.UseSqlServer("dbcs"));

            services.AddDbContext<EmployeeDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                        x => x.MigrationsAssembly("Emp.Repository")
                )
            );

            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IEmployeeService, EmployeeService>();

            return services;
        }
    }
}