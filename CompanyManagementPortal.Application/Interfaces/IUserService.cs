using CompanyManagementPortal.DTOs;

namespace CompanyManagementPortal.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<UserDto> GetByIdAsync(int id);
        Task AddAsync(UserDto user);
        Task UpdateAsync(UserDto user);
        Task DeleteAsync(int id);
    }
}
