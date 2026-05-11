using Application.DoctorManagement.DTOs.Requests;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DoctorManagement.Validators
{
    public abstract class DoctorBaseRequestValidator<T>
        : AbstractValidator<T>
        where T : DoctorBaseRequest
    {
        protected DoctorBaseRequestValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(x => x.Email)
                .NotEmpty()
                .MaximumLength(150)
                .Matches(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")
                .WithMessage("Invalid email format.");

            RuleFor(x => x.Specialization)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.LicenseNumber)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.LicenseExpiryDate)
                .NotEmpty();

            RuleFor(x => x.Status)
                .IsInEnum();
        }
    }
}
