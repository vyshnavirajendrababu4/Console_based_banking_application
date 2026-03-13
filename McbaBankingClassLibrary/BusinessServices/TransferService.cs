using McbaBankingClassLibrary.BusinessServices.Patterns;

//Author: Kithmini De Silva - S4116079
namespace McbaBankingClassLibrary.BusinessServices;

//Service class for all the Transfer Functionalities
public class TransferService
{
    private readonly AccountManager _accountManager;
    private readonly TransactionManager _transactionManager;

    //Dependency Injection (DI) using manual constructor injection
    public TransferService(AccountManager accountManager, TransactionManager transactionManager)
    {
        _accountManager = accountManager;
        _transactionManager = transactionManager;
    }

    //Method to transfer funds
    public void TransferFunds(int customerId)
    {
        var accounts = _accountManager.GetAllCustomerAccounts(customerId);

        Console.WriteLine("\n--- Transfer ---");
        for (int i = 0; i < accounts.Count; i++)
        {
            var account = accounts[i];
            //Check the account type
            string accountType = account.AccountType == "C" ? "Checking" :
                     account.AccountType == "S" ? "Savings" : "Unknown";
            Console.WriteLine($"{i + 1}.  {accountType}\t{account.AccountNumber}\t${account.Balance:0.00}");
        }

        Console.Write("\nSelect an account: ");
        if (!int.TryParse(Console.ReadLine(), out int selectedIndex) || selectedIndex < 1 || selectedIndex > accounts.Count)
        {
            Console.WriteLine("Invalid selection.");
            return;
        }

        var fromAccount = accounts[selectedIndex - 1];
        // Get the available balance
        decimal availableBalance = _accountManager.CheckAvailableBalance(fromAccount);
        string type = fromAccount.AccountType == "C" ? "Checking" :
                     fromAccount.AccountType == "S" ? "Savings" : "Unknown";
        Console.WriteLine($"{type} {fromAccount.AccountNumber}, Balance: ${fromAccount.Balance:0.00}, Available Balance: ${availableBalance:0.00}");

        Console.Write("Enter destination account number: ");
        if (!int.TryParse(Console.ReadLine(), out int destinationAccountNumber))
        {
            Console.WriteLine("Invalid account number.");
            return;
        }

        // Check if the destination account number is same as the source account number
        if (destinationAccountNumber == fromAccount.AccountNumber)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Destination account cannot be the same account.");
            Console.ResetColor();
            return;
        }

        // Get Account Details by the destination account number
        var toAccount = _accountManager.GetAccountDetails(destinationAccountNumber);
        //Check if the account number is a valid one
        if (toAccount == null)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Destination account does not exist.");
            Console.ResetColor();
            return;
        }

        Console.Write("Enter amount: ");
        //Check if the withdrawal amount is valid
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

        decimal totalRequired = amount;

        // Get transaction count to see if the a service charge applies
        int txnCount = _transactionManager.GetTransactionCountForServiceCharge(fromAccount.AccountNumber);
        bool isServiceChargeApplies = txnCount >= 2;
        if (isServiceChargeApplies) totalRequired += 0.05m;


        //Check if account has enough funds
        if (!_accountManager.HasFunds(fromAccount, totalRequired))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Amount cannot be greater than available balance");
            Console.ResetColor();
            return;
        }

   
        //Source transaction
        var sourceTransaction = TransactionFactory.CreateDebitTransfer(fromAccount.AccountNumber, toAccount.AccountNumber, amount, comment);

        // Insert the Source Account transaction
        _transactionManager.InsertTransaction(sourceTransaction, fromAccount, sourceTransaction.TransactionType);
        
        //Update the source account balance
        fromAccount.Balance -= amount;

        //Update source account balance
        _accountManager.UpdateBalance(fromAccount.AccountNumber, fromAccount.Balance);

        //Destination transaction
        var destinationTransaction = TransactionFactory.CreateCreditTransfer(toAccount.AccountNumber, fromAccount.AccountNumber, amount, comment);

        // Insert the Destination Account transaction
        _transactionManager.InsertTransaction(destinationTransaction, toAccount, destinationTransaction.TransactionType);
        
        //Update Destination account balance
        toAccount.Balance += amount;
        _accountManager.UpdateBalance(toAccount.AccountNumber, toAccount.Balance);

        //Check if service charge applies
        if (isServiceChargeApplies)
        {
            fromAccount.Balance -= 0.05m;
            _accountManager.UpdateBalance(fromAccount.AccountNumber, fromAccount.Balance);
            var serviceChargeTransaction = TransactionFactory.CreateServiceChargeTransfer(fromAccount.AccountNumber, 0.05m, comment);

            //Insert service charge transaction
            _transactionManager.InsertTransaction(serviceChargeTransaction, fromAccount, serviceChargeTransaction.TransactionType);
        }

        Console.WriteLine($"\nTransfer of ${amount:0.00} successful, account balance is now ${fromAccount.Balance:0.00}");
    }
}
