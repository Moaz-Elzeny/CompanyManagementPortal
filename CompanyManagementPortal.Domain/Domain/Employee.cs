namespace CompanyManagementPortal.Domain
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public int? ManagerId { get; set; }
        public Employee Manager { get; set; }

        public int DepartmentId { get; set; }
        public Department Department { get; set; }

        public ICollection<LeaveRequest> LeaveRequests { get; set; }
        public ICollection<Salary> Salaries { get; set; }
    }
}
