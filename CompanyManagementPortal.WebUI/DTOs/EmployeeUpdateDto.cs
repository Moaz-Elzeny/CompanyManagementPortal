namespace CompanyManagementPortal.WebUI.DTOs
{
    public class EmployeeUpdateDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public int? ManagerId { get; set; }
    }
}
