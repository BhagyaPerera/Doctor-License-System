using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DoctorManagement.DTOs.Requests
{
    public class UpdateDoctorStatusRequest
    {
        public DoctorStatus Status { get; set; }
    }
}
