using CompanyManagementPortal.Application.Interfaces;
using CompanyManagementPortal.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagementPortal.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalariesController : ControllerBase
    {
        private readonly ISalaryService _salaryService;

        public SalariesController(ISalaryService salaryService)
        {
            _salaryService = salaryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _salaryService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var salary = await _salaryService.GetByIdAsync(id);
            return salary is null ? NotFound() : Ok(salary);
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetByEmployee(int employeeId) =>
            Ok(await _salaryService.GetByEmployeeIdAsync(employeeId));

        [HttpPost]
        public async Task<IActionResult> AddOrUpdate(SalaryDto dto)
        {
            await _salaryService.AddOrUpdateAsync(dto);
            return Ok();
        }
    }

}
