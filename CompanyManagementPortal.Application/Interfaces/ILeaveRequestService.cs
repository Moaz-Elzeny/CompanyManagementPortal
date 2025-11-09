using CompanyManagementPortal.DTOs;

namespace CompanyManagementPortal.Application.Interfaces
{
    public interface ILeaveRequestService
    {
        Task<IEnumerable<LeaveRequestDto>> GetAllAsync();
        Task<LeaveRequestDto?> GetByIdAsync(int id);
        Task SubmitAsync(LeaveRequestDto request);
        Task ApproveAsync(int id);
        Task RejectAsync(int id);
        Task<IEnumerable<LeaveRequestDto>> GetByEmployeeIdAsync(int employeeId);
        Task<bool> CanSubmitRequestAsync(int employeeId, DateTime start, DateTime end);
    }
}
