using McbaBankingApplication.Models;
using McbaBankingClassLibrary.BusinessServices;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McbaBankingApplication;

public class MainMenu
{
    private readonly CustomerManager _customerManager;
    private readonly TransactionManager _transactionManager;
    private readonly AccountManager _accountManager;
    private readonly int _customerId;
    private readonly TransactionServicesFacade _transactionServicesFacade;

    //Dependency Injection (DI) using manual constructor injection
    public MainMenu(CustomerManager customerManager, TransactionManager transactionManager, AccountManager accountManager, int customerId, TransactionServicesFacade transactionServicesFacade)
    {
        _customerManager = customerManager;
        _transactionManager = transactionManager;
        _accountManager = accountManager;
        _customerId = customerId;
        //Facade services class
        _transactionServicesFacade = transactionServicesFacade;
    }

    public bool Run()
    {

        while (true)
        {
            PrintMenu();

            Console.Write("Enter an option: ");
            var input = Console.ReadLine();

            //Check the input validity
            if (!int.TryParse(input, out var option) || option < 1 || option > 6)
            {
                Console.WriteLine("Invalid input.");
                Console.WriteLine();
                continue;
            }

            switch (option)
            {
                case 1:
                    //Deposit Function
                    _transactionServicesFacade.DepositAmount(_transactionManager, _accountManager, _customerId);
                    break;
                case 2:
                    //Withdraw function
                    _transactionServicesFacade.Withdraw(_customerId);
                    break;
                case 3:
                    //Transfer functions
                    _transactionServicesFacade.TransferFunds(_customerId);
                    break;
                case 4:
                    //Print Statement Function
                    _transactionServicesFacade.AccountsMenu(_customerId, _accountManager, _transactionManager);
                    break;
                case 5:
                    //Logout function
                    Console.Clear();
                    return false;
                case 6:
                    //Exit Function
                    return true;
                default:
                    Console.WriteLine("Invalid input");
                    break;
            }
        }

    }

    private void PrintMenu()
    {
        //Main Menu
        string customername = _customerManager.GetCustomerNameByCustomerID(_customerId);
        Console.WriteLine('\n');
        Console.WriteLine("---" + customername + "---");
        Console.WriteLine(new string('=', 30));
        Console.WriteLine(
            """
        [1] Deposit
        [2] Withdraw
        [3] Transfer
        [4] My Statement
        [5] Logout
        [6] Exit

        """);
    }

}
