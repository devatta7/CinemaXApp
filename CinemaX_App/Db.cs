using System.Data;
using Microsoft.Data.SqlClient;

namespace CinemaX;

// Everything related to the database connection lives here.
public static class Db
{
    // CHANGE THIS if your server is different.
    // SQL Server Express : Server=.\SQLEXPRESS;...
    // LocalDB            : Server=(localdb)\MSSQLLocalDB;...
    public const string ConnectionString =
        "Server=(localdb)\\MSSQLLocalDB;Database=CinemaX;Trusted_Connection=True;TrustServerCertificate=True;";

    // Runs a SELECT and returns the result as a DataTable.
    public static DataTable GetTable(string sql, params SqlParameter[] parameters)
    {
        using var con = new SqlConnection(ConnectionString);
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddRange(parameters);

        var table = new DataTable();
        new SqlDataAdapter(cmd).Fill(table);   // opens and closes the connection for us
        return table;
    }

    // Runs INSERT, UPDATE or DELETE and returns the number of changed rows.
    public static int Execute(string sql, params SqlParameter[] parameters)
    {
        using var con = new SqlConnection(ConnectionString);
        using var cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddRange(parameters);
        con.Open();
        return cmd.ExecuteNonQuery();
    }
}

// Remembers who is logged in while the app is running.
public static class Session
{
    public static int CustomerId;
    public static string FullName = "";
    public static string Role = "Customer";
}
