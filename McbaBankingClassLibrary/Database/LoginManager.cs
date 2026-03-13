using McbaBankingApplication.Models;
using Microsoft.Data.SqlClient;

// Author: Vyshnavi Rajendra babu - S4106346
public class LoginManager
{
    private readonly string _connectionString;

    public LoginManager(string connectionString)
    {
        _connectionString = connectionString;
    }

    //Insert login details to the DB
    public void InsertLoginDetails(Customer customer)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText =
            "insert into Login (LoginID, CustomerID, PasswordHash) VALUES (@LoginID,@CustomerID,@PasswordHash)";
        command.Parameters.AddWithValue("LoginID", customer.Login.LoginID);
        command.Parameters.AddWithValue("CustomerID", customer.CustomerID);
        command.Parameters.AddWithValue("PasswordHash", customer.Login.PasswordHash);

        command.ExecuteNonQuery();
    }

    // Get the password hash
    public string GetHashedPassword(string loginId)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        string query = "SELECT PasswordHash FROM Login WHERE LoginID = @loginId";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@loginId", loginId);

        var result = command.ExecuteScalar();
        return result as string;
    }

    //Get customer id from login id
    public int? GetCustomerId(string loginId)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        var command = new SqlCommand(
            "SELECT CustomerID FROM Login WHERE LoginID = @LoginID", connection);
        command.Parameters.AddWithValue("@LoginID", loginId);

        var result = command.ExecuteScalar();
        return result != null ? (int?)result : null;
    }
}