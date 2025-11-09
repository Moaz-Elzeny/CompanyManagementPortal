using CompanyManagementPortal.Application.Interfaces;
using CompanyManagementPortal.Interfaces;

namespace CompanyManagementPortal.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        public IUserRepository Users { get; }
        public IEmployeeRepository Employees { get; }
        public IDepartmentRepository Departments { get; }
        public ISalaryRepository Salaries { get; }
        public ILeaveRequestRepository LeaveRequests { get; }

        private readonly IAppDbContext _context;

        public UnitOfWork(
            IAppDbContext context,
            IUserRepository users,
            IEmployeeRepository employees,
            IDepartmentRepository departments,
            ISalaryRepository salaries,
            ILeaveRequestRepository leaveRequests)
        {
            _context = context;
            Users = users;
            Employees = employees;
            Departments = departments;
            Salaries = salaries;
            LeaveRequests = leaveRequests;
        }

        public Task<int> CompleteAsync() => _context.SaveChangesAsync();
    }

}
