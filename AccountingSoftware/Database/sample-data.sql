-- ============================================================
-- Optional sample data so the reports are not empty (SQL Server).
-- Run AFTER schema.sql. Safe to run more than once.
-- ============================================================

USE accounting_db;
GO

INSERT INTO dbo.account (account_code, account_name, account_type, country)
SELECT v.account_code, v.account_name, v.account_type, v.country
FROM (VALUES
    ('1000', 'Cash in Hand',        'Asset',     'AE'),
    ('1100', 'Bank Account',        'Asset',     'AE'),
    ('1200', 'Accounts Receivable', 'Asset',     'AE'),
    ('1500', 'Office Equipment',    'Asset',     'AE'),
    ('2000', 'Accounts Payable',    'Liability', 'AE'),
    ('2100', 'Bank Loan',           'Liability', 'AE'),
    ('3000', 'Owner Capital',       'Equity',    'AE'),
    ('4000', 'Sales Revenue',       'Income',    'AE'),
    ('4100', 'Service Income',      'Income',    'AE'),
    ('5000', 'Rent Expense',        'Expense',   'AE'),
    ('5100', 'Salaries Expense',    'Expense',   'AE'),
    ('5200', 'Utilities Expense',   'Expense',   'AE')
) AS v (account_code, account_name, account_type, country)
WHERE NOT EXISTS (SELECT 1 FROM dbo.account a WHERE a.account_code = v.account_code);
GO

-- The journal lines are added only once
IF NOT EXISTS (SELECT 1 FROM dbo.transactions WHERE reference = 'JV-0001')
BEGIN
    INSERT INTO dbo.transactions (reference, tran_date, account_code, type, narration, amount, sign) VALUES
        -- JV-0001: owner puts money into the business
        ('JV-0001', '2026-01-02', '1100', 'JV', 'Opening capital deposited', 50000.00, 'D'),
        ('JV-0001', '2026-01-02', '3000', 'JV', 'Opening capital deposited', 50000.00, 'C'),
        -- JV-0002: buy equipment from the bank
        ('JV-0002', '2026-01-08', '1500', 'JV', 'Laptops and printer purchased', 15000.00, 'D'),
        ('JV-0002', '2026-01-08', '1100', 'JV', 'Laptops and printer purchased', 15000.00, 'C'),
        -- RV-0001: cash sales
        ('RV-0001', '2026-01-12', '1000', 'RV', 'Cash sales for the week', 12000.00, 'D'),
        ('RV-0001', '2026-01-12', '4000', 'RV', 'Cash sales for the week', 12000.00, 'C'),
        -- PV-0001: rent
        ('PV-0001', '2026-01-15', '5000', 'PV', 'Office rent for January', 3000.00, 'D'),
        ('PV-0001', '2026-01-15', '1100', 'PV', 'Office rent for January', 3000.00, 'C'),
        -- PV-0002: salaries
        ('PV-0002', '2026-01-28', '5100', 'PV', 'Staff salaries for January', 8000.00, 'D'),
        ('PV-0002', '2026-01-28', '1100', 'PV', 'Staff salaries for January', 8000.00, 'C'),
        -- RV-0002: service income received in the bank
        ('RV-0002', '2026-02-03', '1100', 'RV', 'Consulting fee received', 6000.00, 'D'),
        ('RV-0002', '2026-02-03', '4100', 'RV', 'Consulting fee received', 6000.00, 'C'),
        -- PV-0003: utilities paid in cash
        ('PV-0003', '2026-02-10', '5200', 'PV', 'Electricity and internet bill', 650.00, 'D'),
        ('PV-0003', '2026-02-10', '1000', 'PV', 'Electricity and internet bill', 650.00, 'C');
END
GO
