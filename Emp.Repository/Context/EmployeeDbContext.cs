using Emp.Module.DataModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emp.Repository.Context
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions options) : base(options) { }

        public DbSet<TblEmployee>? TblEmployee { get; set; }
        public DbSet<TblDepartment>? TblDepartment { get; set; }
        public DbSet<TblGender>? TblGender { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TblEmployee>()
                .HasIndex(e => e.Email)
                .IsUnique();
        }
    }
}
