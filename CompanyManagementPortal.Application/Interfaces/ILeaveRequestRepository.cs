using CompanyManagementPortal.Domain;
using CompanyManagementPortal.Interfaces;

namespace CompanyManagementPortal.Application.Interfaces
{
    public interface ILeaveRequestRepository : IRepository<LeaveRequest>
    {
        Task<IEnumerable<LeaveRequest>> GetByEmployeeIdAsync(int employeeId);
        Task<int> CountPendingAsync(int employeeId);
        Task<bool> HasOverlappingAsync(int employeeId, DateTime start, DateTime end);
    }

}
