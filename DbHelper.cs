using System;
using System.Data;
using System.IO;
using Microsoft.Data.SqlClient;

namespace messFeedback2
{
    internal static class DbHelper
    {
        // AttachDbFilename connection string
        private static string AttachConnectionString =>
            @"Server=(localdb)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\MessFeedbackDB.mdf;Integrated Security=True;Connect Timeout=30;User Instance=False;";

        // Returns an open SqlConnection. If AttachDbFilename cannot attach because the file is already attached
        // under a different database name, it will detect that and return a connection using the existing DB name.
        public static SqlConnection GetOpenConnection()
        {
            string connStr = AttachConnectionString;
            var con = new SqlConnection(connStr);

            try
            {
                con.Open();
                return con;
            }
            catch (SqlException ex)
            {
                // Try to resolve if MDF is already attached under a different DB name
                string dataDir = AppDomain.CurrentDomain.GetData("DataDirectory")?.ToString() ?? AppDomain.CurrentDomain.BaseDirectory;
                string mdfPath = Path.Combine(dataDir, "MessFeedbackDB.mdf");

                string masterConn = "Server=(localdb)\\MSSQLLocalDB;Database=master;Integrated Security=True;";
                using (var masterCon = new SqlConnection(masterConn))
                {
                    masterCon.Open();

                    string findDbSql = "SELECT DB_NAME(database_id) FROM sys.master_files WHERE physical_name = @file";
                    using (var findCmd = new SqlCommand(findDbSql, masterCon))
                    {
                        findCmd.Parameters.AddWithValue("@file", mdfPath);
                        var result = findCmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            string existingDb = result.ToString();
                            // Build a new connection string using Database=existingDb
                            string newConn = $"Server=(localdb)\\MSSQLLocalDB;Database={existingDb};Integrated Security=True;";
                            var con2 = new SqlConnection(newConn);
                            con2.Open();
                            return con2;
                        }
                    }

                    // If DB not found, create the database specifying the files so LocalDB creates the MDF/LDF at the path
                    string ldfPath = Path.Combine(Path.GetDirectoryName(mdfPath) ?? AppDomain.CurrentDomain.BaseDirectory, "MessFeedbackDB_log.ldf");
                    string createDbSql = $@"
IF DB_ID('MessFeedbackDB') IS NULL
CREATE DATABASE MessFeedbackDB ON (NAME = N'MessFeedbackDB', FILENAME = N'{mdfPath}')
LOG ON (NAME = N'MessFeedbackDB_log', FILENAME = N'{ldfPath}')";

                    using (var createCmd = new SqlCommand(createDbSql, masterCon))
                    {
                        createCmd.ExecuteNonQuery();
                    }

                    // Return a connection to the newly created database
                    string createdConn = "Server=(localdb)\\MSSQLLocalDB;Database=MessFeedbackDB;Integrated Security=True;";
                    var con3 = new SqlConnection(createdConn);
                    con3.Open();
                    return con3;
                }
            }
        }

        public static DataTable GetFeedbackData()
        {
            var dt = new DataTable();

            using (var con = GetOpenConnection())
            using (var cmd = new SqlCommand("SELECT StudentName, MealType, Rating, Category, Comments, SubmittedAt FROM dbo.Feedback ORDER BY SubmittedAt DESC", con))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                adapter.Fill(dt);
            }

            return dt;
        }

        public static (int total, double average, int weekCount) GetStats()
        {
            int total = 0;
            double average = 0.0;
            int weekCount = 0;

            using (var con = GetOpenConnection())
            using (var cmd = new SqlCommand(@"
SELECT COUNT(*) AS Total,
       AVG(TRY_CAST(LEFT(Rating, CHARINDEX(' ', Rating + ' ') - 1) AS FLOAT)) AS AvgRating
FROM dbo.Feedback", con))
            {
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        total = reader.IsDBNull(0) ? 0 : Convert.ToInt32(reader.GetValue(0));
                        average = reader.IsDBNull(1) ? 0.0 : Convert.ToDouble(reader.GetValue(1));
                    }
                }
            }

            // Count in last 7 days
            using (var con = GetOpenConnection())
            using (var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Feedback WHERE SubmittedAt >= DATEADD(day, -7, GETDATE())", con))
            {
                weekCount = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
            }

            return (total, Math.Round(average,2), weekCount);
        }

        // Ensure Admins table exists
        private static void EnsureAdminsTable()
        {
            using (var con = GetOpenConnection())
            using (var cmd = new SqlCommand(@"IF OBJECT_ID('dbo.Admins','U') IS NULL BEGIN CREATE TABLE dbo.Admins (Id INT IDENTITY(1,1) PRIMARY KEY, Username NVARCHAR(200), Email NVARCHAR(200) UNIQUE, PasswordHash NVARCHAR(256)) END", con))
            {
                cmd.ExecuteNonQuery();
            }
        }

        public static bool CreateAdmin(string username, string email, string passwordHash)
        {
            EnsureAdminsTable();
            using (var con = GetOpenConnection())
            using (var cmd = new SqlCommand("INSERT INTO dbo.Admins (Username, Email, PasswordHash) VALUES (@u,@e,@p)", con))
            {
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@p", passwordHash);
                // Let exceptions propagate so the caller can show detailed error (e.g., duplicate email)
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static string? AuthenticateAdmin(string email, string passwordHash)
        {
            EnsureAdminsTable();
            using (var con = GetOpenConnection())
            using (var cmd = new SqlCommand("SELECT Username FROM dbo.Admins WHERE Email=@e AND PasswordHash=@p", con))
            {
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@p", passwordHash);
                var res = cmd.ExecuteScalar();
                if (res != null && res != DBNull.Value) return res.ToString();
                return null;
            }
        }
    }
}
