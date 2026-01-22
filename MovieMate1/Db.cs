using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace MovieMate1
{
    public static class Db
    {
        private static readonly string _cs =
            ConfigurationManager.ConnectionStrings["FilmDegerlendirmeDB"]?.ConnectionString
            ?? throw new InvalidOperationException("App.config içinde 'FilmDegerlendirmeDB' connection string bulunamadı.");

        public static DataTable GetTable(string query, params SqlParameter[] prms)
        {
            using (var con = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(query, con))
            {
                if (prms != null && prms.Length > 0)
                    cmd.Parameters.AddRange(prms);

                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static object Scalar(string query, params SqlParameter[] prms)
        {
            using (var con = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(query, con))
            {
                if (prms != null && prms.Length > 0)
                    cmd.Parameters.AddRange(prms);

                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static int Execute(string query, params SqlParameter[] prms)
        {
            using (var con = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(query, con))
            {
                if (prms != null && prms.Length > 0)
                    cmd.Parameters.AddRange(prms);

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
