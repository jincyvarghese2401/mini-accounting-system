# Mini Accounting System

A small double-entry accounting web application built with **ASP.NET Core MVC** and **SQL Server**.
I built it while learning ASP.NET Core, to practise MVC, ADO.NET, forms, validation and a little JavaScript.

## Features

- **Dashboard** – total assets, liabilities, income, expenses, net profit and recent entries
- **Accounts (chart of accounts)** – add, edit and delete accounts (Asset, Liability, Equity, Income, Expense)
- **Journal entries** – Journal, Payment and Receipt vouchers with automatic reference numbers (JV-0001, PV-0001 ...)
  - add or remove lines on the same page
  - live debit / credit totals
  - an entry can only be saved when **total debit = total credit**
  - view, edit, delete and filter by date or type
- **Reports** – Trial Balance, Account Ledger (with running balance), Profit & Loss, Balance Sheet. All can be filtered by date and printed.

## Technologies

| Area      | Used                                           |
|-----------|------------------------------------------------|
| Backend   | ASP.NET Core MVC (.NET 10), C#                 |
| Database  | SQL Server (LocalDB / Express), ADO.NET (`Microsoft.Data.SqlClient`) |
| Frontend  | Razor views, Bootstrap 5, a little JavaScript  |

## How to run

**You need:** the [.NET 10 SDK](https://dotnet.microsoft.com/download) and SQL Server
(SQL Server LocalDB comes with Visual Studio, or install the free SQL Server Express).

1. **Create the database.** Open `AccountingSoftware/Database/schema.sql` in
   SQL Server Management Studio (SSMS) or in Visual Studio
   (*View > SQL Server Object Explorer > right-click your server > New Query*), paste the script and click **Execute**.
2. *(Optional)* Run `AccountingSoftware/Database/sample-data.sql` the same way to load sample accounts and entries,
   so the reports are not empty.
3. **Check the connection string** in `AccountingSoftware/appsettings.json`.
   The default works with Visual Studio's LocalDB:
   ```json
   "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=accounting_db;Trusted_Connection=True;TrustServerCertificate=True;"
   ```
   For SQL Server Express use `Server=.\\SQLEXPRESS;` instead of `Server=(localdb)\\MSSQLLocalDB;`.
4. **Start the app:**
   ```
   cd AccountingSoftware
   dotnet run
   ```
   Then open the address shown in the terminal (for example `http://localhost:5072`).
   In Visual Studio you can also open `AccountingSoftware.sln` and press **F5**.

## Project structure

```
AccountingSoftware/
├── Controllers/   Home (dashboard), Accounts, Journal, Reports
├── DAL/           Data access classes: SQL queries with ADO.NET
├── Models/        Account, JournalEntry, report rows ...
├── ViewModels/    Models prepared for specific pages
├── Views/         Razor pages
├── Helpers/       Number and date formatting
├── Database/      schema.sql and sample-data.sql (SQL Server scripts)
└── wwwroot/       CSS and JavaScript (journal.js = journal entry form)
```

## How the accounting works

Every journal entry has two or more lines. Each line is either a **debit** or a **credit**, and the
total debit must equal the total credit. Entries are stored in the `transactions` table, one row per line,
with the same `reference` for all lines of one entry. The reports are built by adding up these lines per account.

| Account type | Increases with |
|--------------|----------------|
| Asset, Expense | Debit |
| Liability, Equity, Income | Credit |

## Ideas for the future

- User login
- Pagination and search on the lists
- Export reports to PDF / Excel
- Unit tests for the validation rules
- Move data access to Entity Framework Core
