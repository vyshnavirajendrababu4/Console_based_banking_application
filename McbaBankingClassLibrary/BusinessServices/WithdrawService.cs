using McbaBankingClassLibrary.BusinessServices.Patterns;


//Author: Kithmini De Silva - S4116079

//Withdrawal services
public class WithdrawService
{
    private readonly AccountManager _accountManager;
    private readonly TransactionManager _transactionManager;

    //Dependency Injection (DI) using manual constructor injection
    public WithdrawService(AccountManager accountManager, TransactionManager transactionManager)
    {
        _accountManager = accountManager;
        _transactionManager = transactionManager;
    }

    //Withdraw method
    public void Withdraw(int customerId)
    {
        var accounts = _accountManager.GetAllCustomerAccounts(customerId);
        Console.WriteLine("\n--- Withdraw ---");

        for (int i = 0; i < accounts.Count; i++)
        {
            var withdrawAccount = accounts[i];
            //Check the account type
            string accountType = withdrawAccount.AccountType == "C" ? "Checking" :
                     withdrawAccount.AccountType == "S" ? "Savings" : "Unknown";
            Console.WriteLine($"{i + 1}.  {accountType}\t{withdrawAccount.AccountNumber}\t${withdrawAccount.Balance:0.00}");
        }

        Console.Write("\nSelect an account: ");
        if (!int.TryParse(Console.ReadLine(), out int selection) || selection < 1 || selection > accounts.Count)
        {
            Console.WriteLine("Invalid selection.");
            return;
        }

        var account = accounts[selection - 1];
        //Check available balance
        decimal availableBalance = _accountManager.CheckAvailableBalance(account);
        string type = account.AccountType == "C" ? "Checking" :
                     account.AccountType == "S" ? "Savings" : "Unknown";
        Console.WriteLine($"{type} {account.AccountNumber}, Balance: ${account.Balance:0.00}, Available Balance: ${availableBalance:0.00}");

        Console.Write("Enter amount: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0 || decimal.Round(amount, 2) != amount)
        {
            //Check if the amount has only two decimal places
            if (decimal.Round(amount, 2) != amount)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Amount cannot have more than 2 decimal places");
                Console.ResetColor();
                return;
            }
            else if (amount == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Amount cannot be zero.");
                Console.ResetColor();
                return;
            }
            else if (amount < 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Amount cannot be negative.");
                Console.ResetColor();
                return;
            }
            else
            {
                Console.WriteLine("Invalid amount.");
                return;
            }
        }

        int transactionCount = _transactionManager.GetTransactionCountForServiceCharge(account.AccountNumber);
        decimal totalRequired = amount;
        bool isServiceChargeApplies = transactionCount >= 2;
        if (isServiceChargeApplies) totalRequired += 0.01m;

        if (!_accountManager.HasFunds(account, totalRequired))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Amount cannot be greater than available balance");
            Console.ResetColor();
            return;
        }

        Console.Write("Enter comment (q to quit, max length 30): ");
        string? commentInput = Console.ReadLine();

        if (commentInput?.Trim().ToLower() == "q") return;

        string? comment = string.IsNullOrWhiteSpace(commentInput) ? null : commentInput.Trim();
        // Validdate the comment length
        if (comment?.Length > 30)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Comment exceeded maximum length");
            Console.ResetColor();
            return;
        }

        // Calculate the balance after withdrawal
        account.Balance -= amount;

        // Update the balance in the account
        _accountManager.UpdateBalance(account.AccountNumber, account.Balance);

        //Withdrawal Transaction
        var withdrawalTransaction = TransactionFactory.CreateWithdrawAmount(account.AccountNumber, amount, comment);

        // Insert Withdrawal transaction to the DB
        _transactionManager.InsertTransaction(withdrawalTransaction, account, withdrawalTransaction.TransactionType);

        //Calculate if any service charge applies
        if (isServiceChargeApplies)
        {
            account.Balance -= 0.01m;
            _accountManager.UpdateBalance(account.AccountNumber, account.Balance);

            //Service charge transaction
            var serviceChargeTransaction = TransactionFactory.CreateServiceChargeTransfer(account.AccountNumber, 0.01m, comment);

            //Insert Service charge transaction to the DB
            _transactionManager.InsertTransaction(serviceChargeTransaction, account, serviceChargeTransaction.TransactionType);
        }

        Console.WriteLine($"\nWithdraw of ${amount} successful, account balance is now ${account.Balance:0.00}");
    }

}
