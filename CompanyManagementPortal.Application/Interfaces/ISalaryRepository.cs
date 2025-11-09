using CompanyManagementPortal.Domain;
using CompanyManagementPortal.Interfaces;

namespace CompanyManagementPortal.Application.Interfaces
{
    public interface ISalaryRepository : IRepository<Salary>
    {
        Task<IEnumerable<Salary>> GetByEmployeeIdAsync(int employeeId);
    }

}
