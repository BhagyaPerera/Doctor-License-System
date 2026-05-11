using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DoctorManagement.DTOs.Responses
{
    public class DoctorBaseDto
    {

            public Guid Id { get; set; }
            public string FullName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Specialization { get; set; } = string.Empty;
            public string LicenseNumber { get; set; } = string.Empty;
            public DateTime LicenseExpiryDate { get; set; }
            public DoctorStatus Status { get; set; }
            public DateTime CreatedDate { get; set; }
    }
}
