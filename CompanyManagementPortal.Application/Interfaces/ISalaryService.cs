using CompanyManagementPortal.DTOs;

namespace CompanyManagementPortal.Application.Interfaces
{
    public interface ISalaryService
    {
        Task<IEnumerable<SalaryDto>> GetAllAsync();
        Task<SalaryDto?> GetByIdAsync(int id);
        Task<IEnumerable<SalaryDto>> GetByEmployeeIdAsync(int employeeId);
        Task AddOrUpdateAsync(SalaryDto salary);
    }
}
