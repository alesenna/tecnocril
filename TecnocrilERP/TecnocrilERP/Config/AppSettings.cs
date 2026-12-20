using System;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using MySqlConnector;

namespace TecnocrilERP.Config
{
    public class AppSettings
    {
        public string Server { get; set; } = "localhost";
        public int Port { get; set; } = 3306;
        public string Database { get; set; } = "tecnocril";
        public string Username { get; set; } = "root";
        public string Password { get; set; } = "";
        public string SslMode { get; set; } = "Preferred";

        private static readonly string ConfigFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");

        public static AppSettings Current { get; private set; } = Load();

        public string BuildConnectionString()
        {
            var csb = new MySqlConnectionStringBuilder
            {
                Server = string.IsNullOrWhiteSpace(Server) ? "localhost" : Server.Trim(),
                Port = (uint)(Port <= 0 ? 3306 : Port),
                Database = string.IsNullOrWhiteSpace(Database) ? "tecnocril" : Database.Trim(),
                UserID = Username ?? "root",
                Password = Password ?? "",
                CharacterSet = "utf8mb4",
                ConnectionTimeout = 10,
                DefaultCommandTimeout = 60,
                AllowZeroDateTime = true,
                ConvertZeroDateTime = true
            };

            if (Enum.TryParse(SslMode, true, out MySqlSslMode ssl))
                csb.SslMode = ssl;
            else
                csb.SslMode = MySqlSslMode.Preferred;

            return csb.ConnectionString;
        }

        public static AppSettings Load()
        {
            try
            {
                if (File.Exists(ConfigFilePath))
                {
                    var js = new JavaScriptSerializer();
                    string raw = File.ReadAllText(ConfigFilePath, Encoding.UTF8);
                    var cfg = js.Deserialize<AppSettings>(raw);
                    if (cfg != null)
                    {
                        Current = cfg;
                        return cfg;
                    }
                }
            }
            catch
            {
                // fallback to defaults
            }
            Current = new AppSettings();
            return Current;
        }

        public void Save()
        {
            var sb = new StringBuilder();
            sb.AppendLine("{");
            sb.AppendLine($"  \"Server\": \"{EscapeJson(Server)}\",");
            sb.AppendLine($"  \"Port\": {Port},");
            sb.AppendLine($"  \"Database\": \"{EscapeJson(Database)}\",");
            sb.AppendLine($"  \"Username\": \"{EscapeJson(Username)}\",");
            sb.AppendLine($"  \"Password\": \"{EscapeJson(Password)}\",");
            sb.AppendLine($"  \"SslMode\": \"{EscapeJson(SslMode)}\"");
            sb.AppendLine("}");
            File.WriteAllText(ConfigFilePath, sb.ToString(), new UTF8Encoding(false));
            Current = this;
        }

        private static string EscapeJson(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }
    }
}
