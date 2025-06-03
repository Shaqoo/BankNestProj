using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Enums;

namespace Application.Dto
{
    public record TransactionDto(Guid AccountId, string? Narration, string ReferenceNumber, decimal Amount, TransactionType TransactionType, Status Status, DateTime TransactionDate, string RecipientAccount);
    public class MonthlyFinanceData
    {
        public List<string> Labels { get; set; } = ["Jan","Feb","Mar","Apr","May","Jun","Jul","Aug","Sep","Oct","Nov","Dec"];
        public List<decimal> MoneySpent { get; set; } = [];
        public List<decimal> MoneyReceived { get; set; } = [];
    }
    public record CreateTransactionModel
    {
        [Required]
        public Guid AccountId { get; set; }
        [AllowNull]
        public string? Narration { get; set; }
        [Required]
        public required string RecipientAccountNumber { get; set; }
        [Required]
        [Range(0.00,1000000000000,ErrorMessage = "Enter A Valid Amount")]
        public decimal Amount { get; set; }
        [Required]
        [Range(1000,9999,ErrorMessage = "Enter A Valid Pin")]
        public int Pin {  get; set; }
    }

}
