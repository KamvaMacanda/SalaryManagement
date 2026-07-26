using Microsoft.EntityFrameworkCore;
using SalaryManagement.Models;

namespace SalaryManagement.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

      public DbSet<Employee> Employees { get; set; }
        
    public DbSet<Department> Departments { get; set; }
        public DbSet<Position> Positions { get; set; } 
        public DbSet<Benefit> Benefits { get; set; }
         
        public DbSet<Deductions> Deductions { get; set; } 

        public DbSet<Salary> Salaries { get; set; }

        public DbSet<AuditLog>AuditLogs { get;set; }

        public DbSet<Attendance> Attendances { get; set; }

        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        
        public DbSet<Payroll> Payrolls { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }
}
