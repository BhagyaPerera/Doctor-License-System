using Application.DoctorManagement.DTOs.Requests;
using Domain.Enums;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DoctorManagement.Validators
{
    public class UpdateDoctorStatusRequestValidator: AbstractValidator<UpdateDoctorStatusRequest>
    {
        public UpdateDoctorStatusRequestValidator()
        {
            RuleFor(x => x.Status)
                .IsInEnum()
                .Must(status => status != DoctorStatus.Expired)
                .WithMessage("Expired status is managed automatically by the system.");
        }
    }
}
