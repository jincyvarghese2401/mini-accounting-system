using AccountingSoftware.Models;
using Microsoft.Data.SqlClient;

namespace AccountingSoftware.DAL;

public class ReportDAL : BaseDAL
{
    public ReportDAL(IConfiguration configuration) : base(configuration) { }

    /// <summary>
    /// Total debit and total credit of every account for the given period.
    /// Trial Balance, Profit &amp; Loss, Balance Sheet and the Dashboard are all built from this.
    /// </summary>
    public List<TrialBalanceRow> GetAccountTotals(DateTime? from, DateTime? to)
    {
        var sql = @"
            SELECT a.account_code, a.account_name, a.account_type,
                   COALESCE(SUM(CASE WHEN t.sign = 'D' THEN t.amount END), 0) AS debit,
                   COALESCE(SUM(CASE WHEN t.sign = 'C' THEN t.amount END), 0) AS credit
            FROM account a
            LEFT JOIN transactions t ON t.account_code = a.account_code";

        using var con = CreateConnection();
        using var cmd = new SqlCommand();
        cmd.Connection = con;

        // Date filters go in the JOIN so accounts without activity are still returned
        if (from.HasValue)
        {
            sql += " AND t.tran_date >= @from";
            cmd.Parameters.AddWithValue("@from", from.Value.Date);
        }
        if (to.HasValue)
        {
            sql += " AND t.tran_date <= @to";
            cmd.Parameters.AddWithValue("@to", to.Value.Date);
        }

        sql += " GROUP BY a.account_code, a.account_name, a.account_type ORDER BY a.account_code";
        cmd.CommandText = sql;
        con.Open();

        var list = new List<TrialBalanceRow>();
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            list.Add(new TrialBalanceRow
            {
                Code = dr["account_code"].ToString() ?? "",
                Name = dr["account_name"].ToString() ?? "",
                Type = dr["account_type"].ToString() ?? "",
                Debit = Convert.ToDecimal(dr["debit"]),
                Credit = Convert.ToDecimal(dr["credit"])
            });
        }
        return list;
    }

    /// <summary>Balance (debit minus credit) of one account before a date.</summary>
    public decimal GetBalanceBefore(string accountCode, DateTime date)
    {
        using var con = CreateConnection();
        using var cmd = new SqlCommand(@"
            SELECT COALESCE(SUM(CASE WHEN sign = 'D' THEN amount ELSE -amount END), 0)
            FROM transactions
            WHERE account_code = @code AND tran_date < @date", con);
        cmd.Parameters.AddWithValue("@code", accountCode);
        cmd.Parameters.AddWithValue("@date", date.Date);
        con.Open();
        return Convert.ToDecimal(cmd.ExecuteScalar());
    }

    /// <summary>All lines of one account in the given period, oldest first.</summary>
    public List<LedgerLine> GetLedgerLines(string accountCode, DateTime? from, DateTime? to)
    {
        var sql = @"
            SELECT tran_date, reference, narration, amount, sign
            FROM transactions
            WHERE account_code = @code";

        using var con = CreateConnection();
        using var cmd = new SqlCommand();
        cmd.Connection = con;
        cmd.Parameters.AddWithValue("@code", accountCode);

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

        sql += " ORDER BY tran_date, id";
        cmd.CommandText = sql;
        con.Open();

        var list = new List<LedgerLine>();
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            decimal amount = Convert.ToDecimal(dr["amount"]);
            bool isDebit = dr["sign"].ToString() == "D";

            list.Add(new LedgerLine
            {
                Date = Convert.ToDateTime(dr["tran_date"]),
                Reference = dr["reference"].ToString() ?? "",
                Narration = ReadString(dr, "narration"),
                Debit = isDebit ? amount : 0,
                Credit = isDebit ? 0 : amount
            });
        }
        return list;
    }
}
