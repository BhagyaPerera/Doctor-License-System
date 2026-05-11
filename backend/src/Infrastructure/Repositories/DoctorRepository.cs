using Application.DoctorManagement.DTOs.Responses;
using Application.DoctorManagement.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public sealed class DoctorRepository : IDoctorRepository
    {
        private readonly AppDbContext _dbContext;

        public DoctorRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyList<DoctorDetailDto>> ListAsync(string? search, DoctorStatus? status, CancellationToken cancellationToken)
        {
            var connection = _dbContext.Database.GetDbConnection();

            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = "dbo.GetDoctors";
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = string.IsNullOrWhiteSpace(search) ? DBNull.Value : search.Trim() });
            command.Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 20) { Value = status.HasValue ? status.Value.ToString() : DBNull.Value });

            var doctors = new List<DoctorDetailDto>();
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                var doctor = new DoctorDetailDto
                {
                    Id = reader.GetGuid(reader.GetOrdinal("Id")),
                    FullName = reader.GetString(reader.GetOrdinal("FullName")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                    Specialization = reader.GetString(reader.GetOrdinal("Specialization")),
                    LicenseNumber = reader.GetString(reader.GetOrdinal("LicenseNumber")),
                    LicenseExpiryDate = reader.GetDateTime(reader.GetOrdinal("LicenseExpiryDate")),
                    Status = Enum.Parse<DoctorStatus>(reader.GetString(reader.GetOrdinal("Status"))),
                    CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                };
                doctors.Add(doctor);
            }

            return doctors;
        }

        public Task<Doctor?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
            => _dbContext.Doctors.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);

        public Task<bool> LicenseExistsAsync(string licenseNumber, Guid? excludeId, CancellationToken cancellationToken)
        {
            var normalized = licenseNumber.Trim().ToUpperInvariant();
            return _dbContext.Doctors.AnyAsync(x => !x.IsDeleted && x.LicenseNumber == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
        }

        public async Task AddAsync(Doctor doctor, CancellationToken cancellationToken)
            => await _dbContext.Doctors.AddAsync(doctor, cancellationToken);

        public Task SaveChangesAsync(CancellationToken cancellationToken)
            => _dbContext.SaveChangesAsync(cancellationToken);
    }
}
