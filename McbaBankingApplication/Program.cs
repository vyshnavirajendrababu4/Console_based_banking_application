using McbaBankingClassLibrary.BusinessServices;
using Microsoft.Extensions.Configuration;

//Get the configuration settings from the appsettings.json
var configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();

//Get the connection string
var connectionString = configuration.GetConnectionString("BankingApplicationWebService");

//Create tables based on the provided SQL file
DatabaseManager.CreateTables(connectionString);

var customerManager = new CustomerManager(connectionString);
var loginManager = new LoginManager(connectionString);
var accountManager = new AccountManager(connectionString);
var transactionManager = new TransactionManager(connectionString);
var withdrawService = new WithdrawService(accountManager, transactionManager);
var transferService = new TransferService(accountManager, transactionManager);

//Call the customer web service using asyn and await
await CustomerWebService.SeedCustomers(customerManager, loginManager, accountManager, transactionManager);

// Facade service class
var transactionServicesFacade = new TransactionServicesFacade(withdrawService, transferService);

//Call the login menu
LoginMenu.LoginMainMenu(loginManager, customerManager, transactionManager, accountManager, transactionServicesFacade);