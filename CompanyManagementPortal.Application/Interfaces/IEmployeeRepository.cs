using CompanyManagementPortal.Domain;
using CompanyManagementPortal.Interfaces;

namespace CompanyManagementPortal.Application.Interfaces
{
    public interface IEmployeeRepository : IRepository<Employee>
    {
        Task<IEnumerable<Employee>> GetByDepartmentAsync(int departmentId);
        Task<IEnumerable<Employee>> GetByManagerAsync(int managerId);
    }

}
