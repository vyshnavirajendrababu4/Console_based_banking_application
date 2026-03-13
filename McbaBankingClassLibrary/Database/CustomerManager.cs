using McbaBankingApplication.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Author: Vyshnavi Rajendra babu - S4106346
//References: Web Development Technologies Lab 3
public class CustomerManager
{
    private readonly string _connectionString;

    public CustomerManager(string connectionString)
    {
        _connectionString = connectionString;
    }

    //Check if any customer details are in the DB
    public bool Any()
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "select count(*) from Customer";

        var count = (int)command.ExecuteScalar()!;

        return count > 0;
    }

    //Insert customer details
    public void InsertCustomerDetails(Customer customer)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText =
            "insert into Customer (CustomerID, Name, Address, City, PostCode) values (@ID,@Name,@Address,@City,@PostCode)";
        command.Parameters.AddWithValue("ID", customer.CustomerID);
        command.Parameters.AddWithValue("Name", customer.Name);
        command.Parameters.AddWithValue("Address", (object)customer.Address ?? DBNull.Value);
        command.Parameters.AddWithValue("City", (object)customer.City ?? DBNull.Value);
        command.Parameters.AddWithValue("PostCode", (object)customer.PostCode ?? DBNull.Value);

        command.ExecuteNonQuery();
    }

    //Get customer name by customer ID
    public string? GetCustomerNameByCustomerID(int CustomerId)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        var command = new SqlCommand("SELECT Name FROM Customer WHERE CustomerID = @CustomerID", connection);
        command.Parameters.AddWithValue("@CustomerID", CustomerId);

        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            string name = reader["Name"].ToString();
            return name;
        }

        return null;
    }
}
