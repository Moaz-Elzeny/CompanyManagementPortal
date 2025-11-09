using CompanyManagementPortal.Domain;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagementPortal.Interfaces
{
    public interface IAppDbContext
    {
        DbSet<AppUser> Users { get; set; }
        DbSet<Employee> Employees { get; set; }
        DbSet<Department> Departments { get; set; }
        DbSet<Salary> Salaries { get; set; }
        DbSet<LeaveRequest> LeaveRequests { get; set; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
