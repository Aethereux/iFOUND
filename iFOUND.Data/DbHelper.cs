using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    // The five ADO.NET steps from IT1811 07 (connection, Open, SqlCommand, reader/adapter, Close) in one place.
    // The using blocks close the connection even when an error is thrown.
    public static class DbHelper
    {
        private const string ConnectionName = "LostAndFoundDB";

        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings[ConnectionName];
                if (setting == null)
                    throw new ConfigurationErrorsException("Connection string '" + ConnectionName + "' is missing in App.config.");
                return setting.ConnectionString;
            }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                AddParameters(cmd, parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                AddParameters(cmd, parameters);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static DataTable GetDataTable(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                AddParameters(cmd, parameters);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static DataRow GetFirstRow(string sql, params SqlParameter[] parameters)
        {
            DataTable table = GetDataTable(sql, parameters);
            return table.Rows.Count > 0 ? table.Rows[0] : null;
        }

        // Output parameters are read from the SqlParameter objects after the call
        public static int ExecuteProcedure(string procedureName, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(procedureName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                AddParameters(cmd, parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // A LIKE pattern for "contains". % _ and [ typed by the user are searched as plain characters.
        public static string LikePattern(string text)
        {
            string escaped = text.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
            return "%" + escaped + "%";
        }

        public static SqlParameter Output(string name, SqlDbType type, int size)
        {
            SqlParameter parameter = new SqlParameter(name, type, size);
            parameter.Direction = ParameterDirection.Output;
            return parameter;
        }

        public static bool TestConnection(out string errorMessage)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                }
                errorMessage = "";
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        private static void AddParameters(SqlCommand cmd, SqlParameter[] parameters)
        {
            if (parameters == null)
                return;

            foreach (SqlParameter parameter in parameters)
            {
                // C# null has to go to SQL Server as DBNull.Value
                if (parameter.Value == null && parameter.Direction == ParameterDirection.Input)
                    parameter.Value = DBNull.Value;
                cmd.Parameters.Add(parameter);
            }
        }
    }
}
