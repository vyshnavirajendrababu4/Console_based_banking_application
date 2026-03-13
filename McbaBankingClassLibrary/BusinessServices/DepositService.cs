using McbaBankingApplication.Models;
using McbaBankingClassLibrary.BusinessServices.Patterns;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Author: Vyshnavi Rajendrababu - S4106346
namespace McbaBankingClassLibrary.BusinessServices
{
    public class DepositService
    {
        /// DepositMoney method takes in the transfer, account database managers and customerID as input parameters 
        /// and performs the Deposit functionality.
        public static void DepositAmount(TransactionManager transactionManager, AccountManager accountManager, int customerId)
        {
            var accounts = accountManager.GetAllCustomerAccounts(customerId);
            Console.WriteLine();
            Console.WriteLine("--- Deposit ---");
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");

            // For displaying the present customer's accounts (saving account and checking account)
            for (int i = 0; i < accounts.Count; i++)
            {
                var a = accounts[i];
                var accountType = a.AccountType?.ToUpperInvariant() == "S" ? "Savings"
                             : a.AccountType?.ToUpperInvariant() == "C" ? "Checking"
                             : a.AccountType ?? "?";
                Console.WriteLine($"{i + 1}.  {accountType}\t{a.AccountNumber}\t{a.Balance,10:C2}");
            }
            Console.WriteLine();

            // for selecting an account and validating the inputs entered
            Console.Write("Select an account: ");
            var selectedOption = Console.ReadLine();
            if (!int.TryParse(selectedOption, out var selection) ||
                selection < 1 || selection > accounts.Count)
            {
                Console.WriteLine("Invalid input.");
                return;
            }
            var account = accounts[selection - 1];

            // once the correct option is selected, the balance details are printed as below.
            var accountType_name = account.AccountType?.ToUpperInvariant() == "S" ? "Savings"
                               : account.AccountType?.ToUpperInvariant() == "C" ? "Checking"
                               : account.AccountType ?? "?";
            Console.WriteLine($"{accountType_name} {account.AccountNumber}, Balance: {account.Balance:C2}, Available Balance: {account.Balance:C2}");

            // Reading the entered amount.
            Console.Write("Enter amount: ");
            var enteredAmount = Console.ReadLine();

            // checks whether the entered value is in numbers.
            if (!decimal.TryParse(enteredAmount, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount))
            {
                Console.WriteLine("Invalid input.");
                return;
            }
            // checks whether the entered value is zero.
            if (amount == 0m)
            {
                Console.WriteLine("Amount cannot be zero.");
                return;
            }
            // checks whether the entered value is negative.
            if (amount < 0m)
            {
                Console.WriteLine("Amount cannot be negative.");
                return;
            }
            // checks whether the entered value has more than two decimal places.
            if (HasMoreThan2DecimalPlaces(amount))
            {
                Console.WriteLine("Amount cannot have more than 2 decimal places.");
                return;
            }

            // reading the comments for the amount deposited
            Console.Write("Enter comment (q to quit, max length 30): ");
            var commentEntered = Console.ReadLine()?.Trim();
            if (commentEntered?.Trim().ToLower() == "q") return;
          
            // validating the comment entered.
            if (!string.IsNullOrEmpty(commentEntered) && commentEntered.Length > 30)
            {
                Console.WriteLine("Comment too long (max 30).");
                return;
            }

            // Using the factory design pattern to create the transaction structure.
            var depositTransaction = TransactionFactory.CreateDepositAmount(account.AccountNumber, amount, commentEntered);

            // triggering the transfermanager method to insert the transaction into the transaction table of the selected account in the database.
            transactionManager.InsertTransaction(depositTransaction, account, "D");
            
            // updating the balance value locally to show the new balance right away.
            account.Balance += amount;
            account.Transactions ??= new List<Transaction>();
            account.Transactions.Add(depositTransaction);
            accountManager.UpdateBalance(depositTransaction.AccountNumber, account.Balance);

            // After the completion of the Deposit functionality the line will be printed.
            Console.WriteLine($"Deposit of {amount:C2} successful, account balance is now {account.Balance:C2}");
        }

        // method checks whether the given decimal value has two or less decimal places.
        private static bool HasMoreThan2DecimalPlaces(decimal value)
        {
            return decimal.Round(value, 2) != value;
        }
    }


}

