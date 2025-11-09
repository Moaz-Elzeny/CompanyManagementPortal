using AutoMapper;
using CompanyManagementPortal.Application.Interfaces;
using CompanyManagementPortal.Domain;
using CompanyManagementPortal.DTOs;
using CompanyManagementPortal.Interfaces;

namespace CompanyManagementPortal.WebApi.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public EmployeeService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<EmployeeDto>> GetAllAsync()
        {
            var employees = await _unitOfWork.Employees.GetAllAsync();
            return _mapper.Map<IEnumerable<EmployeeDto>>(employees);
        }

        public async Task<EmployeeDto?> GetByIdAsync(int id)
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(id);
            return _mapper.Map<EmployeeDto>(employee);
        }

        public async Task AddAsync(EmployeeDto dto)
        {
            var employee = _mapper.Map<Employee>(dto);
            await _unitOfWork.Employees.AddAsync(employee);
            await _unitOfWork.CompleteAsync();
        }

        public async Task UpdateAsync(int Id, EmployeeDto dto)
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(dto.Id);
            if (employee is null) return;

            _mapper.Map(dto, employee);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(id);
            if (employee is null) return;

            _unitOfWork.Employees.Remove(employee);
            await _unitOfWork.CompleteAsync();
        }

        public async Task<IEnumerable<EmployeeDto>> FilterAsync(string? name, int? departmentId)
        {
            var query = await _unitOfWork.Employees.GetAllAsync();
            var filtered = query.Where(e =>
                (string.IsNullOrEmpty(name) || e.Name.Contains(name)) &&
                (!departmentId.HasValue || e.DepartmentId == departmentId));

            return _mapper.Map<IEnumerable<EmployeeDto>>(filtered);
        }
    }

}
