using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.Drawing;
using System.Runtime.Remoting.Contexts;


internal class DBWorker
{
    private string connection_str;
    private string provider;
    private string baseName;

    public string Connection_str { get { return connection_str; } }

    public DBWorker(string name, string provider)
    {
        this.provider = provider.ToUpper();
        this.baseName = name;

        switch (this.provider)
        {
            case "SQLITE":
                connection_str = string.IsNullOrEmpty(name)
                    ? "Data Source=:memory:;Version=3;New=True;"
                    : $"Data Source={name};Version=3;";
                break;

            case "MYSQL":
                connection_str = $"Server=localhost;Database={name};Uid=root;Pwd=;";
                break;

            case "POSTGRESQL":
                connection_str = $"Host=localhost;Database={name};Username=postgres;Password=;";
                break;

            default: // MSSQL
                connection_str = string.IsNullOrEmpty(name)
                    ? @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;"
                    : $@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog={name};Integrated Security=True;";
                break;
        }
    }

    public string MakeQuery()
    {
        try
        {
            if (provider == "MSSQL")
            {
                return MakeQueryMSSQL();
            }
            else
            {
                return MakeQuerySQLite();
            }
        }
        catch (Exception ex)
        {
            return $"Ошибка: {ex.Message}";
        }
    }

    private string MakeQuerySQLite()
    {
        using (SQLiteConnection conn = new SQLiteConnection(connection_str))
        {
            conn.Open();
            using (SQLiteCommand cmd = conn.CreateCommand())
            {
                if (string.IsNullOrEmpty(baseName))
                {
                    cmd.CommandText = "CREATE TABLE IF NOT EXISTS Users (id INTEGER PRIMARY KEY AUTOINCREMENT, Name VARCHAR);";
                }
                else
                {
                    cmd.CommandText = $"CREATE TABLE IF NOT EXISTS {baseName} (id INTEGER PRIMARY KEY AUTOINCREMENT, Name VARCHAR);";
                }
                cmd.ExecuteNonQuery();
                return "SQLite query executed successfully";
            }
        }
    }

    private string MakeQueryMSSQL()
    {
        using (SqlConnection conn = new SqlConnection(connection_str))
        {
            conn.Open();
            using (SqlCommand cmd = conn.CreateCommand())
            {
                if (!string.IsNullOrEmpty(baseName))
                {
                    cmd.CommandText =
                        $"IF NOT EXISTS(SELECT [name] FROM sys.databases WHERE name = N'{baseName}') " +
                        $"CREATE DATABASE {baseName};";
                    cmd.ExecuteNonQuery();
                    return $"Database {baseName} created or already exists";
                }
                return "No database specified, using master";
            }
        }
    }
}