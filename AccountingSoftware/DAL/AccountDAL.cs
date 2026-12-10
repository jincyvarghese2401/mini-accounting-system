using AccountingSoftware.Models;
using Microsoft.Data.SqlClient;

namespace AccountingSoftware.DAL;

public class AccountDAL : BaseDAL
{
    public AccountDAL(IConfiguration configuration) : base(configuration) { }

    private const string SelectSql = @"
        SELECT a.id, a.account_code, a.account_name, a.account_type, a.country, c.country AS country_name
        FROM account a
        LEFT JOIN country c ON c.code = a.country";

    public List<Account> GetAll()
    {
        var list = new List<Account>();

        using var con = CreateConnection();
        using var cmd = new SqlCommand(SelectSql + " ORDER BY a.account_code", con);
        con.Open();

        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            list.Add(ReadAccount(dr));
        }
        return list;
    }

    public Account? GetById(int id)
    {
        using var con = CreateConnection();
        using var cmd = new SqlCommand(SelectSql + " WHERE a.id = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        con.Open();

        using var dr = cmd.ExecuteReader();
        return dr.Read() ? ReadAccount(dr) : null;
    }

    public void Create(Account account)
    {
        using var con = CreateConnection();
        using var cmd = new SqlCommand(
            @"INSERT INTO account (account_code, account_name, account_type, country)
              VALUES (@code, @name, @type, @country)", con);
        AddAccountParameters(cmd, account);
        con.Open();
        cmd.ExecuteNonQuery();
    }

    public void Update(Account account)
    {
        using var con = CreateConnection();
        using var cmd = new SqlCommand(
            @"UPDATE account
              SET account_code = @code, account_name = @name, account_type = @type, country = @country
              WHERE id = @id", con);
        AddAccountParameters(cmd, account);
        cmd.Parameters.AddWithValue("@id", account.Id);
        con.Open();
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var con = CreateConnection();
        using var cmd = new SqlCommand("DELETE FROM account WHERE id = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        con.Open();
        cmd.ExecuteNonQuery();
    }

    /// <summary>True when another account (different id) already uses this code.</summary>
    public bool CodeExists(string code, int excludeId)
    {
        using var con = CreateConnection();
        using var cmd = new SqlCommand(
            "SELECT COUNT(*) FROM account WHERE account_code = @code AND id <> @id", con);
        cmd.Parameters.AddWithValue("@code", code);
        cmd.Parameters.AddWithValue("@id", excludeId);
        con.Open();
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    /// <summary>True when the account is already used in any journal entry.</summary>
    public bool HasTransactions(string accountCode)
    {
        using var con = CreateConnection();
        using var cmd = new SqlCommand(
            "SELECT COUNT(*) FROM transactions WHERE account_code = @code", con);
        cmd.Parameters.AddWithValue("@code", accountCode);
        con.Open();
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public List<Country> GetCountries()
    {
        var list = new List<Country>();

        using var con = CreateConnection();
        using var cmd = new SqlCommand("SELECT id, code, country FROM country ORDER BY country", con);
        con.Open();

        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            list.Add(new Country
            {
                Id = Convert.ToInt32(dr["id"]),
                Code = dr["code"].ToString() ?? "",
                Name = dr["country"].ToString() ?? ""
            });
        }
        return list;
    }

    private static void AddAccountParameters(SqlCommand cmd, Account account)
    {
        cmd.Parameters.AddWithValue("@code", account.AccountCode.Trim());
        cmd.Parameters.AddWithValue("@name", account.AccountName.Trim());
        cmd.Parameters.AddWithValue("@type", account.AccountType);
        cmd.Parameters.AddWithValue("@country", string.IsNullOrEmpty(account.Country) ? DBNull.Value : account.Country);
    }

    private static Account ReadAccount(SqlDataReader dr)
    {
        return new Account
        {
            Id = Convert.ToInt32(dr["id"]),
            AccountCode = dr["account_code"].ToString() ?? "",
            AccountName = dr["account_name"].ToString() ?? "",
            AccountType = dr["account_type"].ToString() ?? "",
            Country = ReadString(dr, "country"),
            CountryName = ReadString(dr, "country_name")
        };
    }
}
