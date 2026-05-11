using Application.DoctorManagement.DTOs.Responses;
using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DoctorManagement.Interfaces
{
    public interface IDoctorRepository
    {
        Task<IReadOnlyList<DoctorDetailDto>> ListAsync(string? search, DoctorStatus? status, CancellationToken cancellationToken);
        Task<Doctor?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<bool> LicenseExistsAsync(string licenseNumber, Guid? excludeDoctorId, CancellationToken cancellationToken);
        Task AddAsync(Doctor doctor, CancellationToken cancellationToken);
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
