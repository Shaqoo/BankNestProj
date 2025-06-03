using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.NewFolder
{
    public class MinimumAgeValidation : ValidationAttribute
    {
        private readonly int _minimumAge;
        public MinimumAgeValidation(int minimumAge)
        {
            _minimumAge = minimumAge;
        }
        protected override ValidationResult IsValid(object? value,ValidationContext  validationContext)
        {
            if(value is DateTime dob)
            {
                var age = DateTime.Today.Year - dob.Year;
                if(dob > DateTime.Today.AddYears(-age))
                {
                    age -= 1;
                }
                if(age < _minimumAge)
                {
                    return new ValidationResult($"You Must Be At Least {_minimumAge} years old");
                }
                return ValidationResult.Success;
            }
            return new ValidationResult("Enter A Valid Date Time");

        }
    }
}
