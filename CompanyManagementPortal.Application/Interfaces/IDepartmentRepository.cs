using CompanyManagementPortal.Domain;
using CompanyManagementPortal.Interfaces;

namespace CompanyManagementPortal.Application.Interfaces
{
    public interface IDepartmentRepository : IRepository<Department>
    {
        Task<Department?> GetByNameAsync(string name);
    }
}
