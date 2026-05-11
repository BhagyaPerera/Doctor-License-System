using Application.DoctorManagement.DTOs.Requests;
using Application.DoctorManagement.DTOs.Responses;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DoctorManagement.Interfaces
{
    public interface IDoctorService
    {
        Task<IReadOnlyList<DoctorDetailDto>> ListAsync(string? search, DoctorStatus? status, CancellationToken cancellationToken);
        Task<DoctorDetailDto> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<DoctorDetailDto> CreateAsync(CreateDoctorRequest request, CancellationToken cancellationToken);
        Task<DoctorDetailDto> UpdateAsync(Guid id, UpdateDoctorRequest request, CancellationToken cancellationToken);
        Task<DoctorDetailDto> UpdateStatusAsync(Guid id, UpdateDoctorStatusRequest request, CancellationToken cancellationToken);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken);
    }
}
