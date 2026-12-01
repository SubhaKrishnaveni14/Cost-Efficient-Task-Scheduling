// Reconstructed, safer database helper. Configure the connection string in Web.config.
using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public sealed class Connection_Class
{
    private readonly string _connectionString =
        ConfigurationManager.ConnectionStrings["TaskSchedulingDb"].ConnectionString;

    public DataTable Table(string sql, params SqlParameter[] parameters)
    {
        using (var connection = new SqlConnection(_connectionString))
        using (var command = new SqlCommand(sql, connection))
        using (var adapter = new SqlDataAdapter(command))
        {
            if (parameters != null) command.Parameters.AddRange(parameters);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }
    }

    public object Scalar(string sql, params SqlParameter[] parameters)
    {
        using (var connection = new SqlConnection(_connectionString))
        using (var command = new SqlCommand(sql, connection))
        {
            if (parameters != null) command.Parameters.AddRange(parameters);
            connection.Open();
            return command.ExecuteScalar();
        }
    }

    public int NonQuery(string sql, params SqlParameter[] parameters)
    {
        using (var connection = new SqlConnection(_connectionString))
        using (var command = new SqlCommand(sql, connection))
        {
            if (parameters != null) command.Parameters.AddRange(parameters);
            connection.Open();
            return command.ExecuteNonQuery();
        }
    }
}

// Add a connectionStrings entry named TaskSchedulingDb in Web.config.
// Keep credentials out of source control.
