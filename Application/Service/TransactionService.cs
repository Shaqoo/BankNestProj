using Application.DefaultLogger;
using Application.Dto;
using Application.Dto.Extensions;
using Application.Interfaces.Repository;
using Application.Interfaces.Service;
using Application.Interfaces.UnitOfWork;
using Application.Paging;
using Application.Service.Send;
using Domain.Entities;
using Domain.Enums;
using Microsoft.Extensions.Logging;
 



namespace Application.Service
{
    public class TransactionService(ITransactionRepository transactionRepository, IAccountRepository accountRepository, IUnitOfWork unitOfWork, ILogger<UserService> _logger, SendMessage sendMessage,ICustomerRepository customerRepository) : ITransactionService
    {
        public async Task<bool> DeleteTransaction(string referenceNumber, Guid accountId)
        {
             var transaction = await transactionRepository.GetTransaction(a => a.AccountId == accountId && a.ReferenceNumber == referenceNumber && !a.IsDeleted);
            if (transaction == null)
            {
                _logger.LogWarning("Transaction With Reference Number:{0} Not Found At {1}", referenceNumber, DateTime.Now.ToString());
                Logger.Log(accountId.ToString(), $"Transaction With ReferenceNumber{referenceNumber} Not Found At {DateTime.Now.ToString()}");
                return false;
            }
            _logger.LogInformation("Transaction With Reference Number:{0} Was Deleted Successfully At {1}", referenceNumber, DateTime.Now.ToString());
            Logger.Log(accountId.ToString(), $"Transaction With ReferenceNumber{referenceNumber} Was Deleted Successfully At {DateTime.Now.ToString()}");
            transaction.IsDeleted = true;
            await unitOfWork.SaveAsync();
            return true;
        }

        public async Task<Result<PagedList<TransactionDto>>> GetFailedTransactions(Guid accountId, PageRequest request)
        {
            var transactions = await transactionRepository.GetAllTransactions(a => a.AccountId == accountId && !a.IsDeleted && a.Status == Status.Failed, request);
            if(transactions is null)
            {
                _logger.LogInformation("{0} Tried To Get FailedTransactions But It Was Not Found At {1}", accountId.ToString(), DateTime.Now.ToString());
                Logger.Log(accountId.ToString(), $"Transaction Not Found At {DateTime.Now.ToString()}");
                return new Result<PagedList<TransactionDto>>() {Message = "Enter A Valid PageRequest" };
            }
            if (transactions.Items.Count == 0)
            {
                return new Result<PagedList<TransactionDto>>() { Message = "NO FAILED TRANSACTION" };
            }
            var transaction = transactions.Items.Select(a => a.AsDto()).ToList();
            _logger.LogInformation("{0} Tried To Get FailedTransactions But It Was Found At {1}", accountId.ToString(), DateTime.Now.ToString());
            Logger.Log(accountId.ToString(), $"Transaction Was Found At {DateTime.Now.ToString()}");
            return new Result<PagedList<TransactionDto>>
            {
                Message = "Transaction Failed History",
                Data = new PagedList<TransactionDto>
                {
                    Items = transaction ,
                    Page = transactions.Page,
                    PageSize = transactions.PageSize,
                    TotalItems = transactions.TotalItems
                },
                Status = true
            };
        }

        public async Task<Result<TransactionDto?>> GetTransaction(string referenceNumber, Guid accountId)
        {
             var transaction = await transactionRepository.GetTransaction(a => a.AccountId == accountId && a.ReferenceNumber == referenceNumber && !a.IsDeleted);
            if(transaction is null)
            {
                _logger.LogWarning("Transaction With Reference Number:{0} Not Found At {1}", referenceNumber, DateTime.Now.ToString());
                Logger.Log(accountId.ToString(), $"Transaction With ReferenceNumber{referenceNumber} Not Found At {DateTime.Now.ToString()}");
                return new Result<TransactionDto?>() {Message = "Invalid Inputs",Status = false,Data = null};
            }
            _logger.LogInformation("Transaction With Reference Number:{0} Was Found At {1}", referenceNumber, DateTime.Now.ToString());
            Logger.Log(accountId.ToString(), $"Transaction With ReferenceNumber{referenceNumber} Was Found At {DateTime.Now.ToString()}");
            return new Result<TransactionDto?>
            {
                Data = transaction.AsDto(),
                Status = true,
                Message = "Transaction"
            };

        }

        public async Task<Result<TransactionDto?>> GetTransaction(Guid transactionId, Guid accountId)
        {
            var transaction = await transactionRepository.GetTransaction(a => a.AccountId == accountId && a.Id == transactionId && !a.IsDeleted);
            if (transaction is null)
            {
                _logger.LogWarning("Transaction With  Id:{0} Not Found At {1}", transactionId.ToString(), DateTime.Now.ToString());
                Logger.Log(accountId.ToString(), $"Transaction With Id {accountId} was Not Found At {DateTime.Now.ToString()}");
                return new Result<TransactionDto?>() { Message = "Invalid Inputs", Status = false, Data = null };
            }
            _logger.LogInformation("Transaction With  Id:{0} Was Found At {1}", transactionId.ToString(), DateTime.Now.ToString());
            Logger.Log(accountId.ToString(), $"Transaction With Id {accountId} was  Found At {DateTime.Now.ToString()}");
            return new Result<TransactionDto?>
            {
                Data = transaction.AsDto(),
                Status = true,
                Message = "Transaction"
            };
        }

        public async Task<Result<PagedList<TransactionDto>>> GetTransactions(Guid accountId, PageRequest request)
        {
            var transactions = await transactionRepository.GetAllTransactions(a => a.AccountId == accountId && !a.IsDeleted, request);
            if (transactions is null)
            {
                _logger.LogInformation("{0} Tried To Get All Transactions But It Was Not Found At {1}", accountId.ToString(), DateTime.Now.ToString());
                Logger.Log(accountId.ToString(), $"Transactions Not Found At {DateTime.Now.ToString()}");
                return new Result<PagedList<TransactionDto>> {Message = "Enter A Valid PageRequest",Status = false };
            }
            if (transactions.Items.Count == 0)
            {
                return new Result<PagedList<TransactionDto>>() { Message = "NO TRANSACTION" };
            }
            var transaction = transactions.Items.Select(a => a.AsDto()).ToList();
            _logger.LogInformation("{0} Tried To Get All Transactions But It Was Found At {1}", accountId.ToString(), DateTime.Now.ToString());
            Logger.Log(accountId.ToString(), $"Transaction Was Found At {DateTime.Now.ToString()}");
            return new Result<PagedList<TransactionDto>>
            {
                Message = "Transaction History",
                Data = new PagedList<TransactionDto>
                {
                    Items = transaction,
                    Page = transactions.Page,
                    PageSize = transactions.PageSize,
                    TotalItems = transactions.TotalItems
                },
                Status = true
            };
        }

        public async Task<Result<PagedList<TransactionDto>>> GetSuccessfulTransactions(Guid accountId, PageRequest request)
        {
            var transactions = await transactionRepository.GetAllTransactions(a => a.AccountId == accountId && !a.IsDeleted && a.Status == Status.Failed, request);
            if (transactions is null)
            {
                _logger.LogInformation("{0} Tried To Get Successful Transactions But It Was Not Found At {1}", accountId.ToString(), DateTime.Now.ToString());
                Logger.Log(accountId.ToString(), $"Transactions Not Found At {DateTime.Now.ToString()}");
                return new Result<PagedList<TransactionDto>> { Message = "Enter A Valid PageRequest", Status = false };
            }
            if (transactions.Items.Count == 0)
            {
                return new Result<PagedList<TransactionDto>>() { Message = "NO TRANSACTION" };
            }
            var transaction = transactions.Items.Select(a => a.AsDto()).ToList();
            _logger.LogInformation("{0} Tried To Get Successful Transactions But It Was Found At {1}", accountId.ToString(), DateTime.Now.ToString());
            Logger.Log(accountId.ToString(), $"Transaction Was Found At {DateTime.Now.ToString()}");
            return new Result<PagedList<TransactionDto>>
            {
                Message = "Transaction History",
                Data = new PagedList<TransactionDto>
                {
                    Items = transaction,
                    Page = transactions.Page,
                    PageSize = transactions.PageSize,
                    TotalItems = transactions.TotalItems
                },
                Status = true
            };
        }
        /*
         public async Task<IActionResult> MakeTransferAsync(string fromAccountId, string toAccountId, decimal amount)
{
    if (amount <= 0)
        return BadRequest("Transfer amount must be positive.");

    var fromAccount = await _accountRepository.GetByIdAsync(fromAccountId);
    var toAccount = await _accountRepository.GetByIdAsync(toAccountId);

    if (fromAccount == null || toAccount == null)
        return NotFound("One or both accounts not found.");

    if (fromAccount.IsBusy || toAccount.IsBusy)
        return Conflict("One of the accounts is processing another transaction.");

    if (fromAccount.Balance < amount)
        return BadRequest("Insufficient balance.");

    // Mark both accounts as busy
    fromAccount.IsBusy = true;
    toAccount.IsBusy = true;
    await _context.SaveChangesAsync();

    try
    {
        // Perform the transfer
        fromAccount.Balance -= amount;
        toAccount.Balance += amount;

        // Optionally add a transaction log
        var transaction = new Transaction
        {
            FromAccountId = fromAccountId,
            ToAccountId = toAccountId,
            Amount = amount,
            Timestamp = DateTime.UtcNow,
            Description = "Transfer"
        };
        await _context.Transactions.AddAsync(transaction);

        await _context.SaveChangesAsync();

        return Ok("Transfer successful.");
    }
    catch (Exception ex)
    {
        // Optional: log the exception
        return StatusCode(500, "An error occurred during the transfer.");
    }
    finally
    {
        // Always reset busy status
        fromAccount.IsBusy = false;
        toAccount.IsBusy = false;
        await _context.SaveChangesAsync();
    }
}

         */
        //        public async Task<Result<TransactionDto?>> MakeTransaction(CreateTransactionModel model)
        //        {
        //            if(model.Amount < 50)
        //            {
        //                return new Result<TransactionDto?>
        //                {
        //                    Data = null,
        //                    Status = false,
        //                    Message = "Enter A Valid Amount"
        //                };
        //            }

        //            var recipient = await accountRepository.GetAccount(a => a.AccountNumber == model.RecipientAccountNumber && !a.IsDeleted);
        //            var account = await accountRepository.GetAccount(a => a.Id == model.AccountId && a.IsDeleted == false);
        //            if(account == null || account.IsDeleted)
        //            {
        //                return new Result<TransactionDto?>
        //                {
        //                    Data = null,
        //                    Status = false,
        //                    Message = "Account With The Id Not Found"
        //                };
        //            }
        //            var customer = await customerRepository.GetCustomer(a => a.Id == account.CustomerId);
        //            if (recipient is null || recipient.IsDeleted || customer is null)
        //            {
        //                return new Result<TransactionDto?>
        //                {
        //                    Data = null,
        //                    Status = false,
        //                    Message = "Account Number Not Found"
        //                };
        //            }
        //            var customer2 = await customerRepository.GetCustomer(a => a.Id == recipient.CustomerId);
        //            if (model.Pin != account.TransactionPin)
        //            {
        //                return new Result<TransactionDto?>
        //                {
        //                    Data = null,
        //                    Status = false,
        //                    Message = "Incorrect Pin"
        //                };
        //            }
        //            decimal balance = 0;
        //            foreach (var item in account.Transactions.Where(a => a.Status == Status.Success).ToList())
        //            {
        //                if(item.TransactionType == TransactionType.Debit)
        //                {
        //                    balance -= item.Amount;
        //                }
        //                else
        //                {
        //                    balance += item.Amount;
        //                }
        //            }
        //            decimal balance2 = 0;
        //            foreach (var item in recipient.Transactions.Where(a => a.Status == Status.Success).ToList())
        //            {
        //                if (item.TransactionType == TransactionType.Debit)
        //                {
        //                    balance2 -= item.Amount;
        //                }
        //                else
        //                {
        //                    balance2 += item.Amount;
        //                }
        //            }
        //            if (model.Amount > balance - account.AccountType.MinimumBalance)
        //            {
        //                var transaction = new Transaction
        //                {
        //                    RecipientAccount = model.RecipientAccountNumber,
        //                    Amount = model.Amount,
        //                    AccountId = model.AccountId,
        //                    Narration = model.Narration,
        //                    Status = Status.Failed,
        //                    TransactionType = TransactionType.Debit,
        //                };
        //                await transactionRepository.CreateTransaction(transaction);
        //                await unitOfWork.SaveAsync();
        //                return new Result<TransactionDto?>
        //                {
        //                    Data = null,
        //                    Status = true,
        //                    Message = $"Insufficient Funds"
        //                };
        //            }

        //            if(model.Amount > account.AccountType.DailyLimit)
        //            {
        //                var transaction = new Transaction
        //                {
        //                    RecipientAccount = model.RecipientAccountNumber,
        //                    Amount = model.Amount,
        //                    AccountId = model.AccountId,
        //                    Narration = model.Narration,
        //                    Status = Status.Failed,
        //                    TransactionType = TransactionType.Debit,
        //                };
        //                await transactionRepository.CreateTransaction(transaction);
        //                await unitOfWork.SaveAsync();
        //                return new Result<TransactionDto?>
        //                {
        //                    Data = null,
        //                    Status = true,
        //                    Message = $"You Have Surpassed Your Daily Limit."
        //                };
        //            }

        //            decimal todayAmount = 0;
        //            foreach (var item in account.Transactions)
        //            {
        //                if(item.DateCreated == DateTime.Today && item.TransactionType == TransactionType.Debit && item.Status == Status.Success)
        //                {
        //                    todayAmount += item.Amount;
        //                }
        //            }

        //            if (model.Amount + todayAmount > account.AccountType.DailyLimit)
        //            {
        //                var transaction = new Transaction
        //                {
        //                    RecipientAccount = model.RecipientAccountNumber,
        //                    Amount = model.Amount,
        //                    AccountId = model.AccountId,
        //                    Narration = model.Narration,
        //                    Status = Status.Failed,
        //                    TransactionType = TransactionType.Debit,
        //                };
        //                await transactionRepository.CreateTransaction(transaction);
        //                await unitOfWork.SaveAsync();
        //                return new Result<TransactionDto?>
        //                {
        //                    Data = null,
        //                    Status = true,
        //                    Message = $"You Have Surpassed Your Daily Limit."
        //                };
        //            }
        //            if (account.Currency.Code != recipient.Currency.Code)
        //            {
        //                var rate = await currencyExchangeService.ConvertAmountAsync(account.Currency.Code, recipient.Currency.Code,model.Amount);
        //                var convertedAmount = rate * model.Amount;
        //                if (convertedAmount + balance2 > recipient.AccountType.MaximumBalance)
        //                {
        //                    var transaction = new Transaction
        //                    {
        //                        RecipientAccount = model.RecipientAccountNumber,
        //                        Amount = model.Amount,
        //                        AccountId = model.AccountId,
        //                        Narration = model.Narration,
        //                        Status = Status.Failed,
        //                        TransactionType = TransactionType.Debit,
        //                    };
        //                    await transactionRepository.CreateTransaction(transaction);
        //                    await unitOfWork.SaveAsync();
        //                    return new Result<TransactionDto?>
        //                    {
        //                        Data = null,
        //                        Status = true,
        //                        Message = $"Couldn't Transfer."
        //                    };
        //                }
        //                var exchangeRecord = new CurrencyExchange
        //                {
        //                    FromAccountId = account.Id,
        //                    ToAccountId = recipient.Id,
        //                    OriginalAmount = model.Amount,
        //                    ConvertedAmount = convertedAmount,
        //                    RateUsed = rate,
        //                    Timestamp = DateTime.UtcNow
        //                };
        //                var transaction5 = new Transaction
        //                {
        //                    RecipientAccount = recipient.AccountNumber,
        //                    TransactionType = TransactionType.Debit,
        //                    AccountId = account.Id,
        //                    Amount = model.Amount,
        //                    RelatedExchangeId = exchangeRecord.Id,
        //                    Status = Status.Success,
        //                    CurrencyCode = account.Currency.Code,
        //                    Narration = model.Narration
        //                };
        //                var transaction6 = new Transaction
        //                {
        //                    RecipientAccount = account.AccountNumber,
        //                    TransactionType = TransactionType.Credit,
        //                    AccountId = recipient.Id,
        //                    Amount = convertedAmount,
        //                    RelatedExchangeId = exchangeRecord.Id,
        //                    Status = Status.Success,
        //                    CurrencyCode = recipient.Currency.Code,
        //                    Narration = model.Narration
        //                };
        //                string subject = "Currency Exchange Transaction";

        //                string senderExchangeMessage = $"""
        //Hello {customer.FullName},

        //✅ Currency Exchange & Transfer Successful.

        //You exchanged {model.Amount:N2} {account.Currency.Code} to {convertedAmount:N2} {recipient.Currency.Code}, and sent it to account number {recipient.AccountNumber}.

        //🔁 Exchange Rate: 1 {account.Currency.Code} = {rate:N4} {recipient.Currency.Code}
        //📝 Narration: {transaction5.Narration}
        //📅 Date: {transaction5.DateCreated:yyyy-MM-dd HH:mm:ss} UTC
        //🔁 Reference Number: {transaction5.ReferenceNumber}
        //Your New Balance is {balance - model.Amount} {transaction5.CurrencyCode}


        //Thank you for using our multi-currency transfer service.

        //-- BankNest
        //""";


        //                string recipientExchangeMessage = $"""
        //Hello {customer2!.FullName},

        //🎉 You received a converted transaction from {customer.FullName}.

        //Amount: {convertedAmount:N2} {recipient.Currency.Code}
        //📝 Narration: {transaction6.Narration}
        //📅 Date: {transaction6.DateCreated:yyyy-MM-dd HH:mm:ss} UTC
        //🔁 Reference Number: {transaction6.ReferenceNumber}
        //Your New Balance is {balance2 + convertedAmount} {transaction6.CurrencyCode}


        //Note: This was converted from {model.Amount:N2} {account.Currency.Code} using the exchange rate: 1 {account.Currency.Code} = {rate:N4} {recipient.Currency.Code}.

        //-- Your Bank
        //""";

        //                await transactionRepository.CreateTransaction(transaction5);
        //                await transactionRepository.CreateTransaction(transaction6);
        //                await currencyExchangeRepository.AddAsync(exchangeRecord);
        //                await unitOfWork.SaveAsync();



        //                await sendMessage.SendEmailWithEmbeddedTextAsync(customer.Email, subject, senderExchangeMessage);
        //                await sendMessage.SendEmailWithEmbeddedTextAsync(customer2.Email, subject, recipientExchangeMessage);

        //                _logger.LogInformation("Transaction Made By {0} Was Successful At {1}", customer.Email, DateTime.Now);
        //                Logger.Log(customer.Email, "Transaction Was Successful");
        //                await sendMessage.SendEmailWithEmbeddedTextAsync(customer.Email, "TRANSACTION", $"Transaction Was Successful.\nYou Received {model.Amount:c} From {account.AccountName} At {DateTime.Now}\nReferenceNumber: {transaction5.ReferenceNumber}\nYour New Balance is {model.Amount + balance2:c}");
        //                return new Result<TransactionDto?>
        //                {
        //                    Data = transaction5.AsDto(),
        //                    Message = $"Transaction Was Successful\nYour New Balance is {balance - model.Amount:c} {transaction5.CurrencyCode}",
        //                    Status = true
        //                };

        //            }


        //            if (model.Amount + balance2 > recipient.AccountType.MaximumBalance)
        //            {
        //                var transaction = new Transaction
        //                {
        //                    RecipientAccount = model.RecipientAccountNumber,
        //                    Amount = model.Amount,
        //                    AccountId = model.AccountId,
        //                    Narration = model.Narration,
        //                    Status = Status.Failed,
        //                    TransactionType = TransactionType.Debit,
        //                };
        //                await transactionRepository.CreateTransaction(transaction);
        //                await unitOfWork.SaveAsync();
        //                return new Result<TransactionDto?>
        //                {
        //                    Data = null,
        //                    Status = true,
        //                    Message = $"Couldn't Transfer."
        //                };
        //            }

        //            var transaction1 = new Domain.Entities.Transaction
        //            {
        //                RecipientAccount = $"RECIPIENT'S ACCOUNT: {recipient.AccountNumber}\nRECIPIENT'S NAME: {recipient.AccountName}\nRECIPIENT'S BANK; {recipient.Bank.Name}",
        //                Amount = model.Amount,
        //                AccountId = model.AccountId,
        //                Narration = model.Narration,
        //                Status = Status.Success,
        //                TransactionType = TransactionType.Debit,
        //                CurrencyCode = account.Currency.Code,
        //            };
        //            var transaction2 = new Domain.Entities.Transaction
        //            {
        //                RecipientAccount = $"SENDER'S ACCOUNT: {account.AccountNumber}\nSENDER'S NAME: {account.AccountName}\nSENDER'S BANK; {account.Bank.Name}",
        //                Amount = model.Amount,
        //                AccountId = recipient.Id,
        //                Narration = model.Narration,
        //                Status = Status.Success,
        //                TransactionType = TransactionType.Credit,
        //                CurrencyCode = recipient.Currency.Code
        //            };
        //            await transactionRepository.CreateTransaction(transaction1);
        //            await transactionRepository.CreateTransaction(transaction2);
        //            await unitOfWork.SaveAsync();


        //            string senderMessage = $"""
        //Hello {customer.FullName},

        //✅ Your transaction was successful.

        //You sent {transaction1.Amount:N2} {transaction1.CurrencyCode} to account number {transaction1.RecipientAccount}.

        //📝 Narration: {transaction1.Narration}
        //📅 Date: {transaction1.DateCreated:yyyy-MM-dd HH:mm:ss} UTC
        //🔁 Reference Number: {transaction1.ReferenceNumber}
        //Your New Balance is {balance - model.Amount} {transaction1.CurrencyCode}

        //Thank you for banking with us.

        //-- BankNest
        //""";

        //            string recipientMessage = $"""
        //Hello {customer2!.FullName},

        //🎉 You have received a new credit transaction.

        //Amount: {transaction2.Amount:N2} {transaction2.CurrencyCode}
        //From: {account.AccountName} ({account.AccountNumber})
        //📝 Narration: {transaction2.Narration}
        //📅 Date: {transaction2.DateCreated:yyyy-MM-dd HH:mm:ss} UTC
        //🔁 Reference Number: {transaction2.ReferenceNumber}
        //Your New Balance is {balance2+model.Amount} {transaction2.CurrencyCode}

        //Your account has been credited successfully.

        //-- BankNest
        //""";


        //            await sendMessage.SendEmailWithEmbeddedTextAsync(customer.Email, "TRANSACTION", senderMessage);
        //            await sendMessage.SendEmailWithEmbeddedTextAsync(customer2!.Email, "TRANSACTION", recipientMessage);

        //            _logger.LogInformation("Transaction Made By {0} Was Successful At {1}",customer.Email,DateTime.Now);
        //            Logger.Log(customer.Email, "Transaction Was Successful");

        //            return new Result<TransactionDto?>
        //            {
        //                Data = transaction1.AsDto(),
        //                Message = $"Transaction Was Successful\nYour New Balance is {balance-model.Amount:c} {transaction1.CurrencyCode}",
        //                Status = true
        //            };

        //        }



        // Refactored MakeTransaction Method
        public async Task<Result<TransactionDto?>> MakeTransaction(CreateTransactionModel model)
        {
            if (model.Amount < 50)
                return FailedResult("Enter A Valid Amount");

            var recipient = await accountRepository.GetAccount(a => a.AccountNumber == model.RecipientAccountNumber && !a.IsDeleted);
            var account = await accountRepository.GetAccount(a => a.Id == model.AccountId && !a.IsDeleted);
            if (account == null)
                return FailedResult("Account With The Id Not Found");

            var customer = await customerRepository.GetCustomer(a => a.Id == account.CustomerId);
            var customer2 = recipient == null ? null : await customerRepository.GetCustomer(a => a.Id == recipient.CustomerId);

            if (recipient == null || recipient.IsDeleted || customer == null || customer2 == null)
                return FailedResult("Account Number Not Found");

            if (model.Pin != account.TransactionPin)
                return FailedResult("Incorrect Pin");

            decimal balance = GetBalance(account);
            decimal balance2 = GetBalance(recipient);

            if (model.Amount > balance - account.AccountType.MinimumBalance)
                return await FailTransaction(model, "Insufficient Funds");

            if (model.Amount > account.AccountType.DailyLimit)
                return await FailTransaction(model, "You Have Surpassed Your Daily Limit.");

            decimal todayAmount = account.Transactions
                .Where(a => a.DateCreated.Date == DateTime.UtcNow.Date && a.TransactionType == TransactionType.Debit && a.Status == Status.Success)
                .Sum(a => a.Amount);

            if (model.Amount + todayAmount > account.AccountType.DailyLimit)
                return await FailTransaction(model, "You Have Surpassed Your Daily Limit.");


            if (model.Amount + balance2 > recipient.AccountType.MaximumBalance)
                return await FailTransaction(model, "Couldn't Transfer.");

            var transaction1 = CreateTransaction(account.Id, recipient.AccountNumber, model.Amount, TransactionType.Debit, model.Narration);
            var transaction2 = CreateTransaction(recipient.Id, account.AccountNumber, model.Amount, TransactionType.Credit, model.Narration);

            await transactionRepository.CreateTransaction(transaction1);
            await transactionRepository.CreateTransaction(transaction2);
            await unitOfWork.SaveAsync();

            string senderMessage = $"""
Hello {customer.FullName},

✅ Your transaction was successful.

You sent #{transaction1.Amount:N2} to account number {recipient.AccountNumber}.

📝 Narration: {transaction1.Narration}
📅 Date: {transaction1.DateCreated:yyyy-MM-dd HH:mm:ss} UTC
🔁 Reference Number: {transaction1.ReferenceNumber}
Your New Balance is #{balance - model.Amount:N2}  

Thank you for banking with us.

-- BankNest
""";

            string recipientMessage = $"""
Hello {customer2.FullName},

🎉 You have received a new credit transaction.

Amount: #{transaction2.Amount:N2}
From: {account.AccountName} ({account.AccountNumber})
📝 Narration: {transaction2.Narration}
📅 Date: {transaction2.DateCreated:yyyy-MM-dd HH:mm:ss} UTC
🔁 Reference Number: {transaction2.ReferenceNumber}
Your New Balance is #{balance2 + model.Amount:N2}  

Your account has been credited successfully.

-- BankNest
""";

            await sendMessage.SendEmailWithEmbeddedTextAsync(customer.Email, "TRANSACTION", senderMessage);
            await sendMessage.SendEmailWithEmbeddedTextAsync(customer2.Email, "TRANSACTION", recipientMessage);

            return SuccessResult(transaction1.AsDto(), $"Transaction Was Successful\nYour New Balance is #{balance - model.Amount:N2}");
        }

        private decimal GetBalance(Account account)
        {
            return account.Transactions
                .Where(t => t.Status == Status.Success)
                .Sum(t => t.TransactionType == TransactionType.Credit ? t.Amount : -t.Amount);
        }

        private async Task<Result<TransactionDto?>> FailTransaction(CreateTransactionModel model, string message)
        {
            var transaction = new Transaction
            {
                RecipientAccount = model.RecipientAccountNumber,
                Amount = model.Amount,
                AccountId = model.AccountId,
                Narration = model.Narration,
                Status = Status.Failed,
                TransactionType = TransactionType.Debit,
            };
            await transactionRepository.CreateTransaction(transaction);
            await unitOfWork.SaveAsync();
            return new Result<TransactionDto?> { Data = null, Status = true, Message = message };
        }

        private Transaction CreateTransaction(Guid accountId, string recipientAccount, decimal amount, TransactionType type,string? narration)
        {
            return new Transaction
            {
                RecipientAccount = recipientAccount,
                Amount = amount,
                AccountId = accountId,
                Narration = narration,
                Status = Status.Success,
                TransactionType = type,
            };
        }

        private Result<TransactionDto?> FailedResult(string message) => new() { Data = null, Status = false, Message = message };
        private Result<TransactionDto?> SuccessResult(TransactionDto dto, string message) => new() { Data = dto, Status = true, Message = message };


        public async Task<Result<string?>> CheckBalance(string accountNumber)
        {
            var account = await accountRepository.GetAccount(a => a.AccountNumber == accountNumber && !a.IsDeleted);
            if(account == null)
            {
                return new Result<string?>
                {
                    Data = null,
                    Message = "Invalid Credentials",
                    Status = false
                };
            }
            decimal balance = 0;
            foreach (var item in account.Transactions.Where(a => a.Status == Status.Success).ToList())
            {
                if (item.TransactionType == TransactionType.Debit)
                {
                    balance -= item.Amount;
                }
                else
                {
                    balance += item.Amount;
                }
            }
            return new Result<string?>
            {
                Message = $"Your Account Balance is : #{balance:N2}",
                Status = true,
                Data = $"{balance.ToString()}"
            };
        }



        public async Task<Result<string?>> FundAccount(decimal amount, string accountNumber,int pin)
        {
            if (amount < 50)
            {
                return new Result<string?>
                {
                    Data = null,
                    Status = false,
                    Message = "Enter A Valid Amount"
                };
            }
            var account = await accountRepository.GetAccount(a => a.AccountNumber == accountNumber && !a.IsDeleted);
            if (account == null)
            {
                return new Result<string?>
                {
                    Data = null,
                    Message = "Invalid Credentials",
                    Status = false
                };
            }
            if(account.TransactionPin != pin)
            {
                return new Result<string?>
                {
                    Data = null,
                    Message = "Invalid Pin",
                    Status = false
                };
            }
            var customer = await customerRepository.GetCustomer(a => a.Id == account.CustomerId);
            if(customer is null)
            {
                return new Result<string?>();
            }
            decimal balance = 0;
            foreach (var item in account.Transactions.Where(a => a.Status == Status.Success).ToList())
            {
                if (item.TransactionType == TransactionType.Debit)
                {
                    balance -= item.Amount;
                }
                else
                {
                    balance += item.Amount;
                }
            }
            if (balance + amount > account.AccountType.MaximumBalance)
            {
                return new Result<string?>
                {
                    Data = null,
                    Message = "Amount Exceeded Limit",
                    Status = false
                };
            }
            var transaction = new Transaction
            {
                Amount = amount,
                RecipientAccount = "",
                AccountId = account.Id,
                Status = Status.Success,
                TransactionType = TransactionType.Credit,
            };
            account.Transactions.Add(transaction);
            await transactionRepository.CreateTransaction(transaction);
            await unitOfWork.SaveAsync();
            sendMessage.SendMail("TRANSACTION", $"Transaction Was Successful.\nYou Deposited #{amount:N2} To Your Account At {DateTime.Now}\nReferenceNumber: {transaction.ReferenceNumber}\nYour New Balance is #{balance + amount:N2}", customer.Email);
            return new Result<string?>
            {
                Data = $"Reference Number: {transaction.ReferenceNumber}",
                Message = $"Your New Balance is : #{balance+amount:N2}",
                Status = true
            };
        }

        public async Task<Result<ICollection<TransactionDto>>> GetTransactions(Guid accountId)
        {
             var transactions = await transactionRepository.GetAllTransactions(a => a.AccountId == accountId && !a.IsDeleted);
            if(transactions.Count == 0)
            {
                return new Result<ICollection<TransactionDto>>
                {
                    Message = "No Transaction Made",
                    Status = false
                };
            }
            return new Result<ICollection<TransactionDto>>
            {
                Data = transactions.Select(a => a.AsDto()).ToList(),
                Message = "TRANSACTIONS",
                Status = true
            };
        }

        public async Task<Result<ICollection<TransactionDto>>> GetFailedTransactions(Guid accountId)
        {
            var transactions = await transactionRepository.GetAllTransactions(a => a.AccountId == accountId && !a.IsDeleted && a.Status == Status.Failed);
            if (transactions.Count == 0)
            {
                return new Result<ICollection<TransactionDto>>
                {
                    Message = "No Transaction Made",
                    Status = false
                };
            }
            return new Result<ICollection<TransactionDto>>
            {
                Data = transactions.Select(a => a.AsDto()).ToList(),
                Message = "TRANSACTIONS",
                Status = true
            };
        }

        public async Task<Result<ICollection<TransactionDto>>> GetSuccessfulTransactions(Guid accountId)
        {
            var transactions = await transactionRepository.GetAllTransactions(a => a.AccountId == accountId && !a.IsDeleted && a.Status == Status.Success);
            if (transactions.Count == 0)
            {
                return new Result<ICollection<TransactionDto>>
                {
                    Message = "No Transaction Made",
                    Status = false
                };
            }
            return new Result<ICollection<TransactionDto>>
            {
                Data = transactions.Select(a => a.AsDto()).ToList(),
                Message = "TRANSACTIONS",
                Status = true
            };
        }

        public async Task<Result<MonthlyFinanceData?>> GetMonthlyData(Guid accountId)
        {
            var account = await accountRepository.GetAccount(a => a.Id == accountId);
            if(account == null)
            {
                return new Result<MonthlyFinanceData?> {Data = null,Message = "Account not Found",Status= false };
            }
            var transactions = await transactionRepository.GetAllTransactions(a => a.AccountId == accountId);
            int i = 0;
            var monthlyData = new MonthlyFinanceData
            {
                MoneySpent = new List<decimal>(),
                MoneyReceived = new List<decimal>()
            };

            while (i < 12)
            {
                decimal credit = 0;
                decimal debit = 0;
                var targetDate = new DateTime(DateTime.Now.Year, 1, 1).AddMonths(i);

                var monthTransactions = transactions
                    .Where(a => a.DateCreated.Month == targetDate.Month && a.DateCreated.Year == targetDate.Year && a.Status == Status.Success);

                foreach (var item in monthTransactions)
                {
                    if (item.TransactionType == TransactionType.Debit)
                    {
                        debit += item.Amount;
                    }
                    else
                    {
                        credit += item.Amount;
                    }
                }

                monthlyData.MoneySpent.Add(debit);
                monthlyData.MoneyReceived.Add(credit);
                i++;
            }

            return new Result<MonthlyFinanceData?>
            {
                Data = monthlyData,
                Message = "Monthly Data",
                Status = true
            };

        }

        public async Task<Result<decimal>> TotalTransactions()
        {
            var transactions = await transactionRepository.GetAllTransactions(a => a.Status == Status.Success);
            return new Result<decimal>
            {
                Status = true,
                Data = transactions.Sum(a => a.Amount),
                Message = ""
            };
        }
        public async Task<Result<decimal>> TotalTransactionsInABank(Guid bankId)
        {
            var transactions = await transactionRepository.GetAllTransactions(a => a.Status == Status.Success && a.Account.BankId == bankId);
            return new Result<decimal>
            {
                Status = true,
                Data = transactions.Sum(a => a.Amount),
                Message = ""
            };
        }

        public async Task<Result<ICollection<TransactionDto>>> GetRecentTransactions()
        {
            var transactions = await transactionRepository.GetAllTransactions(a => !a.IsDeleted);
            int count = 0;
            var listTransactions = new List<TransactionDto>();
            foreach (var item in transactions)
            {
                if(count == 10)
                {
                    break;
                }
                listTransactions.Add(item.AsDto());
                count++;
            }
            return new Result<ICollection<TransactionDto>>
            {
                Data = listTransactions,
                Message = "Transactions",
                Status = true
            };
        }

        public async Task<Result<PagedList<TransactionDto>>> GetAllTransactions(PageRequest request)
        {
            var transactions = await transactionRepository.GetAllTransactions(a => !a.IsDeleted);
            var pagedTransactions = new PagedList<TransactionDto>
            {
                Items = transactions.Select(a => a.AsDto()).Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToList(),
                Page = request.Page,
                PageSize = request.PageSize,
                TotalItems = transactions.Count
            };
            return new Result<PagedList<TransactionDto>>
            {
                Data = pagedTransactions,
                Message = "Transactions",
                Status = true
            };
        }

        public async Task<Result<ICollection<TransactionDto>>> GetAllTransactions()
        {
            var transactions = await transactionRepository.GetAllTransactions(a => a.Status == Status.Success);
            return new Result<ICollection<TransactionDto>>
            {
                Status = true,
                Data = transactions.Select(a => a.AsDto()).ToList(),
                Message = ""
            };
        }

        public async Task<Result<PagedList<TransactionDto>>> GetAllTransactions(PageRequest request, Guid bankId)
        {
            var transactions = await transactionRepository.GetAllTransactions(a => !a.IsDeleted && a.Account.BankId == bankId);
            var pagedTransactions = new PagedList<TransactionDto>
            {
                Items = transactions.Select(a => a.AsDto()).Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToList(),
                Page = request.Page,
                PageSize = request.PageSize,
                TotalItems = transactions.Count
            };
            return new Result<PagedList<TransactionDto>>
            {
                Data = pagedTransactions,
                Message = "Transactions",
                Status = true
            };
        }
    }
}
