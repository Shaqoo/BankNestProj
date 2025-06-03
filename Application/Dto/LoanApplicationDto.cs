using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto
{
    public class LoanApplicationDto
    {
        public Guid Id { get; set; }
        public decimal AmountRequested { get; set; }
        public double InterestRate { get; set; }
        public int TermInMonths { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime DateApplied { get; set; }
    }
    public class LoanApplicationCreateDto
    {
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Requested amount must be greater than zero.")]
        public decimal AmountRequested { get; set; }

        [Required]
        [Range(0, 100, ErrorMessage = "Interest rate must be between 0 and 100.")]
        public double InterestRate { get; set; }

        [Required]
        [Range(1, 360, ErrorMessage = "Term must be between 1 and 360 months.")]
        public int TermInMonths { get; set; }

        public Guid AccountId { get; set; }  
    }
    public class LoanApplicationUpdateDto
    {
        [Range(0.01, double.MaxValue, ErrorMessage = "Requested amount must be greater than zero.")]
        public decimal? AmountRequested { get; set; }

        [Range(0, 100, ErrorMessage = "Interest rate must be between 0 and 100.")]
        public double? InterestRate { get; set; }

        [Range(1, 360, ErrorMessage = "Term must be between 1 and 360 months.")]
        public int? TermInMonths { get; set; }

        public string? Status { get; set; }
        public DateTime? DateApplied { get; set; }
    }

}
