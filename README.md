# s4116079-s4106346-a1

### Author Details
#### 1. Kithmini De Silva - S4116079
#### 2. Vyshnavi Rajendra babu - S4106346


### URL of your GitHub repository: https://github.com/rmit-wdt-s2-2025/s4116079-s4106346-a1

# MCBA Banking (Console) — README

**Language:** C# (.NET 8)  
**IDE:** Visual Studio 2022  
**Database:** SQL Server  
**DB Client Used:** Azure Data Studio

### async and await implementation
####

**Language:** C# (.NET 8)  
**IDE:** Visual Studio 2022  
**Database:** SQL Server  
**DB Client Used:** Azure Data Studio

---

## Overview

MCBA Banking is a **console** application that simulates core ATM/Internet-banking operations:

- Login / Logout / Exit
- **Deposit**, **Withdraw**, **Transfer** (between own accounts or to other users)
- **My Statement** with paging & export
- Business rules: transaction types, free-transaction allowance, **service charges**, UTC timestamps, display formatting, input validation
- Secure password verification using **PBKDF2 (Rfc2898DeriveBytes)** with memory zeroing
- **Design patterns**: Dependency Injection (manual / constructor-based) and **Factory Method**
- Async/await for non-blocking database I/O (where used)

---

## Project Structure

MainProject (McbaBankingApplication)
    |-Program.cs
    |-LoginMenu.cs
    |-MainMenu.cs
    |-appsettings.json

ClassLibrary (McbaBankingClassLibrary)
    |-Models/
        |-Customer.cs
        |- Account.cs
        |- Transaction.cs
        |-Login.cs

    |-Database/
        |-CustomerManager.cs
        |-TransactionManager.cs
        |-AccountManager.cs
        |-DatabaseManager.cs
        |-LoginManager.cs

    |-Services/
        |-CustomerWebService.cs

    |-Utilities/
        |-PasswordUtil.cs

    |-BusinessServices/
        |-Patterns
            |-TransactionFactory.cs
            |-TransactionServicesFacade.cs
        |-DepositService.cs
        |-TransactionTableService.cs
        |-TransferService.cs
        |-WithdrawService.cs

    |-Sql
        |-CreateTable.sql

## Getting Started

1. **Open in Visual Studio 2022** (Console, .NET 8).
2. Update `appsettings.json` with your SQL Server connection string under `BankingApplicationWebService`.
3. Run the program. On startup:
   - `DatabaseManager.CreateTables(...)` creates tables if missing.
   - `CustomerWebService.GetAndSeedCustomers(...)` seeds sample data.
4. Login with a seeded user, then use menu options:
   - `[1] Deposit` / `[2] Withdraw` / `[3] Transfer`
   - `[4] My Statement` (paged, `n/p/e/q`, export to Desktop)
   - `[5] Logout` → clears console and returns to the login prompt
   - `[6] Exit`   → prints **“Program ending.”** and terminates

> We used **Azure Data Studio** to inspect tables and data during development.

---

## Business Rules Implemented

- **Transaction types**  
  `D` (Deposit / credit), `W` (Withdraw / debit), `T` (Transfer; two rows, one per account), `S` (Service charge / debit)
- **Fees**  
  Withdraw = **$0.01**; outgoing Transfer = **$0.05**  
  First **2 chargeable** transactions per account are **free**. Deposits and incoming transfers **do not** consume the free allowance.
- **Validation**  
  Amount must be numeric, **> 0**, and **≤ 2 decimal places**; optional comment up to **30 chars**.
- **Transfers**  
  Source and destination must differ; create **two** `T` rows (one per account); fee (if any) as a separate `S` row.
- **Time**  
  Store **UTC** in DB; display in **local time**, format **DD/MM/YYYY hh:mm tt**.
- **Other**  
  No joint accounts, no interest, no government tax.

---

## Design Patterns

### Dependency Injection
A design pattern known as dependency injection enables a class to obtain its dependencies from outside sources instead of generating them internally. This encourages loose coupling.
- **Purpose:** Decoupling classes from the instantiation of their dependencies 
- **Advantage:** One advantage is that classes no longer have to use the new keyword to create their own dependencies. Instead, the dependencies are obtained via the constructor injection. 
- **Where:** `MainMenu.cs`, `WithdrawServices.cs`, `TransferService.cs`, wired in `Program.cs`.

	Program.cs: Sets up the dependencies

	```var customerManager = new CustomerManager(connectionString);
	var loginManager = new LoginManager(connectionString);
	var accountManager = new AccountManager(connectionString);
	....
	```
	Menu.cs: Obtain dependencies through constructor injection.
	```
	public MainMenu(CustomerManager customerManager, TransactionManager transactionManager, AccountManager accountManager, int customerId, TransactionServicesFacade transactionServicesFacade)
    {
        _customerManager = customerManager; 
        ......
	```
	WithdrawService.cs: Obtain dependencies through constructor injection.
	```
    public WithdrawService(AccountManager accountManager, TransactionManager transactionManager)..	
	```

	TransferService.cs: Obtain dependencies through constructor injection.
	```
    public TransferService(AccountManager accountManager, TransactionManager transactionManager)..
	```

### Facade Design Pattern
Facade is a Design Pattern which offers a streamlined interface to all the complex subsystems. A facade class is constructed to coordinate the internal logic rather than simply exposing all the classes and functions to the client. 
- **Purpose:** Separation of Concerns
- **Advantage:** 
Without allowing the main menu to instantiate or manage each service separately, the Facade Pattern makes it easier for the Menu to connect with service classes such as WithdrawService, TransferService, and others. 
- **Where:**
	
	TransactionServicesFacade.cs

	```
	public class TransactionServicesFacade
		{
			private readonly WithdrawService _withdrawService;
			private readonly TransferService _transferService;

			public TransactionServicesFacade(
				WithdrawService withdrawService...
	```
	MainMenu.cs
	```
	case 1:
         _transactionServicesFacade.DepositMoney(_transactionManager, _accountManager, _customerId);..
	```



### Factory Method (Transaction creation)
Factory Method is a creational design pattern that provides an interface for creating objects in a superclass, but allows subclasses to alter the type of objects that will be created.
- **Purpose:** consistent, centralized construction of `Transaction` objects for `D/W/T/S`.  
- **Advantage:** The Factory Method pattern decouples creation from usage, so clients depend on abstractions while a factory centralizes and standardizes object construction. This enforces invariants (defaults, validation, timestamps) and eliminates duplicated new logic. It also supports the Open/Closed Principle—new product types can be added without changing client code, improving testability and maintenance.
- **Where:** `Business_services/TransactionFactory.cs`.  
    public static class TransactionFactory
    {
    public static Transaction CreateDepositAmount(int accountNumber, decimal amount, string? comment) => new Transaction
    {
        AccountNumber = accountNumber,
        TransactionType = "D",
        DestinationAccountNumber = null,
        Amount = amount,
        TransactionTimeUtc = DateTime.UtcNow,
        Comment = string.IsNullOrWhiteSpace(comment) ? null : comment
    };....}
- **Used by:** `DepositFunctionality`, `WithdrawServices`, `TransferService`.

---

### Class Library Usage

A separate class library called McbaBankingClassLibrary was created to facilitate the separation of concern. 

Advantage: The created class library facilitated the modularity, grouping of similar functionalities and code together. This helped for modularity and code readability. And also helped for code reusability. 

Structure:
ClassLibrary (McbaBankingClassLibrary)
    |-Models/
        |-Customer.cs
        |- Account.cs
        |- Transaction.cs
        |-Login.cs

    |-Database/
        |-CustomerManager.cs
        |-TransactionManager.cs
        |-AccountManager.cs
        |-DatabaseManager.cs
        |-LoginManager.cs

    |-Services/
        |-CustomerWebService.cs

    |-Utilities/
        |-PasswordUtil.cs

    |-BusinessServices/
        |-Patterns
            |-TransactionFactory.cs
            |-TransactionServicesFacade.cs
        |-DepositService.cs
        |-TransactionTableService.cs
        |-TransferService.cs
        |-WithdrawService.cs

    |-Sql
        |-CreateTable.sql

### Async/Await

- **Where it was used**
Used in CustomerWebservice class to retriev customer data from the external API

CustomerWebservice.cs
```
public static async Task SeedCustomers(
        ...
    {
        ......

        const string url = .....

        ......
        var json = await client.GetStringAsync(url);
```

Program.cs
```
await CustomerWebService.SeedCustomers(customerManager, loginManager, accountManager, transactionManager);
```
- **Advantage**
This prevents the UI from lagging or freezing when waiting for the web service and prevents blocking the thread

---

## Database

**Tables:** `Customer`, `Account`, `[Transaction]`, `Login`  
- All transaction timestamps stored in **UTC**  
- Balances updated on each operation  
- Service charges recorded as standalone `S` transactions
- Tables will be created automatically when the program runs for the first time

Use **Azure Data Studio** to view/inspect data.

---


