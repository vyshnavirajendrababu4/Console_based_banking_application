using McbaBankingApplication;
using McbaBankingClassLibrary.BusinessServices;

// Author: Vyshnavi Rajendra babu - S4106346
public class LoginMenu
{
    public static void LoginMainMenu(
        LoginManager loginManager,
        CustomerManager customerManager,
        TransactionManager transactionManager,
        AccountManager accountManager,
        TransactionServicesFacade transactionServicesFacade)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Welcome to the MCBA Banking System\n");
            Console.Write("Enter Login ID: ");
            string loginId = Console.ReadLine() ?? "";

            Console.Write("Enter Password: ");
            var securePassword = PasswordUtil.ReadPassword();

            // Fetch hashed password from DB
            var storedHash = loginManager.GetHashedPassword(loginId);

            if (storedHash == null)
            {
                Console.WriteLine("\nLogin failed. Invalid Login ID.\nPress any key to try again...");
                Console.ReadKey();
                continue;
            }

            // Verify using PBKDF2
            bool success = PasswordUtil.VerifyPassword(securePassword, storedHash);

            if (success)
            {
                Console.Clear();
                Console.WriteLine("Login successful!");
                int customerId = (int)loginManager.GetCustomerId(loginId);
                var toExit = new MainMenu(
                    customerManager, transactionManager, accountManager,
                    customerId, transactionServicesFacade
                ).Run();

                if (toExit)
                {
                    Console.WriteLine("Program ended.");
                    return;
                }
            }
            else
            {
                Console.WriteLine("\nLogin failed. Incorrect password.\nPress any key to try again...");
                Console.ReadKey();
            }

            // Zero memory for security
            securePassword.Dispose();
        }
    }
}