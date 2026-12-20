using System.Data;
using CheckSumPro.Configuration;
using CheckSumPro.Models;
using Microsoft.Data.SqlClient;

namespace CheckSumPro.Services
{
    public sealed class DatabaseService
    {
        private readonly DbConnectionSettings _settings;

        public DatabaseService(DbConnectionSettings settings)
        {
            _settings = settings;
        }

        public async Task<(bool TableExists, string Message)> TestConnectionAsync(CancellationToken cancellationToken = default)
        {
            string connectionString = _settings.BuildConnectionString();
            string tableName = _settings.ValidatedTableName;

            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);

            const string sql = """
                SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM INFORMATION_SCHEMA.TABLES
                    WHERE TABLE_SCHEMA = N'dbo' AND TABLE_NAME = @TableName
                ) THEN 1 ELSE 0 END;
                """;

            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@TableName", SqlDbType.NVarChar, 128).Value = tableName;
            int exists = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));

            return exists == 1
                ? (true, $"Connection successful. Table [dbo].[{tableName}] exists.")
                : (false, $"Connection successful. Table [dbo].[{tableName}] does not exist yet and will be created automatically on scan.");
        }

        public async Task EnsureTableExistsAsync(CancellationToken cancellationToken = default)
        {
            string connectionString = _settings.BuildConnectionString();
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);
            await EnsureTableExistsAsync(connection, cancellationToken);
        }

        public async Task EnsureTableExistsAsync(SqlConnection connection, CancellationToken cancellationToken = default)
        {
            string tableName = _settings.ValidatedTableName;
            string sql = $"""
                IF OBJECT_ID(N'[dbo].[{tableName}]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[{tableName}] (
                        [Id] BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        [ScanId] UNIQUEIDENTIFIER NULL,
                        [ScanSource] NVARCHAR(50) NULL,
                        [ScanNotes] NVARCHAR(500) NULL,
                        [MachineName] NVARCHAR(255) NOT NULL,
                        [IpAddress] NVARCHAR(100) NOT NULL,
                        [MACAddress] NVARCHAR(100) NOT NULL,
                        [DirectoryPath] NVARCHAR(1024) NOT NULL,
                        [FilePath] NVARCHAR(2048) NOT NULL,
                        [FileRelativePath] NVARCHAR(2048) NOT NULL,
                        [FileAbsolutePath] NVARCHAR(2048) NOT NULL,
                        [CreatedOn] DATETIME2 NOT NULL,
                        [FileName] NVARCHAR(512) NOT NULL,
                        [Hash] CHAR(64) NOT NULL,
                        [Md5Hash] VARCHAR(32) NULL,
                        [Sha1Hash] VARCHAR(40) NULL,
                        [Sha512Hash] VARCHAR(128) NULL,
                        [FileSize] BIGINT NULL,
                        [LastModifiedOn] DATETIME2 NULL,
                        [FileExtension] NVARCHAR(64) NULL
                    );

                    CREATE INDEX [IX_{tableName}_Hash] ON [dbo].[{tableName}] ([Hash]);
                    CREATE INDEX [IX_{tableName}_CreatedOn] ON [dbo].[{tableName}] ([CreatedOn]);
                    CREATE INDEX [IX_{tableName}_ScanId] ON [dbo].[{tableName}] ([ScanId]);
                END
                ELSE
                BEGIN
                    IF COL_LENGTH(N'[dbo].[{tableName}]', N'ScanId') IS NULL
                        ALTER TABLE [dbo].[{tableName}] ADD [ScanId] UNIQUEIDENTIFIER NULL;
                    IF COL_LENGTH(N'[dbo].[{tableName}]', N'ScanSource') IS NULL
                        ALTER TABLE [dbo].[{tableName}] ADD [ScanSource] NVARCHAR(50) NULL;
                    IF COL_LENGTH(N'[dbo].[{tableName}]', N'ScanNotes') IS NULL
                        ALTER TABLE [dbo].[{tableName}] ADD [ScanNotes] NVARCHAR(500) NULL;
                    IF COL_LENGTH(N'[dbo].[{tableName}]', N'Md5Hash') IS NULL
                        ALTER TABLE [dbo].[{tableName}] ADD [Md5Hash] VARCHAR(32) NULL;
                    IF COL_LENGTH(N'[dbo].[{tableName}]', N'Sha1Hash') IS NULL
                        ALTER TABLE [dbo].[{tableName}] ADD [Sha1Hash] VARCHAR(40) NULL;
                    IF COL_LENGTH(N'[dbo].[{tableName}]', N'Sha512Hash') IS NULL
                        ALTER TABLE [dbo].[{tableName}] ADD [Sha512Hash] VARCHAR(128) NULL;
                    IF COL_LENGTH(N'[dbo].[{tableName}]', N'FileSize') IS NULL
                        ALTER TABLE [dbo].[{tableName}] ADD [FileSize] BIGINT NULL;
                    IF COL_LENGTH(N'[dbo].[{tableName}]', N'LastModifiedOn') IS NULL
                        ALTER TABLE [dbo].[{tableName}] ADD [LastModifiedOn] DATETIME2 NULL;
                    IF COL_LENGTH(N'[dbo].[{tableName}]', N'FileExtension') IS NULL
                        ALTER TABLE [dbo].[{tableName}] ADD [FileExtension] NVARCHAR(64) NULL;
                END
                """;

            await using var command = new SqlCommand(sql, connection);
            await command.ExecuteNonQueryAsync(cancellationToken);

            string indexSql = $"""
                IF NOT EXISTS (
                    SELECT 1 FROM sys.indexes
                    WHERE name = N'IX_{tableName}_ScanId'
                      AND object_id = OBJECT_ID(N'[dbo].[{tableName}]')
                )
                BEGIN
                    CREATE INDEX [IX_{tableName}_ScanId] ON [dbo].[{tableName}] ([ScanId]);
                END
                """;

            await using var indexCommand = new SqlCommand(indexSql, connection);
            await indexCommand.ExecuteNonQueryAsync(cancellationToken);
        }

        public async Task<SqlConnection> OpenAndEnsureTableAsync(CancellationToken cancellationToken = default)
        {
            string connectionString = _settings.BuildConnectionString();
            var connection = new SqlConnection(connectionString);
            try
            {
                await connection.OpenAsync(cancellationToken);
                await EnsureTableExistsAsync(connection, cancellationToken);
                return connection;
            }
            catch
            {
                await connection.DisposeAsync();
                throw;
            }
        }

        public async Task BulkInsertRecordsAsync(
            SqlConnection connection,
            IReadOnlyList<FileHashRecord> records,
            CancellationToken cancellationToken = default)
        {
            if (records.Count == 0)
            {
                return;
            }

            string tableName = _settings.ValidatedTableName;
            using var table = new DataTable();
            table.Columns.Add("ScanId", typeof(Guid));
            table.Columns.Add("ScanSource", typeof(string));
            table.Columns.Add("ScanNotes", typeof(string));
            table.Columns.Add("MachineName", typeof(string));
            table.Columns.Add("IpAddress", typeof(string));
            table.Columns.Add("MACAddress", typeof(string));
            table.Columns.Add("DirectoryPath", typeof(string));
            table.Columns.Add("FilePath", typeof(string));
            table.Columns.Add("FileRelativePath", typeof(string));
            table.Columns.Add("FileAbsolutePath", typeof(string));
            table.Columns.Add("CreatedOn", typeof(DateTime));
            table.Columns.Add("FileName", typeof(string));
            table.Columns.Add("Hash", typeof(string));
            table.Columns.Add("Md5Hash", typeof(string));
            table.Columns.Add("Sha1Hash", typeof(string));
            table.Columns.Add("Sha512Hash", typeof(string));
            table.Columns.Add("FileSize", typeof(long));
            table.Columns.Add("LastModifiedOn", typeof(DateTime));
            table.Columns.Add("FileExtension", typeof(string));

            foreach (var r in records)
            {
                table.Rows.Add(
                    r.ScanId.HasValue ? r.ScanId.Value : DBNull.Value,
                    string.IsNullOrWhiteSpace(r.ScanSource) ? DBNull.Value : Truncate(r.ScanSource.Trim(), 50),
                    string.IsNullOrWhiteSpace(r.ScanNotes) ? DBNull.Value : Truncate(r.ScanNotes.Trim(), 500),
                    Truncate(r.MachineName, 255),
                    Truncate(r.IpAddress, 100),
                    Truncate(r.MACAddress, 100),
                    Truncate(r.DirectoryPath, 1024),
                    Truncate(r.FilePath, 2048),
                    Truncate(r.FileRelativePath, 2048),
                    Truncate(r.FileAbsolutePath, 2048),
                    r.CreatedOn,
                    Truncate(r.FileName, 512),
                    r.Hash,
                    string.IsNullOrEmpty(r.Md5Hash) ? DBNull.Value : r.Md5Hash,
                    string.IsNullOrEmpty(r.Sha1Hash) ? DBNull.Value : r.Sha1Hash,
                    string.IsNullOrEmpty(r.Sha512Hash) ? DBNull.Value : r.Sha512Hash,
                    r.FileSize.HasValue ? r.FileSize.Value : DBNull.Value,
                    r.LastModifiedOn.HasValue ? r.LastModifiedOn.Value : DBNull.Value,
                    string.IsNullOrEmpty(r.FileExtension) ? DBNull.Value : Truncate(r.FileExtension, 64));
            }

            using var bulkCopy = new SqlBulkCopy(connection)
            {
                DestinationTableName = $"[dbo].[{tableName}]",
                BatchSize = 1000,
                BulkCopyTimeout = 120
            };

            foreach (DataColumn col in table.Columns)
            {
                bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);
            }

            await bulkCopy.WriteToServerAsync(table, cancellationToken);
        }

        private static string Truncate(string value, int maxLen)
            => value.Length <= maxLen ? value : value[..maxLen];

        public async Task<List<ScanSummary>> GetScanHistoryAsync(CancellationToken cancellationToken = default)
        {
            await using var connection = await OpenAndEnsureTableAsync(cancellationToken);
            return await GetScanHistoryAsync(connection, cancellationToken);
        }

        private async Task<List<ScanSummary>> GetScanHistoryAsync(SqlConnection connection, CancellationToken cancellationToken)
        {
            string tableName = _settings.ValidatedTableName;
            string sql = $"""
                WITH ScanGroups AS (
                    SELECT
                        CASE
                            WHEN [ScanId] IS NOT NULL THEN CONVERT(NVARCHAR(100), [ScanId])
                            ELSE N'LEGACY|' + CONVERT(NVARCHAR(19), DATEADD(MINUTE, DATEDIFF(MINUTE, 0, [CreatedOn]), 0), 120)
                        END AS [ScanKey],
                        [ScanId],
                        [ScanSource],
                        [ScanNotes],
                        [MachineName],
                        [IpAddress],
                        [MACAddress],
                        [DirectoryPath],
                        [CreatedOn],
                        [Id],
                        [FileSize]
                    FROM [dbo].[{tableName}]
                )
                SELECT
                    [ScanKey],
                    MAX([ScanId]) AS [ScanId],
                    [MachineName],
                    [DirectoryPath],
                    MIN([CreatedOn]) AS [StartedOn],
                    MAX([CreatedOn]) AS [EndedOn],
                    COUNT(*) AS [FileCount],
                    MIN([Id]) AS [FirstRecordId],
                    MAX([Id]) AS [LastRecordId],
                    SUM([FileSize]) AS [TotalSizeBytes],
                    MAX([ScanSource]) AS [ScanSource],
                    MAX([ScanNotes]) AS [ScanNotes],
                    MAX([IpAddress]) AS [IpAddress],
                    MAX([MACAddress]) AS [MACAddress]
                FROM ScanGroups
                GROUP BY [ScanKey], [MachineName], [DirectoryPath]
                ORDER BY MIN([CreatedOn]) DESC, MIN([Id]) DESC;
                """;

            var scans = new List<ScanSummary>();
            await using var command = new SqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                scans.Add(new ScanSummary
                {
                    ScanKey = reader.GetString(0),
                    ScanId = reader.IsDBNull(1) ? null : reader.GetGuid(1),
                    MachineName = reader.GetString(2),
                    DirectoryPath = reader.GetString(3),
                    StartedOn = reader.GetDateTime(4),
                    EndedOn = reader.GetDateTime(5),
                    FileCount = reader.GetInt32(6),
                    FirstRecordId = reader.GetInt64(7),
                    LastRecordId = reader.GetInt64(8),
                    TotalSizeBytes = reader.IsDBNull(9) ? null : reader.GetInt64(9),
                    ScanSource = reader.IsDBNull(10) ? null : reader.GetString(10),
                    ScanNotes = reader.IsDBNull(11) ? null : reader.GetString(11),
                    IpAddress = reader.IsDBNull(12) ? string.Empty : reader.GetString(12),
                    MACAddress = reader.IsDBNull(13) ? string.Empty : reader.GetString(13)
                });
            }

            return scans;
        }

        public async Task<int> DeleteScanAsync(ScanSummary scan, CancellationToken cancellationToken = default)
        {
            await using var connection = await OpenAndEnsureTableAsync(cancellationToken);
            return await DeleteScanCoreAsync(connection, scan, cancellationToken);
        }

        private async Task<int> DeleteScanCoreAsync(SqlConnection connection, ScanSummary scan, CancellationToken cancellationToken)
        {
            string tableName = _settings.ValidatedTableName;
            await using var command = new SqlCommand { Connection = connection };

            if (scan.ScanId.HasValue)
            {
                command.CommandText = $"""
                    DELETE FROM [dbo].[{tableName}]
                    WHERE [ScanId] = @ScanId
                      AND [MachineName] = @MachineName
                      AND [DirectoryPath] = @DirectoryPath;
                    """;
                command.Parameters.Add("@ScanId", SqlDbType.UniqueIdentifier).Value = scan.ScanId.Value;
                command.Parameters.Add("@MachineName", SqlDbType.NVarChar, 255).Value = scan.MachineName;
                command.Parameters.Add("@DirectoryPath", SqlDbType.NVarChar, 1024).Value = scan.DirectoryPath;
            }
            else
            {
                command.CommandText = $"""
                    DELETE FROM [dbo].[{tableName}]
                    WHERE [ScanId] IS NULL
                      AND [MachineName] = @MachineName
                      AND [DirectoryPath] = @DirectoryPath
                      AND [CreatedOn] >= @StartedOn
                      AND [CreatedOn] <= @EndedOn
                      AND [Id] >= @FirstId
                      AND [Id] <= @LastId;
                    """;
                command.Parameters.Add("@MachineName", SqlDbType.NVarChar, 255).Value = scan.MachineName;
                command.Parameters.Add("@DirectoryPath", SqlDbType.NVarChar, 1024).Value = scan.DirectoryPath;
                command.Parameters.Add("@StartedOn", SqlDbType.DateTime2).Value = scan.StartedOn;
                command.Parameters.Add("@EndedOn", SqlDbType.DateTime2).Value = scan.EndedOn;
                command.Parameters.Add("@FirstId", SqlDbType.BigInt).Value = scan.FirstRecordId;
                command.Parameters.Add("@LastId", SqlDbType.BigInt).Value = scan.LastRecordId;
            }

            return await command.ExecuteNonQueryAsync(cancellationToken);
        }

        public async Task<(int ScansDeleted, int RowsDeleted)> PurgeOldScansByDaysAsync(int olderThanDays, CancellationToken cancellationToken = default)
        {
            await using var connection = await OpenAndEnsureTableAsync(cancellationToken);
            var scans = await GetScanHistoryAsync(connection, cancellationToken);
            DateTime cutoff = DateTime.Now.AddDays(-olderThanDays);

            var toDelete = scans.Where(s => s.EndedOn < cutoff).ToList();
            int rowsDeleted = 0;
            foreach (var scan in toDelete)
            {
                rowsDeleted += await DeleteScanCoreAsync(connection, scan, cancellationToken);
            }
            return (toDelete.Count, rowsDeleted);
        }

        public async Task<(int ScansDeleted, int RowsDeleted)> PurgeKeepLastNPerDirectoryAsync(int keepCount, CancellationToken cancellationToken = default)
        {
            await using var connection = await OpenAndEnsureTableAsync(cancellationToken);
            var scans = await GetScanHistoryAsync(connection, cancellationToken);

            var toDelete = scans
                .GroupBy(s => $"{s.MachineName.ToLowerInvariant()}|{s.DirectoryPath.ToLowerInvariant()}")
                .SelectMany(g => g.OrderByDescending(s => s.StartedOn).ThenByDescending(s => s.FirstRecordId).Skip(keepCount))
                .ToList();

            int rowsDeleted = 0;
            foreach (var scan in toDelete)
            {
                rowsDeleted += await DeleteScanCoreAsync(connection, scan, cancellationToken);
            }
            return (toDelete.Count, rowsDeleted);
        }

        public async Task<DashboardStats> GetDashboardStatsAsync(CancellationToken cancellationToken = default)
        {
            await using var connection = await OpenAndEnsureTableAsync(cancellationToken);
            var scans = await GetScanHistoryAsync(connection, cancellationToken);
            string tableName = _settings.ValidatedTableName;

            string snapshotSql = $"""
                WITH RankedFiles AS (
                    SELECT [FileSize],
                           ROW_NUMBER() OVER (
                               PARTITION BY [MachineName], [FileAbsolutePath]
                               ORDER BY [CreatedOn] DESC, [Id] DESC
                           ) AS [rn]
                    FROM [dbo].[{tableName}]
                )
                SELECT
                    COUNT(*) AS [TrackedFiles],
                    ISNULL(SUM(ISNULL([FileSize], 0)), 0) AS [TotalBytes]
                FROM RankedFiles
                WHERE [rn] = 1;
                """;

            int trackedFiles = 0;
            long totalBytes = 0;
            await using (var cmd = new SqlCommand(snapshotSql, connection))
            await using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
            {
                if (await reader.ReadAsync(cancellationToken))
                {
                    trackedFiles = reader.GetInt32(0);
                    totalBytes = reader.GetInt64(1);
                }
            }

            ScanSummary? latest = scans.FirstOrDefault();
            ScanSummary? prevForLatest = latest == null
                ? null
                : scans.FirstOrDefault(s =>
                    s.ScanKey != latest.ScanKey
                    && string.Equals(s.MachineName, latest.MachineName, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(s.DirectoryPath, latest.DirectoryPath, StringComparison.OrdinalIgnoreCase)
                    && (s.StartedOn < latest.StartedOn || (s.StartedOn == latest.StartedOn && s.FirstRecordId < latest.FirstRecordId)));

            return new DashboardStats
            {
                TotalScans = scans.Count,
                DistinctDirectories = scans.Select(s => s.DirectoryPath).Distinct(StringComparer.OrdinalIgnoreCase).Count(),
                TrackedFilesLatest = trackedFiles,
                TotalTrackedBytesLatest = totalBytes,
                TotalRowsStored = scans.Sum(s => (long)s.FileCount),
                LatestScan = latest,
                PreviousScanForLatest = prevForLatest,
                RecentScans = scans.Take(10).ToList()
            };
        }

        public async Task<List<FileHashRecord>> GetRecordsForScanAsync(ScanSummary scan, CancellationToken cancellationToken = default)
        {
            await using var connection = await OpenAndEnsureTableAsync(cancellationToken);
            string tableName = _settings.ValidatedTableName;

            await using var command = new SqlCommand { Connection = connection };

            if (scan.ScanId.HasValue)
            {
                command.CommandText = $"""
                    SELECT [Id], [ScanId], [MachineName], [IpAddress], [MACAddress],
                           [DirectoryPath], [FilePath], [FileRelativePath], [FileAbsolutePath],
                           [CreatedOn], [FileName], [Hash], [Md5Hash], [Sha1Hash], [Sha512Hash],
                           [FileSize], [LastModifiedOn], [FileExtension], [ScanSource], [ScanNotes]
                    FROM [dbo].[{tableName}]
                    WHERE [ScanId] = @ScanId
                      AND [MachineName] = @MachineName
                      AND [DirectoryPath] = @DirectoryPath
                    ORDER BY [FileRelativePath], [Id];
                    """;
                command.Parameters.Add("@ScanId", SqlDbType.UniqueIdentifier).Value = scan.ScanId.Value;
                command.Parameters.Add("@MachineName", SqlDbType.NVarChar, 255).Value = scan.MachineName;
                command.Parameters.Add("@DirectoryPath", SqlDbType.NVarChar, 1024).Value = scan.DirectoryPath;
            }
            else
            {
                command.CommandText = $"""
                    SELECT [Id], [ScanId], [MachineName], [IpAddress], [MACAddress],
                           [DirectoryPath], [FilePath], [FileRelativePath], [FileAbsolutePath],
                           [CreatedOn], [FileName], [Hash], [Md5Hash], [Sha1Hash], [Sha512Hash],
                           [FileSize], [LastModifiedOn], [FileExtension], [ScanSource], [ScanNotes]
                    FROM [dbo].[{tableName}]
                    WHERE [ScanId] IS NULL
                      AND [MachineName] = @MachineName
                      AND [DirectoryPath] = @DirectoryPath
                      AND [CreatedOn] >= @StartedOn
                      AND [CreatedOn] <= @EndedOn
                      AND [Id] >= @FirstId
                      AND [Id] <= @LastId
                    ORDER BY [FileRelativePath], [Id];
                    """;
                command.Parameters.Add("@MachineName", SqlDbType.NVarChar, 255).Value = scan.MachineName;
                command.Parameters.Add("@DirectoryPath", SqlDbType.NVarChar, 1024).Value = scan.DirectoryPath;
                command.Parameters.Add("@StartedOn", SqlDbType.DateTime2).Value = scan.StartedOn;
                command.Parameters.Add("@EndedOn", SqlDbType.DateTime2).Value = scan.EndedOn;
                command.Parameters.Add("@FirstId", SqlDbType.BigInt).Value = scan.FirstRecordId;
                command.Parameters.Add("@LastId", SqlDbType.BigInt).Value = scan.LastRecordId;
            }

            return await ReadRecordsAsync(command, cancellationToken);
        }

        public async Task<List<FileHashRecord>> LookupByHashAsync(string hash, CancellationToken cancellationToken = default)
        {
            string normalized = FileHashService.NormalizeHashString(hash);
            if (normalized.Length is not (32 or 40 or 64 or 128))
            {
                throw new ArgumentException("Hash must be 32 (MD5), 40 (SHA-1), 64 (SHA-256), or 128 (SHA-512) hex characters.");
            }

            string column = normalized.Length switch
            {
                32 => "Md5Hash",
                40 => "Sha1Hash",
                128 => "Sha512Hash",
                _ => "Hash"
            };

            await using var connection = await OpenAndEnsureTableAsync(cancellationToken);
            string tableName = _settings.ValidatedTableName;

            string sql = $"""
                SELECT TOP (500)
                       [Id], [ScanId], [MachineName], [IpAddress], [MACAddress],
                       [DirectoryPath], [FilePath], [FileRelativePath], [FileAbsolutePath],
                       [CreatedOn], [FileName], [Hash], [Md5Hash], [Sha1Hash], [Sha512Hash],
                       [FileSize], [LastModifiedOn], [FileExtension], [ScanSource], [ScanNotes]
                FROM [dbo].[{tableName}]
                WHERE [{column}] = @HashValue
                ORDER BY [CreatedOn] DESC, [Id] DESC;
                """;

            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@HashValue", SqlDbType.VarChar, 128).Value = normalized;
            return await ReadRecordsAsync(command, cancellationToken);
        }

        public async Task<List<FileHashRecord>> GetLatestFilesSnapshotAsync(string? directoryPath = null, CancellationToken cancellationToken = default)
        {
            await using var connection = await OpenAndEnsureTableAsync(cancellationToken);
            string tableName = _settings.ValidatedTableName;

            string whereClause = string.IsNullOrWhiteSpace(directoryPath)
                ? string.Empty
                : "WHERE [DirectoryPath] = @DirectoryPath";

            string sql = $"""
                WITH RankedFiles AS (
                    SELECT [Id], [ScanId], [MachineName], [IpAddress], [MACAddress],
                           [DirectoryPath], [FilePath], [FileRelativePath], [FileAbsolutePath],
                           [CreatedOn], [FileName], [Hash], [Md5Hash], [Sha1Hash], [Sha512Hash],
                           [FileSize], [LastModifiedOn], [FileExtension], [ScanSource], [ScanNotes],
                           ROW_NUMBER() OVER (
                               PARTITION BY [MachineName], [FileAbsolutePath]
                               ORDER BY [CreatedOn] DESC, [Id] DESC
                           ) AS [rn]
                    FROM [dbo].[{tableName}]
                    {whereClause}
                )
                SELECT [Id], [ScanId], [MachineName], [IpAddress], [MACAddress],
                       [DirectoryPath], [FilePath], [FileRelativePath], [FileAbsolutePath],
                       [CreatedOn], [FileName], [Hash], [Md5Hash], [Sha1Hash], [Sha512Hash],
                       [FileSize], [LastModifiedOn], [FileExtension], [ScanSource], [ScanNotes]
                FROM RankedFiles
                WHERE [rn] = 1
                ORDER BY [Hash], [MachineName], [FileAbsolutePath];
                """;

            await using var command = new SqlCommand(sql, connection);
            if (!string.IsNullOrWhiteSpace(directoryPath))
            {
                command.Parameters.Add("@DirectoryPath", SqlDbType.NVarChar, 1024).Value = directoryPath;
            }

            return await ReadRecordsAsync(command, cancellationToken);
        }

        private static async Task<List<FileHashRecord>> ReadRecordsAsync(SqlCommand command, CancellationToken cancellationToken)
        {
            var records = new List<FileHashRecord>();
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                records.Add(new FileHashRecord
                {
                    Id = reader.GetInt64(0),
                    ScanId = reader.IsDBNull(1) ? null : reader.GetGuid(1),
                    MachineName = reader.GetString(2),
                    IpAddress = reader.GetString(3),
                    MACAddress = reader.GetString(4),
                    DirectoryPath = reader.GetString(5),
                    FilePath = reader.GetString(6),
                    FileRelativePath = reader.GetString(7),
                    FileAbsolutePath = reader.GetString(8),
                    CreatedOn = reader.GetDateTime(9),
                    FileName = reader.GetString(10),
                    Hash = reader.GetString(11).Trim(),
                    Md5Hash = reader.IsDBNull(12) ? null : reader.GetString(12).Trim(),
                    Sha1Hash = reader.IsDBNull(13) ? null : reader.GetString(13).Trim(),
                    Sha512Hash = reader.IsDBNull(14) ? null : reader.GetString(14).Trim(),
                    FileSize = reader.IsDBNull(15) ? null : reader.GetInt64(15),
                    LastModifiedOn = reader.IsDBNull(16) ? null : reader.GetDateTime(16),
                    FileExtension = reader.IsDBNull(17) ? null : reader.GetString(17),
                    ScanSource = reader.IsDBNull(18) ? null : reader.GetString(18),
                    ScanNotes = reader.IsDBNull(19) ? null : reader.GetString(19)
                });
            }

            return records;
        }
    }
}
