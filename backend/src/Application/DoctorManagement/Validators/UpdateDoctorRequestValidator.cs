using Application.DoctorManagement.DTOs.Requests;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DoctorManagement.Validators
{
    public class UpdateDoctorRequestValidator
    : AbstractValidator<UpdateDoctorRequest>
    {
        public UpdateDoctorRequestValidator()
        {
            RuleFor(x => x.FullName)
                .MaximumLength(150)
                .When(x => !string.IsNullOrWhiteSpace(x.FullName));

            RuleFor(x => x.Email)
                .MaximumLength(150)
                .Matches(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")
                .When(x => !string.IsNullOrWhiteSpace(x.Email))
                .WithMessage("Invalid email format.");

            RuleFor(x => x.Specialization)
                .MaximumLength(100)
                .When(x => !string.IsNullOrWhiteSpace(x.Specialization));

            RuleFor(x => x.LicenseExpiryDate)
                .GreaterThan(DateTime.Today)
                .When(x => x.LicenseExpiryDate.HasValue)
                .WithMessage("License expiry date must be greater than today.");

            RuleFor(x => x.LicenseNumber)
                .MaximumLength(50)
                .When(x => !string.IsNullOrWhiteSpace(x.LicenseNumber));

            RuleFor(x => x.Status)
                .IsInEnum();
        }

    }
}
