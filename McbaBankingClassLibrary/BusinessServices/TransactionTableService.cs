using McbaBankingApplication.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;

//Author: Vyshnavi Rajendrababu - S4106346
public class TransactionsTableService
    {
        // to set the color for the amount value in the table.
        private const bool UseColor = true;

        // the below method displays the menu to select the account to which the present customer wants to view the statement.
        public static void AccountsMenu(int customerId, AccountManager accountManager, TransactionManager transactionManager)
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");
            var accountsAvailable = accountManager.GetAllCustomerAccounts(customerId) ?? new List<Account>();

            // if we have only one account for the present customer, we skip the menu part.
            if (accountsAvailable.Count == 1)
            {
                var single = accountsAvailable[0];
                single.Transactions ??= new List<Transaction>();
                PrintStatementTable(single, transactionManager);
                return;
            }

            // Menu part will be displayed if the present customer has 2 accounts(according to the bussiness rules).
            Console.WriteLine("\n--- My Statement ---");
            for (int i = 0; i < accountsAvailable.Count; i++)
            {
                var a = accountsAvailable[i];
                Console.WriteLine($"{i + 1}.  {AccountTypeNameConversion(a.AccountType)}\t{a.AccountNumber}\t{a.Balance,10:C2}");
            }

            Console.Write("\nSelect an account: ");
            var input = Console.ReadLine();

            // validatinmg the entered input value.
            if (!int.TryParse(input, out var choice) || choice < 1 || choice > accountsAvailable.Count)
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            var selectedAccount = accountsAvailable[choice - 1];
            selectedAccount.Transactions ??= new List<Transaction>();
            //EnsureTransactionsInitialized(selected);
            PrintStatementTable(selectedAccount, transactionManager);
        }

        // method to convert the account type stored as characters in the database to the proper values to display in the transaction table.
        private static string AccountTypeNameConversion(string code) =>
            (code ?? "").ToUpperInvariant() switch
            {
                "S" => "Savings",
                "C" => "Checking",
                _ => code ?? "?"
            };

        // method to convert the transaction type stored as characters in the database to the proper values to display in the transaction table.
        private static string AccountTypeConversion(string? t) =>
        (t ?? "").ToUpperInvariant() switch
        {
            "D" => "Deposit",
            "W" => "Withdraw",
            "T" => "Transfer",
            "S" => "Service Charge",
            _ => t ?? "?"
        };

        // method to send the database query to get the selected account transactions.
        public static List<Transaction> GetTransactionsForSelectedAccount(Account account, TransactionManager transactionManager)
        => transactionManager.GetTransactionsByAccountNumber(account.AccountNumber);

        // method prints the transaction table with all the details.
        public static void PrintStatementTable(Account account, TransactionManager transactionManager)
        {
            const int table_rows = 4;
            int currentPage = 0;

            // below code lines are used to format the amount value with '$' at front.
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");

            var transactions = GetTransactionsForSelectedAccount(account, transactionManager)
                .OrderByDescending(t => t.TransactionTimeUtc)
                .ToList();

            Console.WriteLine($"\n{AccountTypeNameConversion(account.AccountType)} - Account {account.AccountNumber}, " +
                              $"Balance: {account.Balance:C2}, Available Balance: {account.Balance:C2}\n");

            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions for this account.");
                return;
            }
            // the transactions are printed below by fetching each one at a time using loop.
            while (true)
            {
                Console.WriteLine($"Transaction History for Account: {account.AccountNumber}");
                Console.WriteLine(new string('-', 115));
                Console.WriteLine($"{"ID",-6} {"Type",-15} {"Account Number",-20} {"Destination",-15} {"Amount",-11} {"Time",-20} {"Comment"}");
                Console.WriteLine(new string('-', 115));

                var totalPages = (transactions.Count + table_rows - 1) / table_rows;
                var pageItems = transactions.Skip(currentPage * table_rows).Take(table_rows).ToList();

                foreach (var tx in pageItems)
                {
                    var idPart = $"{tx.TransactionID,-6}";
                    var typePart = $"{AccountTypeConversion(tx.TransactionType),-15}";
                    var accPart = $"{tx.AccountNumber,-20}";
                    var destPart = $"{(tx.DestinationAccountNumber?.ToString() ?? "n/a"),-15}";
                    var timePart = tx.TransactionTimeUtc.ToLocalTime().ToString("dd/MM/yyyy hh:mm tt", CultureInfo.InvariantCulture);
                    var timePad = $"{timePart,-20}";
                    var comment = tx.Comment ?? "";

                    Console.Write($"{idPart} {typePart} {accPart} {destPart} ");

                    bool isCredit = string.Equals(tx.TransactionType, "D", StringComparison.OrdinalIgnoreCase);
                    bool isDebit = !isCredit;

                    if (UseColor)
                    {
                        var previous = Console.ForegroundColor;
                        Console.ForegroundColor = isCredit ? ConsoleColor.Green : ConsoleColor.Red;
                        Console.Write($"{tx.Amount.ToString("C", CultureInfo.CurrentCulture),-11}");
                        Console.ForegroundColor = previous;
                    }
                    else
                    {
                        Console.Write($"{tx.Amount.ToString("C", CultureInfo.CurrentCulture),-11}");
                    }

                    Console.WriteLine($" {timePad} {comment}");
                }

                Console.WriteLine($"Page {currentPage + 1} of {totalPages}\n");
                Console.WriteLine("Options: n (next page) | p (previous page) | e (export) | q (quit)");

                Console.Write("Choose an option: ");
                var input = Console.ReadLine();

                if (string.Equals(input, "N", StringComparison.OrdinalIgnoreCase))
                {
                    if ((currentPage + 1) * table_rows < transactions.Count) currentPage++;
                }
                else if (string.Equals(input, "P", StringComparison.OrdinalIgnoreCase))
                {
                    if (currentPage > 0) currentPage--;
                }
                else if (string.Equals(input, "E", StringComparison.OrdinalIgnoreCase))
                {
                    ExportToTextFile(account, transactions);
                }
                else if (string.Equals(input, "Q", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }
            }
        }

        // method exports all the transactions of the account into a text file and save it in the desktop folder.
        public static void ExportToTextFile(Account account, List<Transaction> transactions)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Transaction History for Account: {account.AccountNumber}");
            sb.AppendLine(new string('-', 80));
            sb.AppendLine($"{"ID",-5} {"Type",-6} {"Account#",-10} {"Dest#",-10} {"Amount",-10} {"Time",-20} {"Comment",-20}");
            sb.AppendLine(new string('-', 80));

            foreach (var tx in transactions.OrderByDescending(t => t.TransactionTimeUtc))
            {
                string formattedTime = tx.TransactionTimeUtc
                    .ToLocalTime()
                    .ToString("dd/MM/yyyy hh:mm tt", CultureInfo.InvariantCulture);

                sb.AppendLine($"{tx.TransactionID,-5} {tx.TransactionType,-6} {tx.AccountNumber,-10} " +
                              $"{tx.DestinationAccountNumber?.ToString() ?? "-",-10} " +
                              $"{tx.Amount,-10:C} {formattedTime,-20} {tx.Comment ?? "-",-20}");
            }

            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string filename = $"TransactionHistory_Account_{account.AccountNumber}.txt";
            string filePath = Path.Combine(desktopPath, filename);

            File.WriteAllText(filePath, sb.ToString());
            Console.WriteLine($"\nExported to {filePath}");
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }
}