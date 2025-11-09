using CompanyManagementPortal.Application.Interfaces;
using CompanyManagementPortal.Domain;
using CompanyManagementPortal.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagementPortal.Infrastructure.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IAppDbContext _context;

        public EmployeeRepository(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Employee>> GetAllAsync() =>
            await _context.Employees.ToListAsync();

        public async Task<Employee?> GetByIdAsync(int id) =>
            await _context.Employees.FindAsync(id);

        public async Task<IEnumerable<Employee>> GetByDepartmentAsync(int departmentId) =>
            await _context.Employees.Where(e => e.DepartmentId == departmentId).ToListAsync();

        public async Task<IEnumerable<Employee>> GetByManagerAsync(int managerId) =>
            await _context.Employees.Where(e => e.ManagerId == managerId).ToListAsync();

        public async Task AddAsync(Employee employee) =>
            await _context.Employees.AddAsync(employee);

        public void Remove(Employee employee) =>
            _context.Employees.Remove(employee);
    }

}
