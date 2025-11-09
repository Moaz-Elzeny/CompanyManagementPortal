using AutoMapper;
using CompanyManagementPortal.Application.Interfaces;
using CompanyManagementPortal.Domain;
using CompanyManagementPortal.DTOs;
using CompanyManagementPortal.Interfaces;

namespace CompanyManagementPortal.WebApi.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DepartmentService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DepartmentDto>> GetAllAsync()
        {
            var departments = await _unitOfWork.Departments.GetAllAsync();
            return _mapper.Map<IEnumerable<DepartmentDto>>(departments);
        }

        public async Task<DepartmentDto?> GetByIdAsync(int id)
        {
            var department = await _unitOfWork.Departments.GetByIdAsync(id);
            return _mapper.Map<DepartmentDto>(department);
        }

        public async Task AddAsync(DepartmentDto dto)
        {
            var department = _mapper.Map<Department>(dto);
            await _unitOfWork.Departments.AddAsync(department);
            await _unitOfWork.CompleteAsync();
        }

        public async Task UpdateAsync(DepartmentDto dto)
        {
            var department = await _unitOfWork.Departments.GetByIdAsync(dto.Id);
            if (department is null) return;

            _mapper.Map(dto, department);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var department = await _unitOfWork.Departments.GetByIdAsync(id);
            if (department is null) return;

            _unitOfWork.Departments.Remove(department);
            await _unitOfWork.CompleteAsync();
        }
    }

}
