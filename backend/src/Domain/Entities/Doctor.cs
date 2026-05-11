using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Doctor
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string FullName { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string Specialization { get; private set; } = string.Empty;
        public string LicenseNumber { get; private set; } = string.Empty;
        public DateTime LicenseExpiryDate { get; private set; }
        public DoctorStatus Status { get; private set; } = DoctorStatus.Active;
        public DateTime CreatedDate { get; private set; } = DateTime.UtcNow;
        public bool IsDeleted { get; private set; }

        private Doctor() { }

        public Doctor(string fullName, string email, string specialization, string licenseNumber, DateTime licenseExpiryDate, DoctorStatus status)
        {
            UpdateDetails(fullName, email, specialization, licenseNumber, licenseExpiryDate, status);
            CreatedDate = DateTime.UtcNow;
        }

        public void UpdateDetails(string fullName, string email, string specialization, string licenseNumber, DateTime licenseExpiryDate, DoctorStatus status)
        {
            FullName = fullName.Trim();
            Email = email.Trim().ToLowerInvariant();
            Specialization = specialization.Trim();
            LicenseNumber = licenseNumber.Trim().ToUpperInvariant();
            LicenseExpiryDate = licenseExpiryDate.Date;
            Status = ResolveStatus(status, licenseExpiryDate);
        }

        public void UpdateStatus(DoctorStatus status)
        {
            Status = ResolveStatus(status, LicenseExpiryDate);
        }

        public void SoftDelete() => IsDeleted = true;

        public void RefreshExpiryStatus()
        {
            if (LicenseExpiryDate.Date < DateTime.UtcNow.Date)
                Status = DoctorStatus.Expired;
        }

        private static DoctorStatus ResolveStatus(DoctorStatus requestedStatus, DateTime expiryDate)
        {
            if (expiryDate.Date < DateTime.UtcNow.Date)
                return DoctorStatus.Expired;

            return requestedStatus;
        }
    }
}
