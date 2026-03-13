using McbaBankingApplication.Models;
using Microsoft.Data.SqlClient;

// Author: Kithmini De Silva - S4116079
public class AccountManager
{
    private readonly string _connectionString;

    public AccountManager(string connectionString)
    {
        _connectionString = connectionString;
    }

    // Insert Account Details
    public void InsertAccountDetails(Account account, Customer customer, decimal balance)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText =
            "insert into Account (AccountNumber, CustomerID, AccountType, Balance) values (@AccNo,@CustID,@Type,@Balance)";
        command.Parameters.AddWithValue("AccNo", account.AccountNumber);
        command.Parameters.AddWithValue("CustID", customer.CustomerID);
        command.Parameters.AddWithValue("Type", account.AccountType ?? "S");
        command.Parameters.AddWithValue("Balance", balance);

        command.ExecuteNonQuery();
    }

    //Update the Account Balance
    public void UpdateBalance(int accountNumber, decimal updatedBalance)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = "UPDATE Account SET Balance = @Balance WHERE AccountNumber = @AccountNumber";
        command.Parameters.AddWithValue("@Balance", updatedBalance);
        command.Parameters.AddWithValue("@AccountNumber", accountNumber);
        command.ExecuteNonQuery();
    }

    //Get all accounts for the customer ID
    public List<Account> GetAllCustomerAccounts(int customerId)
    {
        var accounts = new List<Account>();
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        var command = new SqlCommand("SELECT * FROM Account WHERE CustomerID = @CustomerID", connection);
        command.Parameters.AddWithValue("@CustomerID", customerId);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var account = new Account
            {
                AccountNumber = (int)reader["AccountNumber"],
                AccountType = reader["AccountType"].ToString(),
                CustomerID = Convert.ToInt32(reader["CustomerID"]),
                Balance = Convert.ToDecimal(reader["Balance"])
            };
            accounts.Add(account);
        }
        return accounts;
    }

    //Get Account details from the accountNumber
    public Account GetAccountDetails(int accountNumber)
    {
        const string query = "SELECT * FROM Account WHERE AccountNumber = @AccountNumber";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@AccountNumber", accountNumber);

        connection.Open();
        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            return new Account
            {
                AccountNumber = Convert.ToInt32(reader["AccountNumber"]),
                AccountType = reader["AccountType"].ToString(),
                CustomerID = Convert.ToInt32(reader["CustomerID"]),
                Balance = Convert.ToDecimal(reader["Balance"])
            };
        }

        return null;
    }

    //Get available balance for an account
    public decimal CheckAvailableBalance(Account account)
    {
        // Check if the account type is Checking
        if (account.AccountType == "C")
        {
            //CHhecking accounts can overdraft upto -500
            return account.Balance + 500;
        }
        return account.Balance;
    }

    // Check if sufficient funds are there in the account
    public bool HasFunds(Account account, decimal withdrawalAmount)
    {
        // Get the available Balance
        decimal balance = account.Balance;

        // Calculate the overdraft amount
        // Overdraft amount for Checking Account: -500
        //Overfraft amount for Saving Account: 0
        decimal minimumAllowedBalance = account.AccountType == "C" ? -500 : 0;

        //Calculate the new balance
        decimal newBalance = balance - withdrawalAmount;

        return newBalance >= minimumAllowedBalance;
    }
}