using System.Data;
using AccountingSoftware.Models;
using Microsoft.Data.SqlClient;

namespace AccountingSoftware.DAL;

public class JournalDAL : BaseDAL
{
    public JournalDAL(IConfiguration configuration) : base(configuration) { }

    /// <summary>List of journal entries (one row per reference), newest first.</summary>
    public List<JournalSummary> GetEntries(DateTime? from, DateTime? to, string? type)
    {
        var sql = @"
            SELECT reference,
                   type,
                   MIN(tran_date) AS entry_date,
                   MIN(NULLIF(narration, '')) AS narration,
                   SUM(CASE WHEN sign = 'D' THEN amount ELSE 0 END) AS total
            FROM transactions
            WHERE 1 = 1";

        using var con = CreateConnection();
        using var cmd = new SqlCommand();
        cmd.Connection = con;

        if (from.HasValue)
        {
            sql += " AND tran_date >= @from";
            cmd.Parameters.AddWithValue("@from", from.Value.Date);
        }
        if (to.HasValue)
        {
            sql += " AND tran_date <= @to";
            cmd.Parameters.AddWithValue("@to", to.Value.Date);
        }
        if (!string.IsNullOrEmpty(type))
        {
            sql += " AND type = @type";
            cmd.Parameters.AddWithValue("@type", type);
        }

        sql += " GROUP BY reference, type ORDER BY MIN(tran_date) DESC, reference DESC";
        cmd.CommandText = sql;
        con.Open();

        var list = new List<JournalSummary>();
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            list.Add(new JournalSummary
            {
                Reference = dr["reference"].ToString() ?? "",
                Type = dr["type"].ToString() ?? "",
                Date = Convert.ToDateTime(dr["entry_date"]),
                Narration = ReadString(dr, "narration"),
                Amount = Convert.ToDecimal(dr["total"])
            });
        }
        return list;
    }

    /// <summary>Loads one journal entry with all its lines. Returns null when not found.</summary>
    public JournalEntry? GetByReference(string reference)
    {
        using var con = CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT t.type, t.tran_date, t.account_code, a.account_name, t.narration, t.amount, t.sign
            FROM transactions t
            LEFT JOIN account a ON a.account_code = t.account_code
            WHERE t.reference = @reference
            ORDER BY t.id", con);
        cmd.Parameters.AddWithValue("@reference", reference);
        con.Open();

        JournalEntry? entry = null;
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            if (entry == null)
            {
                entry = new JournalEntry
                {
                    Reference = reference,
                    Type = dr["type"].ToString() ?? "",
                    Date = Convert.ToDateTime(dr["tran_date"])
                };
            }

            decimal amount = Convert.ToDecimal(dr["amount"]);
            bool isDebit = dr["sign"].ToString() == "D";

            entry.Lines.Add(new JournalLine
            {
                AccountCode = dr["account_code"].ToString() ?? "",
                AccountName = ReadString(dr, "account_name"),
                Narration = ReadString(dr, "narration"),
                Debit = isDebit ? amount : 0,
                Credit = isDebit ? 0 : amount
            });
        }
        return entry;
    }

    /// <summary>
    /// Saves an entry. A new entry gets an automatic reference (JV-0001, PV-0002 ...).
    /// When isEdit is true the old lines are deleted and replaced.
    /// Everything runs in one database transaction, so an entry is never saved half way.
    /// </summary>
    public string Save(JournalEntry entry, bool isEdit)
    {
        using var con = CreateConnection();
        con.Open();
        using var tx = con.BeginTransaction();

        try
        {
            string reference;
            if (isEdit)
            {
                reference = entry.Reference!;
                DeleteLines(reference, con, tx);
            }
            else
            {
                reference = GenerateReference(entry.Type, con, tx);
            }

            foreach (var line in entry.Lines)
            {
                bool isDebit = line.Debit > 0;

                using var cmd = new SqlCommand(@"
                    INSERT INTO transactions (reference, tran_date, account_code, type, narration, amount, sign)
                    VALUES (@reference, @date, @account, @type, @narration, @amount, @sign)", con, tx);
                cmd.Parameters.AddWithValue("@reference", reference);
                cmd.Parameters.AddWithValue("@date", entry.Date.Date);
                cmd.Parameters.AddWithValue("@account", line.AccountCode);
                cmd.Parameters.AddWithValue("@type", entry.Type);
                cmd.Parameters.AddWithValue("@narration", string.IsNullOrWhiteSpace(line.Narration) ? DBNull.Value : line.Narration.Trim());

                // Money column is DECIMAL(15,2), so the parameter is declared with the same size
                var amountParameter = cmd.Parameters.Add("@amount", SqlDbType.Decimal);
                amountParameter.Precision = 15;
                amountParameter.Scale = 2;
                amountParameter.Value = isDebit ? line.Debit : line.Credit;

                cmd.Parameters.AddWithValue("@sign", isDebit ? "D" : "C");
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
            return reference;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public void Delete(string reference)
    {
        using var con = CreateConnection();
        con.Open();
        using var tx = con.BeginTransaction();
        DeleteLines(reference, con, tx);
        tx.Commit();
    }

    private static void DeleteLines(string reference, SqlConnection con, SqlTransaction tx)
    {
        using var cmd = new SqlCommand("DELETE FROM transactions WHERE reference = @reference", con, tx);
        cmd.Parameters.AddWithValue("@reference", reference);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Next number for this type, for example JV-0001 then JV-0002.</summary>
    private static string GenerateReference(string type, SqlConnection con, SqlTransaction tx)
    {
        string prefix = type + "-";

        using var cmd = new SqlCommand(@"
            SELECT COALESCE(MAX(TRY_CAST(SUBSTRING(reference, @start, LEN(reference)) AS INT)), 0) + 1
            FROM transactions
            WHERE type = @type AND reference LIKE @pattern", con, tx);
        cmd.Parameters.AddWithValue("@start", prefix.Length + 1);
        cmd.Parameters.AddWithValue("@type", type);
        cmd.Parameters.AddWithValue("@pattern", prefix + "%");

        int next = Convert.ToInt32(cmd.ExecuteScalar());
        return prefix + next.ToString("D4");
    }
}
