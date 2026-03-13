using McbaBankingApplication.Models;
using Newtonsoft.Json;

//Author: Kithmini De Silva - S4116079
//References: Web Development Technologies Lab 3
public static class CustomerWebService
{
    public static async Task SeedCustomers(
        CustomerManager customerManager,
        LoginManager loginManager,
        AccountManager accountManager,
        TransactionManager transactionManager)
    {
        // Check if data already exists in the table
        if (customerManager.Any())
            return;

        const string url = "https://coreteaching01.csit.rmit.edu.au/~e103884/wdt/services/customers/";

        using var client = new HttpClient();
        var json = await client.GetStringAsync(url);

        //Json desrialization
        var customers = JsonConvert.DeserializeObject<List<Customer>>(json, new JsonSerializerSettings
        {
            DateFormatString = "dd/MM/yyyy hh:mm:ss tt"
        });

        if (customers == null || customers.Count == 0)
        {
            Console.WriteLine("No data retrieved from the web service.");
            return;
        }

        foreach (var customer in customers)
        {
            // Insert Customer data into DB
            customerManager.InsertCustomerDetails(customer);
            if (customer.Login != null)
            {
                //Insert Login details into DB
                loginManager.InsertLoginDetails(customer);
            }

            if (customer.Accounts != null)
            {
                foreach (var account in customer.Accounts)
                {
                    try
                    {
                        decimal balance = 0;

                        if (account.Transactions != null && account.Transactions.Count > 0)
                        {
                            foreach (var transactionDetails in account.Transactions)
                            {
                                balance += transactionDetails.Amount;
                            }
                        }
                        //Insert account details
                        accountManager.InsertAccountDetails(account, customer, balance);

                        if (account.Transactions != null)
                        {
                            // Insert all transactions
                            foreach (var transaction in account.Transactions)
                            {
                                if (transaction == null) continue;

                                string txnType = !string.IsNullOrWhiteSpace(transaction.TransactionType) ? transaction.TransactionType : "D";
                                int? destAcc = transaction.DestinationAccountNumber;
                                decimal amount = transaction.Amount;
                                DateTime time = transaction.TransactionTimeUtc != default ? transaction.TransactionTimeUtc : DateTime.UtcNow;
                                string comment = transaction.Comment ?? "";
                                //Insert transaction
                                transactionManager.InsertTransaction(transaction, account, txnType);
                            }
                        }


                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error inserting customer {customer.CustomerID}: {ex.Message}");
                    }
                }
            }
            Console.WriteLine("Data seeding successfully completed.");
        }
    }
}