using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using McbaBankingApplication.Models;

//Author: Vyshnavi Rajendrababu - S4106346

namespace McbaBankingClassLibrary.BusinessServices.Patterns
{
    public static class TransactionFactory
    {
        // this method is a factory method used to generate the Deposit structure which is used by the BussinessService classes.
        public static Transaction CreateDepositAmount(int accountNumber, decimal amount, string? comment) => new Transaction
        {
            AccountNumber = accountNumber,
            TransactionType = "D",
            DestinationAccountNumber = null,
            Amount = amount,
            TransactionTimeUtc = DateTime.UtcNow,
            Comment = string.IsNullOrWhiteSpace(comment) ? null : comment
        };

        // this method is a factory method used to generate the Withdraw structure which is used by the BussinessService classes.
        public static Transaction CreateWithdrawAmount(int accountNumber, decimal amount, string? comment) => new Transaction
        {
            AccountNumber = accountNumber,
            TransactionType = "W",
            DestinationAccountNumber = null,
            Amount = amount,
            TransactionTimeUtc = DateTime.UtcNow,
            Comment = string.IsNullOrWhiteSpace(comment) ? null : comment
        };

        // this method is a factory method used to generate the Debit transfer structure which is used by the BussinessService classes.
        public static Transaction CreateDebitTransfer(int fromAccount, int toAccount, decimal amount, string? comment) => new Transaction
        {
            AccountNumber = fromAccount,
            TransactionType = "T",
            DestinationAccountNumber = toAccount,
            Amount = amount,
            TransactionTimeUtc = DateTime.UtcNow,
            Comment = string.IsNullOrWhiteSpace(comment) ? null : comment
        };

        // this method is a factory method used to generate the Credit transfer structure which is used by the BussinessService classes.
        public static Transaction CreateCreditTransfer(int toAccount, int fromAccount, decimal amount, string? comment) => new Transaction
        {
            AccountNumber = toAccount,
            TransactionType = "T",
            DestinationAccountNumber = fromAccount,
            Amount = amount,
            TransactionTimeUtc = DateTime.UtcNow,
            Comment = string.IsNullOrWhiteSpace(comment) ? null : comment
        };

        // this method is a factory method used to generate the Service Charge transfer structure which is used by the BussinessService classes.
        public static Transaction CreateServiceChargeTransfer(int accountNumber, decimal fee, string? comment) => new Transaction
        {
            AccountNumber = accountNumber,
            TransactionType = "S",
            DestinationAccountNumber = null,
            Amount = fee,
            TransactionTimeUtc = DateTime.UtcNow,
            Comment = string.IsNullOrWhiteSpace(comment) ? null : comment
        };
    }
}
