using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Enums;

namespace Application.Dto
{
    public class LoanCreateDto
    {
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public decimal Amount { get; set; }

        [Required]
        [Range(0, 100, ErrorMessage = "Interest rate must be between 0 and 100.")]
        public double InterestRate { get; set; }

        [Required]
        [Range(1, 360, ErrorMessage = "Term must be between 1 and 360 months.")]
        public int TermInMonths { get; set; }


        public Guid AccountId { get; set; }  
    }
    public class LoanUpdateDto
    {
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public decimal? Amount { get; set; }

        [Range(0, 100, ErrorMessage = "Interest rate must be between 0 and 100.")]
        public double? InterestRate { get; set; }

        [Range(1, 360, ErrorMessage = "Term must be between 1 and 360 months.")]
        public int? TermInMonths { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string? Status { get; set; }  
    }


    public class LoanDto
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public decimal Amount { get; set; }
        public double InterestRate { get; set; }
        public decimal TotalAmountWithInterest { get; set; }
        public int TermInMonths { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public LoanStatus Status { get; set; } 
    }

}
