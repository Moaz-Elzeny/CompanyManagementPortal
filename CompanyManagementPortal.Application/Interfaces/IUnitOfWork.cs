using CompanyManagementPortal.Application.Interfaces;

namespace CompanyManagementPortal.Interfaces
{
    public interface IUnitOfWork
    {
        IUserRepository Users { get; }
        IEmployeeRepository Employees { get; }
        IDepartmentRepository Departments { get; }
        ISalaryRepository Salaries { get; }
        ILeaveRequestRepository LeaveRequests { get; }

        Task<int> CompleteAsync();
    }
}
