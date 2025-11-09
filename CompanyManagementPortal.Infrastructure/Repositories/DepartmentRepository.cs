using CompanyManagementPortal.Application.Interfaces;
using CompanyManagementPortal.Domain;
using CompanyManagementPortal.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagementPortal.Infrastructure.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly IAppDbContext _context;

        public DepartmentRepository(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Department>> GetAllAsync() =>
            await _context.Departments.ToListAsync();

        public async Task<Department?> GetByIdAsync(int id) =>
            await _context.Departments.FindAsync(id);

        public async Task<Department?> GetByNameAsync(string name) =>
            await _context.Departments.FirstOrDefaultAsync(d => d.Name == name);

        public async Task AddAsync(Department department) =>
            await _context.Departments.AddAsync(department);

        public void Remove(Department department) =>
            _context.Departments.Remove(department);
    }

}
