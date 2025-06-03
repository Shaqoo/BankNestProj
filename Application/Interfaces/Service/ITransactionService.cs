using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dto;
using Application.Paging;

namespace Application.Interfaces.Service
{
    public interface ITransactionService
    {
        Task<Result<TransactionDto?>> MakeTransaction(CreateTransactionModel model);
        Task<Result<TransactionDto?>> GetTransaction(string referenceNumber,Guid accountId);
        Task<Result<TransactionDto?>> GetTransaction(Guid transactionId,Guid accountId);
        Task<Result<PagedList<TransactionDto>>> GetTransactions(Guid accountId, PageRequest request);
        Task<Result<ICollection<TransactionDto>>> GetTransactions(Guid accountId);
        Task<Result<PagedList<TransactionDto>>> GetFailedTransactions(Guid accountId, PageRequest request);
        Task<Result<ICollection<TransactionDto>>> GetFailedTransactions(Guid accountId);
        Task<Result<PagedList<TransactionDto>>> GetSuccessfulTransactions(Guid accountId, PageRequest request);
        Task<Result<ICollection<TransactionDto>>> GetSuccessfulTransactions(Guid accountId);
        Task<bool> DeleteTransaction(string referenceNumber, Guid accountId);
        Task<Result<string?>> CheckBalance(string accountNumber);
        Task<Result<string?>> FundAccount(decimal amount,string accountNumber, int pin);
        Task<Result<MonthlyFinanceData?>> GetMonthlyData(Guid accountId);
        Task<Result<decimal>> TotalTransactions();
        Task<Result<decimal>> TotalTransactionsInABank(Guid bankId);
        Task<Result<ICollection<TransactionDto>>> GetRecentTransactions();
        Task<Result<PagedList<TransactionDto>>> GetAllTransactions(PageRequest request);
        Task<Result<ICollection<TransactionDto>>> GetAllTransactions();
        Task<Result<PagedList<TransactionDto>>> GetAllTransactions(PageRequest request,Guid bankId);
    }
}
