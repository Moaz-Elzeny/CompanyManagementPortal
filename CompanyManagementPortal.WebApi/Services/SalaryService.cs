using AutoMapper;
using CompanyManagementPortal.Application.Interfaces;
using CompanyManagementPortal.Domain;
using CompanyManagementPortal.DTOs;
using CompanyManagementPortal.Interfaces;

namespace CompanyManagementPortal.WebApi.Services
{
    public class SalaryService : ISalaryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SalaryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SalaryDto>> GetAllAsync()
        {
            var salaries = await _unitOfWork.Salaries.GetAllAsync();
            return _mapper.Map<IEnumerable<SalaryDto>>(salaries);
        }

        public async Task<SalaryDto?> GetByIdAsync(int id)
        {
            var salary = await _unitOfWork.Salaries.GetByIdAsync(id);
            return _mapper.Map<SalaryDto>(salary);
        }

        public async Task<IEnumerable<SalaryDto>> GetByEmployeeIdAsync(int employeeId)
        {
            var salaries = await _unitOfWork.Salaries.GetAllAsync();
            var filtered = salaries.Where(s => s.Id == employeeId);
            return _mapper.Map<IEnumerable<SalaryDto>>(filtered);
        }

        public async Task AddOrUpdateAsync(SalaryDto dto)
        {
            var existing = await _unitOfWork.Salaries.GetByIdAsync(dto.Id);
            if (existing is null)
            {
                var salary = _mapper.Map<Salary>(dto);
                salary.LastUpdated = DateTime.UtcNow;
                await _unitOfWork.Salaries.AddAsync(salary);
            }
            else
            {
                existing.Amount = dto.Amount;
                existing.LastUpdated = DateTime.UtcNow;
            }

            await _unitOfWork.CompleteAsync();
        }
    }

}
