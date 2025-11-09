using CompanyManagementPortal.Application.Interfaces;
using CompanyManagementPortal.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagementPortal.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeaveRequestsController : ControllerBase
    {
        private readonly ILeaveRequestService _leaveService;

        public LeaveRequestsController(ILeaveRequestService leaveService)
        {
            _leaveService = leaveService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _leaveService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var request = await _leaveService.GetByIdAsync(id);
            return request is null ? NotFound() : Ok(request);
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetByEmployee(int employeeId) =>
            Ok(await _leaveService.GetByEmployeeIdAsync(employeeId));

        [HttpPost]
        public async Task<IActionResult> Submit(LeaveRequestDto dto)
        {
            await _leaveService.SubmitAsync(dto);
            return Ok();
        }

        [HttpPost("{id}/approve")]
        public async Task<IActionResult> Approve(int id)
        {
            await _leaveService.ApproveAsync(id);
            return Ok();
        }

        [HttpPost("{id}/reject")]
        public async Task<IActionResult> Reject(int id)
        {
            await _leaveService.RejectAsync(id);
            return Ok();
        }
    }

}
