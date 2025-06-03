using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto
{
    public class CurrencyDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; }   = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal ExchangeRateToBase { get; set; } 
    }
    public class CreateCurrencyDto
    {
        [Required]
        public required string Code { get; set; }
        [Required]
        public required string Name { get; set; }
    }

    public class CurrencyExchangeDto
    {
        public Guid Id { get; set; }
        public Guid FromAccountId { get; set; }
        public string FromCurrency { get; set; } = string.Empty;
        public Guid ToAccountId { get; set; }
        public string ToCurrency { get; set; } = string.Empty;
        public decimal OriginalAmount { get; set; }
        public decimal ConvertedAmount { get; set; }
        public decimal ExchangeRate { get; set; }
        public DateTime Timestamp { get; set; }
    }



}
