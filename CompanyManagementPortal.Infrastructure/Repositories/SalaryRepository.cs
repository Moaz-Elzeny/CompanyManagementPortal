using CompanyManagementPortal.Application.Interfaces;
using CompanyManagementPortal.Domain;
using CompanyManagementPortal.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagementPortal.Infrastructure.Repositories
{
    public class SalaryRepository : ISalaryRepository
    {
        private readonly IAppDbContext _context;

        public SalaryRepository(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Salary>> GetAllAsync() =>
            await _context.Salaries.ToListAsync();

        public async Task<Salary?> GetByIdAsync(int id) =>
            await _context.Salaries.FindAsync(id);

        public async Task<IEnumerable<Salary>> GetByEmployeeIdAsync(int employeeId) =>
            await _context.Salaries.Where(s => s.EmployeeId == employeeId).ToListAsync();

        public async Task AddAsync(Salary salary) =>
            await _context.Salaries.AddAsync(salary);

        public void Remove(Salary salary) =>
            _context.Salaries.Remove(salary);
    }

}
