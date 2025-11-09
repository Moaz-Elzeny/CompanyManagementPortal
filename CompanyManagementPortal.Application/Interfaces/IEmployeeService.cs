using CompanyManagementPortal.DTOs;

namespace CompanyManagementPortal.Application.Interfaces
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeDto>> GetAllAsync();
        Task<EmployeeDto?> GetByIdAsync(int id);
        Task AddAsync(EmployeeDto employee);
        Task UpdateAsync(int id, EmployeeDto employee);
        Task DeleteAsync(int id);
        Task<IEnumerable<EmployeeDto>> FilterAsync(string? name, int? departmentId);
    }
}
