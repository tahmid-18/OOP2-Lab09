using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Lab09
{
    public static class DbHelper
    {
        private static readonly string cs =
            ConfigurationManager.ConnectionStrings["ShopEaseDB"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(cs);
        }

        public static DataTable GetDataTable(string sql, params SqlParameter[] p)
        {
            using (SqlConnection con = GetConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                da.SelectCommand.Parameters.AddRange(p);
                DataTable t = new DataTable();
                da.Fill(t);
                return t;
            }
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] p)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(p);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string sql, params SqlParameter[] p)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(p);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}