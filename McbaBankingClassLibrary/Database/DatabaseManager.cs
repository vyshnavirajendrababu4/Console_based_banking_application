using Microsoft.Data.SqlClient;

//Author: Kithmini De Silva - S4116079
public static class DatabaseManager
{
    public static void CreateTables(string connectionString)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        //Read the SQL file
        command.CommandText = File.ReadAllText("Sql/CreateTable.sql");

        command.ExecuteNonQuery();
    }
}
