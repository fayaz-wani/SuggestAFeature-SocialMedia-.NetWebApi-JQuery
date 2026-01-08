using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace DBAccess
{
    public class DAL
    {
        private SqlConnection SqlCon;

        public DAL()
        {
            SqlCon = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
        }

        public DAL(string connectionString)
        {
            SqlCon = new SqlConnection(connectionString);
        }

        private SqlConnection OpenConnection()
        {
            if (SqlCon.State == ConnectionState.Closed || SqlCon.State == ConnectionState.Broken)
                SqlCon.Open();
            return SqlCon;
        }

        private void CloseConnection()
        {
            if (SqlCon.State == ConnectionState.Open)
            {
                SqlCon.Close();
                SqlCon.Dispose();
            }
        }

        // Execute stored procedure and return DataTable
        public DataTable ExecuteCommand(string query, CommandType commandType, SqlParameter[] sqlParameters)
        {
            using (SqlCommand cmd = new SqlCommand(query, OpenConnection()))
            {
                cmd.CommandType = commandType;
                if (sqlParameters != null)
                    cmd.Parameters.AddRange(sqlParameters);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    CloseConnection();
                    return dt;
                }
            }
        }

        // ✅ Execute stored procedure and return DataSet
        public DataSet ExecuteCommandGetDataSet(string query, CommandType commandType, SqlParameter[] sqlParameters)
        {
            using (SqlCommand cmd = new SqlCommand(query, OpenConnection()))
            {
                cmd.CommandType = commandType;
                if (sqlParameters != null)
                    cmd.Parameters.AddRange(sqlParameters);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    CloseConnection();
                    return ds;
                }
            }
        }
    }
}
