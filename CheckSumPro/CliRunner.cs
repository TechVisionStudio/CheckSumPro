using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.InteropServices;
using CheckSumPro.Configuration;
using CheckSumPro.Models;
using CheckSumPro.Services;

namespace CheckSumPro
{
    internal static class CliRunner
    {
        private const int AttachParentProcess = -1;
        private const int BulkInsertBatchSize = 500;

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AttachConsole(int dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool FreeConsole();

        public static bool ShouldRunCli(string[] args)
        {
            return args.Length > 0 && args.Any(a =>
                string.Equals(a, "--scan", StringComparison.OrdinalIgnoreCase)
                || string.Equals(a, "--help", StringComparison.OrdinalIgnoreCase)
                || string.Equals(a, "-h", StringComparison.OrdinalIgnoreCase)
                || string.Equals(a, "/?", StringComparison.OrdinalIgnoreCase));
        }

        public static int Run(string[] args)
        {
            bool attachedConsole = false;
            if (!Console.IsOutputRedirected)
            {
                attachedConsole = AttachConsole(AttachParentProcess);
            }

            string? logPath = null;
            try
            {
                string? scanDir = null;
                string? configPath = null;
                string? exportPath = null;
                string? excludeRaw = null;
                string? scanNotes = null;
                string scanSource = "CLI";
                int maxParallel = Math.Clamp(Environment.ProcessorCount, 1, 4);
                bool failOnChanges = false;
                bool showHelp = false;
                var algoOptions = new HashAlgorithmOptions();

                for (int i = 0; i < args.Length; i++)
                {
                    string arg = args[i];
                    switch (arg.ToLowerInvariant())
                    {
                        case "--help":
                        case "-h":
                        case "/?":
                            showHelp = true;
                            break;
                        case "--scan":
                            if (i + 1 >= args.Length) { Console.Error.WriteLine("Error: --scan requires a folder path."); return 1; }
                            scanDir = args[++i];
                            break;
                        case "--config":
                            if (i + 1 >= args.Length) { Console.Error.WriteLine("Error: --config requires a file path."); return 1; }
                            configPath = args[++i];
                            break;
                        case "--export":
                            if (i + 1 >= args.Length) { Console.Error.WriteLine("Error: --export requires an output path (.csv, .xlsx, or .html)."); return 1; }
                            exportPath = args[++i];
                            break;
                        case "--log":
                            if (i + 1 >= args.Length) { Console.Error.WriteLine("Error: --log requires a log file path."); return 1; }
                            logPath = args[++i];
                            break;
                        case "--source":
                            if (i + 1 >= args.Length) { Console.Error.WriteLine("Error: --source requires a label."); return 1; }
                            scanSource = args[++i].Trim();
                            if (string.IsNullOrEmpty(scanSource)) scanSource = "CLI";
                            if (scanSource.Length > 50) scanSource = scanSource[..50];
                            break;
                        case "--exclude":
                            if (i + 1 >= args.Length) { Console.Error.WriteLine("Error: --exclude requires semicolon-separated patterns."); return 1; }
                            excludeRaw = args[++i];
                            break;
                        case "--note":
                            if (i + 1 >= args.Length) { Console.Error.WriteLine("Error: --note requires text."); return 1; }
                            scanNotes = args[++i].Trim();
                            if (scanNotes.Length > 500) scanNotes = scanNotes[..500];
                            break;
                        case "--parallel":
                            if (i + 1 >= args.Length || !int.TryParse(args[++i], out maxParallel))
                            {
                                Console.Error.WriteLine("Error: --parallel requires an integer between 1 and 8.");
                                return 1;
                            }
                            maxParallel = Math.Clamp(maxParallel, 1, 8);
                            break;
                        case "--md5":
                            algoOptions.IncludeMd5 = true;
                            break;
                        case "--sha1":
                            algoOptions.IncludeSha1 = true;
                            break;
                        case "--sha512":
                            algoOptions.IncludeSha512 = true;
                            break;
                        case "--fail-on-changes":
                            failOnChanges = true;
                            break;
                        default:
                            Console.Error.WriteLine($"Error: Unknown option '{arg}'. Use --help for usage.");
                            return 1;
                    }
                }

                if (showHelp)
                {
                    PrintHelp();
                    return 0;
                }

                if (string.IsNullOrWhiteSpace(scanDir) || !Directory.Exists(scanDir))
                {
                    LogLine(logPath, $"Error: Directory does not exist: '{scanDir}'", isError: true);
                    return 1;
                }

                if (!string.IsNullOrWhiteSpace(configPath))
                {
                    AppConfigManager.SetConfigFilePath(configPath);
                }

                var excludes = FileHashService.ParseExcludePatterns(excludeRaw);
                return RunScanAsync(Path.GetFullPath(scanDir), algoOptions, excludes, maxParallel, exportPath, logPath, failOnChanges, scanSource, scanNotes)
                    .GetAwaiter()
                    .GetResult();
            }
            catch (Exception ex)
            {
                LogLine(logPath, $"Fatal error: {ex.Message}", isError: true);
                return 1;
            }
            finally
            {
                if (attachedConsole)
                {
                    FreeConsole();
                }
            }
        }

        private static async Task<int> RunScanAsync(
            string rootFullPath,
            HashAlgorithmOptions algoOptions,
            List<string> excludePatterns,
            int maxParallel,
            string? exportPath,
            string? logPath,
            bool failOnChanges,
            string scanSource,
            string? scanNotes)
        {
            var settings = AppConfigManager.Load();
            settings.Validate();

            var dbService = new DatabaseService(settings);
            var identity = SystemInfoHelper.GetMachineIdentity();
            var scanId = Guid.NewGuid();
            var stopwatch = Stopwatch.StartNew();

            LogLine(logPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Starting headless scan ({scanSource}, parallel={maxParallel}): {rootFullPath}");
            LogLine(logPath, $"DB: {settings.BuildSummary()} | Machine: {identity.MachineName} ({identity.IpAddress} / {identity.MacAddress})");

            var savedRecords = new ConcurrentBag<FileHashRecord>();
            var dbBatch = new List<FileHashRecord>(BulkInsertBatchSize);
            var batchLock = new object();
            var flushSemaphore = new SemaphoreSlim(1, 1);
            int processed = 0;
            int failed = 0;

            await using (var connection = await dbService.OpenAndEnsureTableAsync())
            {
                var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = maxParallel };
                await Parallel.ForEachAsync(
                    FileHashService.EnumerateFilesRecursively(rootFullPath, excludePatterns),
                    parallelOptions,
                    async (filePath, ct) =>
                    {
                        try
                        {
                            string fullFilePath = Path.GetFullPath(filePath);
                            var fileInfo = new FileInfo(fullFilePath);
                            var hashes = await FileHashService.ComputeHashesAsync(fullFilePath, algoOptions, ct);

                            var record = new FileHashRecord
                            {
                                ScanId = scanId,
                                ScanSource = scanSource,
                                ScanNotes = scanNotes,
                                MachineName = identity.MachineName,
                                IpAddress = identity.IpAddress,
                                MACAddress = identity.MacAddress,
                                DirectoryPath = rootFullPath,
                                FilePath = Path.GetDirectoryName(fullFilePath) ?? rootFullPath,
                                FileRelativePath = Path.GetRelativePath(rootFullPath, fullFilePath),
                                FileAbsolutePath = fullFilePath,
                                CreatedOn = DateTime.Now,
                                FileName = Path.GetFileName(fullFilePath),
                                Hash = hashes.Sha256,
                                Md5Hash = hashes.Md5,
                                Sha1Hash = hashes.Sha1,
                                Sha512Hash = hashes.Sha512,
                                FileSize = fileInfo.Length,
                                LastModifiedOn = fileInfo.LastWriteTime,
                                FileExtension = fileInfo.Extension.ToLowerInvariant()
                            };

                            savedRecords.Add(record);
                            List<FileHashRecord>? toFlush = null;
                            lock (batchLock)
                            {
                                dbBatch.Add(record);
                                processed++;
                                if (dbBatch.Count >= BulkInsertBatchSize)
                                {
                                    toFlush = new List<FileHashRecord>(dbBatch);
                                    dbBatch.Clear();
                                }
                            }

                            if (toFlush != null)
                            {
                                await flushSemaphore.WaitAsync(ct);
                                try
                                {
                                    await dbService.BulkInsertRecordsAsync(connection, toFlush, ct);
                                }
                                finally
                                {
                                    flushSemaphore.Release();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Interlocked.Increment(ref failed);
                            LogLine(logPath, $"  SKIPPED '{filePath}': {ex.Message}", isError: true);
                        }
                    });

                List<FileHashRecord> remaining;
                lock (batchLock)
                {
                    remaining = new List<FileHashRecord>(dbBatch);
                    dbBatch.Clear();
                }
                if (remaining.Count > 0)
                {
                    await dbService.BulkInsertRecordsAsync(connection, remaining);
                }
            }

            stopwatch.Stop();

            var allScans = await dbService.GetScanHistoryAsync();
            var savedList = savedRecords.ToList();
            var currentScan = allScans.FirstOrDefault(s => s.ScanId == scanId) ?? new ScanSummary
            {
                ScanKey = scanId.ToString(),
                ScanId = scanId,
                ScanSource = scanSource,
                ScanNotes = scanNotes,
                MachineName = identity.MachineName,
                DirectoryPath = rootFullPath,
                StartedOn = savedList.Count > 0 ? savedList.Min(r => r.CreatedOn) : DateTime.Now,
                EndedOn = savedList.Count > 0 ? savedList.Max(r => r.CreatedOn) : DateTime.Now,
                FileCount = savedList.Count,
                TotalSizeBytes = savedList.Sum(r => r.FileSize ?? 0L)
            };

            var previousScan = allScans
                .Where(s => s.ScanKey != currentScan.ScanKey
                            && string.Equals(s.MachineName, currentScan.MachineName, StringComparison.OrdinalIgnoreCase)
                            && string.Equals(s.DirectoryPath, currentScan.DirectoryPath, StringComparison.OrdinalIgnoreCase)
                            && (s.StartedOn < currentScan.StartedOn
                                || (s.StartedOn == currentScan.StartedOn && s.FirstRecordId < currentScan.FirstRecordId)))
                .OrderByDescending(s => s.StartedOn)
                .ThenByDescending(s => s.FirstRecordId)
                .FirstOrDefault();

            var prevRecords = previousScan != null
                ? await dbService.GetRecordsForScanAsync(previousScan)
                : new List<FileHashRecord>();

            var comparison = ScanComparisonService.Compare(currentScan, savedList, previousScan, prevRecords);

            LogLine(logPath,
                $"Completed in {stopwatch.Elapsed:mm\\:ss}. Saved: {processed:N0}, Failed/Skipped: {failed:N0} | " +
                $"Match: {comparison.MatchCount}, Mismatch: {comparison.MismatchCount}, " +
                $"Renamed: {comparison.RenamedCount}, Moved: {comparison.MovedCount}, " +
                $"New: {comparison.NewCount}, Deleted: {comparison.DeletedCount}");

            if (comparison.SilentCorruptionCount > 0)
            {
                LogLine(logPath, $"WARNING: {comparison.SilentCorruptionCount} file(s) show possible silent corruption!");
            }

            if (!string.IsNullOrWhiteSpace(exportPath))
            {
                string resolvedExport = Path.GetFullPath(exportPath);
                string? exportDir = Path.GetDirectoryName(resolvedExport);
                if (!string.IsNullOrEmpty(exportDir)) Directory.CreateDirectory(exportDir);

                ReportExportService.ExportComparison(resolvedExport, comparison, comparison.Rows, $"Headless scan ({scanSource})");
                LogLine(logPath, $"Report exported to: {resolvedExport}");
            }

            if (failOnChanges && (comparison.MismatchCount > 0 || comparison.DeletedCount > 0))
            {
                return 2;
            }

            return failed > 0 ? 3 : 0;
        }

        private static void PrintHelp()
        {
            Console.WriteLine("""
                CheckSum Pro - Recursive File Integrity & Hash Suite (GUI & Headless CLI)

                GUI Mode:
                  CheckSumPro.exe [--minimized] [--open-scan "<Folder>"] [--verify "<File>"]

                CLI / Scheduled Mode:
                  CheckSumPro.exe --scan "<FolderPath>" [options]

                Options:
                  --scan <path>        Folder to scan recursively (always computes SHA-256)
                  --exclude <patterns> Semicolon-separated exclusions (e.g. ".git;bin;*.tmp")
                  --parallel <1-8>     Parallel hashing threads (default: auto, up to 4)
                  --note <text>        Optional scan note/tag saved in DB
                  --md5                Also compute and store MD5 hash
                  --sha1               Also compute and store SHA-1 hash
                  --sha512             Also compute and store SHA-512 hash
                  --config <path>      Path to custom appsettings.json
                  --export <path>      Export comparison report (.xlsx, .html, or .csv)
                  --log <path>         Append progress and summary to a log file
                  --source <label>     Source label stored in DB (default: CLI; e.g., "Task Scheduler")
                  --fail-on-changes    Return exit code 2 if mismatches or deleted files are detected
                  --help, -h, /?       Show this help text

                Exit Codes:
                  0  Success
                  1  Fatal error (invalid arguments, missing folder, DB error)
                  2  Changes detected (only with --fail-on-changes)
                  3  Completed with some skipped/unreadable files
                """);
        }

        private static void LogLine(string? logPath, string message, bool isError = false)
        {
            if (isError) Console.Error.WriteLine(message);
            else Console.WriteLine(message);

            if (!string.IsNullOrWhiteSpace(logPath))
            {
                try
                {
                    string? dir = Path.GetDirectoryName(Path.GetFullPath(logPath));
                    if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                    File.AppendAllText(logPath, message + Environment.NewLine);
                }
                catch { }
            }
        }
    }
}
