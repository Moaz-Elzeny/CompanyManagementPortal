using CompanyManagementPortal.Application.Interfaces;
using CompanyManagementPortal.Domain;
using CompanyManagementPortal.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagementPortal.Infrastructure.Repositories
{
    public class LeaveRequestRepository : ILeaveRequestRepository
    {
        private readonly IAppDbContext _context;

        public LeaveRequestRepository(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<LeaveRequest>> GetAllAsync() =>
            await _context.LeaveRequests.ToListAsync();

        public async Task<LeaveRequest?> GetByIdAsync(int id) =>
            await _context.LeaveRequests.FindAsync(id);

        public async Task<IEnumerable<LeaveRequest>> GetByEmployeeIdAsync(int employeeId) =>
            await _context.LeaveRequests.Where(r => r.EmployeeId == employeeId).ToListAsync();

        public async Task<int> CountPendingAsync(int employeeId) =>
            await _context.LeaveRequests.CountAsync(r => r.EmployeeId == employeeId && r.Status == "Pending");

        public async Task<bool> HasOverlappingAsync(int employeeId, DateTime start, DateTime end) =>
            await _context.LeaveRequests.AnyAsync(r =>
                r.EmployeeId == employeeId &&
                r.Status == "Pending" &&
                r.StartDate < end &&
                r.EndDate > start);

        public async Task AddAsync(LeaveRequest request) =>
            await _context.LeaveRequests.AddAsync(request);

        public void Remove(LeaveRequest request) =>
            _context.LeaveRequests.Remove(request);
    }

}
