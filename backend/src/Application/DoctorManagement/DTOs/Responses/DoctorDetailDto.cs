using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DoctorManagement.DTOs.Responses
{
    public class DoctorDetailDto : DoctorBaseDto
    {
        public DoctorDetailDto()
        {
        }

        public DoctorDetailDto(string fullName, string email, string specialization, string licenseNumber, DateTime licenseExpiryDate)
        {
            FullName = fullName;
            Email = email;
            Specialization = specialization;
            LicenseNumber = licenseNumber;
            LicenseExpiryDate = licenseExpiryDate;
        }
    }
}
