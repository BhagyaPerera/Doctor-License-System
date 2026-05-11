using Application.Common;
using Application.DoctorManagement.DTOs.Requests;
using Application.DoctorManagement.DTOs.Responses;
using Application.DoctorManagement.Interfaces;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResult<IReadOnlyList<DoctorDetailDto>>>> GetAll([FromQuery] string? search, [FromQuery] DoctorStatus? status, CancellationToken cancellationToken)
        {
            var doctors = await _doctorService.ListAsync(search, status, cancellationToken);
            return Ok(ApiResult<IReadOnlyList<DoctorDetailDto>>.Ok(doctors));
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResult<DoctorDetailDto>>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var doctor = await _doctorService.GetByIdAsync(id, cancellationToken);
            return Ok(ApiResult<DoctorDetailDto>.Ok(doctor));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResult<DoctorDetailDto>>> Create(CreateDoctorRequest request, CancellationToken cancellationToken)
        {
            var doctor = await _doctorService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, ApiResult<DoctorDetailDto>.Ok(doctor, "Doctor created."));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ApiResult<DoctorDetailDto>>> Update(Guid id, UpdateDoctorRequest request, CancellationToken cancellationToken)
        {
            var doctor = await _doctorService.UpdateAsync(id, request, cancellationToken);
            return Ok(ApiResult<DoctorDetailDto>.Ok(doctor, "Doctor updated."));
        }

        [HttpPatch("{id:guid}/status")]
        public async Task<ActionResult<ApiResult<DoctorDetailDto>>> UpdateStatus(Guid id, UpdateDoctorStatusRequest request, CancellationToken cancellationToken)
        {
            var doctor = await _doctorService.UpdateStatusAsync(id, request, cancellationToken);
            return Ok(ApiResult<DoctorDetailDto>.Ok(doctor, "Doctor status updated."));
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResult<object>>> Delete(Guid id, CancellationToken cancellationToken)
        {
            await _doctorService.DeleteAsync(id, cancellationToken);
            return Ok(ApiResult<object>.Ok(new { id }, "Doctor deleted."));
        }
    }
}
