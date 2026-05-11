using Application.DoctorManagement.DTOs.Requests;
using Application.DoctorManagement.DTOs.Responses;
using Application.DoctorManagement.Interfaces;
using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DoctorManagement.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _repository;

        public DoctorService(IDoctorRepository repository)
        {
            _repository = repository;
        }

        //List with optional search and status filters
        public Task<IReadOnlyList<DoctorDetailDto>> ListAsync(string? search,DoctorStatus? status,CancellationToken cancellationToken)
        {
            return _repository.ListAsync(search, status, cancellationToken);
        }

        //get Doctor by id, also refreshes expiry status if needed
        public async Task<DoctorDetailDto> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
        {
            var doctor = await GetExistingDoctorAsync(id, cancellationToken);

            doctor.RefreshExpiryStatus();

            await _repository.SaveChangesAsync(cancellationToken);

            return ToDetailDto(doctor);
        }

        //create new Doctor, ensuring license number uniqueness
        public async Task<DoctorDetailDto> CreateAsync(
            CreateDoctorRequest request,
            CancellationToken cancellationToken)
        {
            var licenseExists = await _repository.LicenseExistsAsync(
                request.LicenseNumber,
                excludeDoctorId: null,
                cancellationToken);

            if (licenseExists)
            {
                throw new InvalidOperationException("License number already exists.");
            }

            var doctor = new Doctor(
                request.FullName,
                request.Email,
                request.Specialization,
                request.LicenseNumber,
                request.LicenseExpiryDate.Value.Date,
                request.Status ?? DoctorStatus.Active);

            await _repository.AddAsync(doctor, cancellationToken);

            await _repository.SaveChangesAsync(cancellationToken);

            return ToDetailDto(doctor);
        }

        //update existing Doctor details, ensuring license number uniqueness
        public async Task<DoctorDetailDto> UpdateAsync(
            Guid id,
            UpdateDoctorRequest request,
            CancellationToken cancellationToken)
        {
            var doctor = await GetExistingDoctorAsync(id, cancellationToken);

            var licenseExists = await _repository.LicenseExistsAsync(
                request.LicenseNumber,
                excludeDoctorId: id,
                cancellationToken);

            if (licenseExists)
            {
                throw new InvalidOperationException("License number already exists.");
            }

            doctor.UpdateDetails(
                !string.IsNullOrEmpty(request.FullName) ? request.FullName  : doctor.FullName,
                !string.IsNullOrEmpty(request.Email) ? request.Email: doctor.Email,
                !string.IsNullOrEmpty (request.Specialization) ? request.Specialization: doctor.Specialization,
                !string.IsNullOrEmpty(request.LicenseNumber) ? request.LicenseNumber: doctor.LicenseNumber,
                request.LicenseExpiryDate.HasValue ? request.LicenseExpiryDate.Value.Date : doctor.LicenseExpiryDate.Date,
                request.Status.HasValue? request.Status.Value:doctor.Status);

            await _repository.SaveChangesAsync(cancellationToken);

            return ToDetailDto(doctor);
        }

        //update only the Doctor's status
        public async Task<DoctorDetailDto> UpdateStatusAsync(
            Guid id,
            UpdateDoctorStatusRequest request,
            CancellationToken cancellationToken)
        {
            var doctor = await GetExistingDoctorAsync(id, cancellationToken);

            doctor.UpdateStatus(request.Status);

            await _repository.SaveChangesAsync(cancellationToken);

            return ToDetailDto(doctor);
        }

        //soft delete a Doctor by id
        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var doctor = await GetExistingDoctorAsync(id, cancellationToken);

            doctor.SoftDelete();

            await _repository.SaveChangesAsync(cancellationToken);
        }

        //helper method to fetch existing Doctor or throw if not found
        private async Task<Doctor> GetExistingDoctorAsync(
            Guid id,
            CancellationToken cancellationToken)
        {
            var doctor = await _repository.GetByIdAsync(id, cancellationToken);

            if (doctor is null)
            {
                throw new KeyNotFoundException("Doctor not found.");
            }

            return doctor;
        }

        // helper method to map Doctor entity to DoctorDetailDto
        private static DoctorDetailDto ToDetailDto(Doctor doctor) => new DoctorDetailDto
        {
            Id = doctor.Id,
            FullName = doctor.FullName,
            Email = doctor.Email,
            Specialization = doctor.Specialization,
            LicenseNumber = doctor.LicenseNumber,
            LicenseExpiryDate = doctor.LicenseExpiryDate,
            Status = doctor.Status,
            CreatedDate = doctor.CreatedDate
        };
    }
}
