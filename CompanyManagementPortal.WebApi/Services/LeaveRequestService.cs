using AutoMapper;
using CompanyManagementPortal.Application.Interfaces;
using CompanyManagementPortal.Domain;
using CompanyManagementPortal.DTOs;
using CompanyManagementPortal.Interfaces;

namespace CompanyManagementPortal.WebApi.Services
{
    public class LeaveRequestService : ILeaveRequestService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public LeaveRequestService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<LeaveRequestDto>> GetAllAsync()
        {
            var requests = await _unitOfWork.LeaveRequests.GetAllAsync();
            return _mapper.Map<IEnumerable<LeaveRequestDto>>(requests);
        }

        public async Task<LeaveRequestDto?> GetByIdAsync(int id)
        {
            var request = await _unitOfWork.LeaveRequests.GetByIdAsync(id);
            return _mapper.Map<LeaveRequestDto>(request);
        }

        public async Task<IEnumerable<LeaveRequestDto>> GetByEmployeeIdAsync(int employeeId)
        {
            var requests = await _unitOfWork.LeaveRequests.GetAllAsync();
            // Fix: Use Id property instead of EmployeeId
            var filtered = requests.Where(r => r.Id == employeeId);
            return _mapper.Map<IEnumerable<LeaveRequestDto>>(filtered);
        }

        public async Task<bool> CanSubmitRequestAsync(int employeeId, DateTime start, DateTime end)
        {
            var requests = await _unitOfWork.LeaveRequests.GetAllAsync();
            var pendingCount = requests.Count(r => r.Id == employeeId && r.Status == "Pending");
            var overlapping = requests.Any(r =>
                r.EmployeeId == employeeId &&
                r.Status == "Pending" &&
                r.StartDate < end &&
                r.EndDate > start);

            return pendingCount < 3 && !overlapping;
        }

        public async Task SubmitAsync(LeaveRequestDto dto)
        {
            if (!await CanSubmitRequestAsync(dto.EmployeeId, dto.StartDate, dto.EndDate))
                throw new InvalidOperationException("Cannot submit request: overlapping or too many pending.");

            var request = _mapper.Map<LeaveRequest>(dto);
            await _unitOfWork.LeaveRequests.AddAsync(request);
            await _unitOfWork.CompleteAsync();
        }

        public async Task ApproveAsync(int id)
        {
            var request = await _unitOfWork.LeaveRequests.GetByIdAsync(id);
            if (request is null) return;

            request.Status = "Approved";
            await _unitOfWork.CompleteAsync();
        }

        public async Task RejectAsync(int id)
        {
            var request = await _unitOfWork.LeaveRequests.GetByIdAsync(id);
            if (request is null) return;

            request.Status = "Rejected";
            await _unitOfWork.CompleteAsync();
        }
    }

}
