using McbaBankingApplication.Models;
using Microsoft.Data.SqlClient;

//Author: Kithmini De Silva - S4116079
public class TransactionManager
{
    private readonly string _connectionString;

    public TransactionManager(string connectionString)
    {
        _connectionString = connectionString;
    }

    //Insert Transactions
    public void InsertTransaction(Transaction transaction, Account account, String transactionType)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText =
            "insert into [Transaction] (AccountNumber, TransactionType, DestinationAccountNumber, Amount, TransactionTimeUtc, Comment) values (@AccNo,@Type,@Dest,@Amount,@Time,@Comment)";
        command.Parameters.AddWithValue("AccNo", account.AccountNumber);
        command.Parameters.AddWithValue("Type", transactionType);
        command.Parameters.AddWithValue("Dest", (object)transaction.DestinationAccountNumber ?? DBNull.Value);
        command.Parameters.AddWithValue("Amount", transaction.Amount);
        command.Parameters.AddWithValue("Time", transaction.TransactionTimeUtc);
        command.Parameters.AddWithValue("Comment", (object)transaction.Comment ?? DBNull.Value);

        command.ExecuteNonQuery();
    }

    //Get the non free transaction count
    public int GetTransactionCountForServiceCharge(int accountNumber)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
        SELECT COUNT(*) FROM [Transaction]
        WHERE AccountNumber = @AccountNumber AND TransactionType IN ('W', 'T')";
        command.Parameters.AddWithValue("@AccountNumber", accountNumber);

        return (int)command.ExecuteScalar();
    }

    //Get Transactions by account number
    public List<Transaction> GetTransactionsByAccountNumber(int accountNumber)
    {
        var list = new List<Transaction>();

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT TransactionID,
                   TransactionType,
                   DestinationAccountNumber,
                   AccountNumber,
                   Amount,
                   TransactionTimeUtc,
                   Comment
            FROM dbo.[Transaction]
            WHERE AccountNumber = @AccNo
            ORDER BY TransactionTimeUtc DESC, TransactionID DESC;";
        command.Parameters.AddWithValue("AccNo", accountNumber);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Transaction
            {
                TransactionID = reader.GetInt32(0),
                TransactionType = reader.GetString(1),
                DestinationAccountNumber = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2),
                AccountNumber = reader.GetInt32(3),
                Amount = reader.GetDecimal(4),
                TransactionTimeUtc = DateTime.SpecifyKind(reader.GetDateTime(5), DateTimeKind.Utc),
                Comment = reader.IsDBNull(6) ? null : reader.GetString(6)
            });
        }

        return list;
    }

}