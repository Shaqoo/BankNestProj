using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Dto
{ 
       
        public class CreateLoanRepaymentModel
    {
            public Guid LoanId { get; set; }
            [Range(0.000, 1000000, ErrorMessage = "Enter A Valid Amount")]
            [Required]
            public decimal RepaymentAmount { get; set; }
            public DateTime RepaymentDate { get; set; }
        }


    public class LoanRepaymentDto
    {
        public Guid Id { get; set; }
        public Guid LoanId { get; set; }
        public decimal RepaymentAmount { get; set; }
        public decimal RemainingBalance { get; set; }
        public DateTime RepaymentDate { get; set; }
    }


}
