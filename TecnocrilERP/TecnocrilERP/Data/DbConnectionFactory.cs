using System;
using MySqlConnector;
using TecnocrilERP.Config;

namespace TecnocrilERP.Data
{
    public static class DbConnectionFactory
    {
        public static MySqlConnection CreateOpenConnection()
        {
            var conn = new MySqlConnection(AppSettings.Current.BuildConnectionString());
            conn.Open();
            return conn;
        }

        public static bool TestConnection(AppSettings settings, out string error)
        {
            error = null;
            try
            {
                using (var conn = new MySqlConnection(settings.BuildConnectionString()))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("SELECT 1;", conn))
                        cmd.ExecuteScalar();
                }
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        public static string GetStr(MySqlDataReader r, string col)
        {
            int idx = r.GetOrdinal(col);
            return r.IsDBNull(idx) ? "" : r.GetString(idx);
        }

        public static int GetInt(MySqlDataReader r, string col, int defaultVal = 0)
        {
            int idx = r.GetOrdinal(col);
            return r.IsDBNull(idx) ? defaultVal : Convert.ToInt32(r.GetValue(idx));
        }

        public static int? GetNullableInt(MySqlDataReader r, string col)
        {
            int idx = r.GetOrdinal(col);
            return r.IsDBNull(idx) ? (int?)null : Convert.ToInt32(r.GetValue(idx));
        }

        public static decimal GetDec(MySqlDataReader r, string col, decimal defaultVal = 0m)
        {
            int idx = r.GetOrdinal(col);
            return r.IsDBNull(idx) ? defaultVal : Convert.ToDecimal(r.GetValue(idx));
        }

        public static decimal? GetNullableDec(MySqlDataReader r, string col)
        {
            int idx = r.GetOrdinal(col);
            return r.IsDBNull(idx) ? (decimal?)null : Convert.ToDecimal(r.GetValue(idx));
        }

        public static bool GetBool(MySqlDataReader r, string col)
        {
            int idx = r.GetOrdinal(col);
            return !r.IsDBNull(idx) && Convert.ToInt32(r.GetValue(idx)) != 0;
        }

        public static DateTime? GetNullableDate(MySqlDataReader r, string col)
        {
            int idx = r.GetOrdinal(col);
            if (r.IsDBNull(idx)) return null;
            var val = r.GetValue(idx);
            if (val is DateTime dt && dt.Year >= 1900) return dt;
            return null;
        }

        public static object DbNullIfEmpty(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? (object)DBNull.Value : s.Trim();
        }
    }
}
