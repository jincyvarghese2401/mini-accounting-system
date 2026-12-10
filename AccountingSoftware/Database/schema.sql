-- ============================================================
-- Mini Accounting System - database schema (SQL Server)
-- Run this file once in SQL Server Management Studio (SSMS)
-- or in Visual Studio > SQL Server Object Explorer > New Query.
-- It is safe to run again: existing tables are not touched.
-- ============================================================

IF DB_ID('accounting_db') IS NULL
    CREATE DATABASE accounting_db;
GO

USE accounting_db;
GO

-- Countries used in the account form drop-down
IF OBJECT_ID('dbo.country', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.country (
        id      INT IDENTITY(1,1) PRIMARY KEY,
        code    NVARCHAR(5)   NOT NULL UNIQUE,
        country NVARCHAR(100) NOT NULL
    );
END
GO

-- Chart of accounts
IF OBJECT_ID('dbo.account', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.account (
        id           INT IDENTITY(1,1) PRIMARY KEY,
        account_code NVARCHAR(20)  NOT NULL UNIQUE,
        account_name NVARCHAR(100) NOT NULL,
        account_type NVARCHAR(20)  NOT NULL,   -- Asset, Liability, Equity, Income, Expense
        country      NVARCHAR(5)   NULL
    );
END
GO

-- Journal lines. One journal entry = several rows sharing the same reference.
-- sign: 'D' = debit, 'C' = credit
IF OBJECT_ID('dbo.transactions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.transactions (
        id           INT IDENTITY(1,1) PRIMARY KEY,
        reference    NVARCHAR(30)  NOT NULL,
        tran_date    DATE          NOT NULL,
        account_code NVARCHAR(20)  NOT NULL,
        type         NVARCHAR(5)   NOT NULL,   -- JV, PV, RV
        narration    NVARCHAR(255) NULL,
        amount       DECIMAL(15,2) NOT NULL,
        sign         CHAR(1)       NOT NULL,
        CONSTRAINT fk_transactions_account
            FOREIGN KEY (account_code) REFERENCES dbo.account (account_code),
        CONSTRAINT chk_transactions_sign CHECK (sign IN ('D', 'C'))
    );

    CREATE INDEX idx_transactions_reference ON dbo.transactions (reference);
    CREATE INDEX idx_transactions_date ON dbo.transactions (tran_date);
END
GO

-- Countries (only the ones that are missing are added)
INSERT INTO dbo.country (code, country)
SELECT v.code, v.country
FROM (VALUES
    ('AE', 'United Arab Emirates'),
    ('SA', 'Saudi Arabia'),
    ('QA', 'Qatar'),
    ('KW', 'Kuwait'),
    ('OM', 'Oman'),
    ('BH', 'Bahrain'),
    ('IN', 'India'),
    ('PK', 'Pakistan'),
    ('GB', 'United Kingdom'),
    ('US', 'United States')
) AS v (code, country)
WHERE NOT EXISTS (SELECT 1 FROM dbo.country c WHERE c.code = v.code);
GO
