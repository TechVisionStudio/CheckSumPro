using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace CheckSumPro.Configuration
{
    public sealed partial class DbConnectionSettings
    {
        public string Server { get; set; } = ".";
        public string Database { get; set; } = "HashInfo";
        public bool UseWindowsAuth { get; set; } = true;
        public string UserId { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool TrustServerCertificate { get; set; } = true;
        public string TableName { get; set; } = "FileHashes";

        [JsonIgnore]
        public string ValidatedTableName
        {
            get
            {
                string trimmed = (TableName ?? string.Empty).Trim();
                if (!SqlIdentifierRegex().IsMatch(trimmed))
                {
                    throw new InvalidOperationException(
                        $"Invalid table name '{TableName}'. Use only letters, digits, and underscores, starting with a letter or underscore.");
                }
                return trimmed;
            }
        }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Server))
                throw new InvalidOperationException("SQL Server name/address is required.");

            if (string.IsNullOrWhiteSpace(Database))
                throw new InvalidOperationException("Database name is required.");

            if (!UseWindowsAuth && string.IsNullOrWhiteSpace(UserId))
                throw new InvalidOperationException("User ID is required when using SQL Server Authentication.");

            _ = ValidatedTableName;
        }

        public string BuildConnectionString()
        {
            Validate();

            var builder = new SqlConnectionStringBuilder
            {
                DataSource = Server.Trim(),
                InitialCatalog = Database.Trim(),
                IntegratedSecurity = UseWindowsAuth,
                TrustServerCertificate = TrustServerCertificate,
                ConnectTimeout = 15
            };

            if (!UseWindowsAuth)
            {
                builder.UserID = UserId.Trim();
                builder.Password = Password ?? string.Empty;
            }

            return builder.ConnectionString;
        }

        public string BuildSummary()
        {
            string auth = UseWindowsAuth ? "Windows Auth" : $"SQL Auth ({UserId})";
            return $"{Server} / {Database} [{ValidatedTableName}] ({auth})";
        }

        [GeneratedRegex(@"^[A-Za-z_][A-Za-z0-9_]*$")]
        private static partial Regex SqlIdentifierRegex();
    }

    public sealed class ScanProfile
    {
        public string Name { get; set; } = string.Empty;
        public string DirectoryPath { get; set; } = string.Empty;
        public string ExcludePatterns { get; set; } = string.Empty;
        public string ScanNotes { get; set; } = string.Empty;
        public bool IncludeMd5 { get; set; }
        public bool IncludeSha1 { get; set; }
        public bool IncludeSha512 { get; set; }
        public int MaxParallelism { get; set; } = 4;

        public override string ToString() => Name;
    }

    public sealed class AppConfigFile
    {
        public DbConnectionSettings ConnectionSettings { get; set; } = new();
        public List<ScanProfile> Profiles { get; set; } = new();
        public List<string> WatchedFolders { get; set; } = new();
        public string WatcherExcludePatterns { get; set; } = ".git; bin; obj; node_modules; *.tmp; *.log";
        public bool AutoStartWatcher { get; set; }
    }

    public static class AppConfigManager
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public static string ConfigFilePath { get; private set; } = Path.Combine(AppContext.BaseDirectory, "appsettings.json");

        public static void SetConfigFilePath(string path)
        {
            ConfigFilePath = Path.GetFullPath(path);
        }

        public static AppConfigFile LoadFull()
        {
            if (!File.Exists(ConfigFilePath))
            {
                var defaults = new AppConfigFile();
                SaveFull(defaults);
                return defaults;
            }

            string json = File.ReadAllText(ConfigFilePath);
            var config = JsonSerializer.Deserialize<AppConfigFile>(json, JsonOptions) ?? new AppConfigFile();
            config.ConnectionSettings ??= new DbConnectionSettings();
            config.Profiles ??= new List<ScanProfile>();
            config.WatchedFolders ??= new List<string>();
            return config;
        }

        public static void SaveFull(AppConfigFile config)
        {
            string? dir = Path.GetDirectoryName(ConfigFilePath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            string json = JsonSerializer.Serialize(config, JsonOptions);
            File.WriteAllText(ConfigFilePath, json);
        }

        public static DbConnectionSettings Load() => LoadFull().ConnectionSettings;

        public static void Save(DbConnectionSettings settings)
        {
            settings.Validate();
            var full = LoadFull();
            full.ConnectionSettings = settings;
            SaveFull(full);
        }
    }
}
