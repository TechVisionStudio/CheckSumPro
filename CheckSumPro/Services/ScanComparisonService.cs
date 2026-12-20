using CheckSumPro.Models;

namespace CheckSumPro.Services
{
    public static class ScanComparisonService
    {
        public static ScanComparisonResult Compare(
            ScanSummary currentScan,
            List<FileHashRecord> currentRecords,
            ScanSummary? previousScan,
            List<FileHashRecord> previousRecords,
            bool isCustomBaseline = false)
        {
            var result = new ScanComparisonResult
            {
                CurrentScan = currentScan,
                PreviousScan = previousScan,
                IsCustomBaseline = isCustomBaseline
            };

            var currentByRelPath = BuildLatestByRelativePath(currentRecords);

            if (previousScan == null || previousRecords.Count == 0)
            {
                foreach (var curr in currentByRelPath.Values.OrderBy(r => r.FileRelativePath, StringComparer.OrdinalIgnoreCase))
                {
                    result.Rows.Add(new ScanComparisonRow
                    {
                        Status = ComparisonStatus.New,
                        HashMatch = "N/A",
                        FileName = curr.FileName,
                        FileExtension = NormalizeExtension(curr.FileExtension, curr.FileName),
                        FileSize = curr.FileSize,
                        LastModifiedOn = curr.LastModifiedOn,
                        FileRelativePath = curr.FileRelativePath,
                        CurrentHash = curr.Hash,
                        Md5Hash = curr.Md5Hash,
                        Sha1Hash = curr.Sha1Hash,
                        Sha512Hash = curr.Sha512Hash,
                        Details = "First appearance (no baseline scan)",
                        FilePath = curr.FilePath,
                        FileAbsolutePath = curr.FileAbsolutePath,
                        CreatedOn = curr.CreatedOn,
                        MachineName = curr.MachineName,
                        IpAddress = curr.IpAddress,
                        MACAddress = curr.MACAddress
                    });
                    result.NewCount++;
                }

                return result;
            }

            var prevByRelPath = BuildLatestByRelativePath(previousRecords);
            var matchedPrevKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var unmatchedCurrent = new List<FileHashRecord>();

            // Step 1: Match by exact relative path.
            foreach (var curr in currentByRelPath.Values)
            {
                if (prevByRelPath.TryGetValue(curr.FileRelativePath, out var prev))
                {
                    matchedPrevKeys.Add(prev.FileRelativePath);
                    bool hashesMatch = string.Equals(curr.Hash, prev.Hash, StringComparison.OrdinalIgnoreCase);

                    if (hashesMatch)
                    {
                        result.Rows.Add(new ScanComparisonRow
                        {
                            Status = ComparisonStatus.Match,
                            HashMatch = "Yes",
                            FileName = curr.FileName,
                            PreviousFileName = prev.FileName,
                            FileExtension = NormalizeExtension(curr.FileExtension, curr.FileName),
                            FileSize = curr.FileSize,
                            PreviousFileSize = prev.FileSize,
                            LastModifiedOn = curr.LastModifiedOn,
                            FileRelativePath = curr.FileRelativePath,
                            CurrentHash = curr.Hash,
                            PreviousHash = prev.Hash,
                            Md5Hash = curr.Md5Hash,
                            Sha1Hash = curr.Sha1Hash,
                            Sha512Hash = curr.Sha512Hash,
                            Details = "Hash matches baseline scan",
                            FilePath = curr.FilePath,
                            FileAbsolutePath = curr.FileAbsolutePath,
                            CreatedOn = curr.CreatedOn,
                            MachineName = curr.MachineName,
                            IpAddress = curr.IpAddress,
                            MACAddress = curr.MACAddress
                        });
                        result.MatchCount++;
                    }
                    else
                    {
                        bool silentCorruption = curr.FileSize.HasValue
                                                && prev.FileSize.HasValue
                                                && curr.FileSize.Value == prev.FileSize.Value
                                                && curr.LastModifiedOn.HasValue
                                                && prev.LastModifiedOn.HasValue
                                                && Math.Abs((curr.LastModifiedOn.Value - prev.LastModifiedOn.Value).TotalSeconds) < 1;

                        if (silentCorruption)
                        {
                            result.SilentCorruptionCount++;
                        }

                        result.Rows.Add(new ScanComparisonRow
                        {
                            Status = ComparisonStatus.Mismatch,
                            HashMatch = "No",
                            FileName = curr.FileName,
                            PreviousFileName = prev.FileName,
                            FileExtension = NormalizeExtension(curr.FileExtension, curr.FileName),
                            FileSize = curr.FileSize,
                            PreviousFileSize = prev.FileSize,
                            LastModifiedOn = curr.LastModifiedOn,
                            FileRelativePath = curr.FileRelativePath,
                            CurrentHash = curr.Hash,
                            PreviousHash = prev.Hash,
                            Md5Hash = curr.Md5Hash,
                            Sha1Hash = curr.Sha1Hash,
                            Sha512Hash = curr.Sha512Hash,
                            PossibleSilentCorruption = silentCorruption,
                            Details = silentCorruption
                                ? "Hash changed! Possible silent corruption (same size & modified time)"
                                : "Hash changed since baseline scan",
                            FilePath = curr.FilePath,
                            FileAbsolutePath = curr.FileAbsolutePath,
                            CreatedOn = curr.CreatedOn,
                            MachineName = curr.MachineName,
                            IpAddress = curr.IpAddress,
                            MACAddress = curr.MACAddress
                        });
                        result.MismatchCount++;
                    }
                }
                else
                {
                    unmatchedCurrent.Add(curr);
                }
            }

            // Build lookup of removed previous files keyed by (ParentRelativeDir, Hash) for same-directory Rename detection.
            // Using parent relative dir works cleanly even when comparing two DIFFERENT root folders (Backup Verifier)!
            var unmatchedPrevByDirAndHash = new Dictionary<(string RelDir, string Hash), Queue<FileHashRecord>>();
            foreach (var prev in prevByRelPath.Values)
            {
                if (matchedPrevKeys.Contains(prev.FileRelativePath))
                {
                    continue;
                }

                var key = (GetRelativeParentDir(prev.FileRelativePath), prev.Hash.ToLowerInvariant());
                if (!unmatchedPrevByDirAndHash.TryGetValue(key, out var queue))
                {
                    queue = new Queue<FileHashRecord>();
                    unmatchedPrevByDirAndHash[key] = queue;
                }
                queue.Enqueue(prev);
            }

            // Step 2: Detect Renamed (hash matches a removed file in the SAME directory).
            var stillUnmatchedCurrent = new List<FileHashRecord>();
            foreach (var curr in unmatchedCurrent)
            {
                var key = (GetRelativeParentDir(curr.FileRelativePath), curr.Hash.ToLowerInvariant());
                if (unmatchedPrevByDirAndHash.TryGetValue(key, out var queue) && queue.Count > 0)
                {
                    var oldFile = queue.Dequeue();
                    matchedPrevKeys.Add(oldFile.FileRelativePath);

                    result.Rows.Add(new ScanComparisonRow
                    {
                        Status = ComparisonStatus.Renamed,
                        HashMatch = "Yes",
                        FileName = curr.FileName,
                        PreviousFileName = oldFile.FileName,
                        FileExtension = NormalizeExtension(curr.FileExtension, curr.FileName),
                        FileSize = curr.FileSize,
                        PreviousFileSize = oldFile.FileSize,
                        LastModifiedOn = curr.LastModifiedOn,
                        FileRelativePath = curr.FileRelativePath,
                        CurrentHash = curr.Hash,
                        PreviousHash = oldFile.Hash,
                        Md5Hash = curr.Md5Hash,
                        Sha1Hash = curr.Sha1Hash,
                        Sha512Hash = curr.Sha512Hash,
                        Details = $"Renamed from '{oldFile.FileName}' (same directory & hash)",
                        FilePath = curr.FilePath,
                        FileAbsolutePath = curr.FileAbsolutePath,
                        CreatedOn = curr.CreatedOn,
                        MachineName = curr.MachineName,
                        IpAddress = curr.IpAddress,
                        MACAddress = curr.MACAddress
                    });
                    result.RenamedCount++;
                }
                else
                {
                    stillUnmatchedCurrent.Add(curr);
                }
            }

            // Step 3: Detect Moved (hash matches a removed file in a DIFFERENT directory).
            var unmatchedPrevByHash = new Dictionary<string, Queue<FileHashRecord>>(StringComparer.OrdinalIgnoreCase);
            foreach (var prev in prevByRelPath.Values)
            {
                if (matchedPrevKeys.Contains(prev.FileRelativePath))
                {
                    continue;
                }

                string hashKey = prev.Hash.ToLowerInvariant();
                if (!unmatchedPrevByHash.TryGetValue(hashKey, out var queue))
                {
                    queue = new Queue<FileHashRecord>();
                    unmatchedPrevByHash[hashKey] = queue;
                }
                queue.Enqueue(prev);
            }

            foreach (var curr in stillUnmatchedCurrent)
            {
                string hashKey = curr.Hash.ToLowerInvariant();
                if (unmatchedPrevByHash.TryGetValue(hashKey, out var queue) && queue.Count > 0)
                {
                    var oldFile = queue.Dequeue();
                    matchedPrevKeys.Add(oldFile.FileRelativePath);

                    result.Rows.Add(new ScanComparisonRow
                    {
                        Status = ComparisonStatus.Moved,
                        HashMatch = "Yes",
                        FileName = curr.FileName,
                        PreviousFileName = oldFile.FileName,
                        FileExtension = NormalizeExtension(curr.FileExtension, curr.FileName),
                        FileSize = curr.FileSize,
                        PreviousFileSize = oldFile.FileSize,
                        LastModifiedOn = curr.LastModifiedOn,
                        FileRelativePath = curr.FileRelativePath,
                        CurrentHash = curr.Hash,
                        PreviousHash = oldFile.Hash,
                        Md5Hash = curr.Md5Hash,
                        Sha1Hash = curr.Sha1Hash,
                        Sha512Hash = curr.Sha512Hash,
                        Details = $"Moved from '{oldFile.FileRelativePath}' (same hash, different directory)",
                        FilePath = curr.FilePath,
                        FileAbsolutePath = curr.FileAbsolutePath,
                        CreatedOn = curr.CreatedOn,
                        MachineName = curr.MachineName,
                        IpAddress = curr.IpAddress,
                        MACAddress = curr.MACAddress
                    });
                    result.MovedCount++;
                }
                else
                {
                    result.Rows.Add(new ScanComparisonRow
                    {
                        Status = ComparisonStatus.New,
                        HashMatch = "N/A",
                        FileName = curr.FileName,
                        FileExtension = NormalizeExtension(curr.FileExtension, curr.FileName),
                        FileSize = curr.FileSize,
                        LastModifiedOn = curr.LastModifiedOn,
                        FileRelativePath = curr.FileRelativePath,
                        CurrentHash = curr.Hash,
                        Md5Hash = curr.Md5Hash,
                        Sha1Hash = curr.Sha1Hash,
                        Sha512Hash = curr.Sha512Hash,
                        Details = "Appeared for the first time",
                        FilePath = curr.FilePath,
                        FileAbsolutePath = curr.FileAbsolutePath,
                        CreatedOn = curr.CreatedOn,
                        MachineName = curr.MachineName,
                        IpAddress = curr.IpAddress,
                        MACAddress = curr.MACAddress
                    });
                    result.NewCount++;
                }
            }

            // Step 4: Remaining unmatched previous files were deleted/removed.
            foreach (var prev in prevByRelPath.Values)
            {
                if (matchedPrevKeys.Contains(prev.FileRelativePath))
                {
                    continue;
                }

                result.Rows.Add(new ScanComparisonRow
                {
                    Status = ComparisonStatus.Deleted,
                    HashMatch = "N/A",
                    FileName = prev.FileName,
                    PreviousFileName = prev.FileName,
                    FileExtension = NormalizeExtension(prev.FileExtension, prev.FileName),
                    FileSize = prev.FileSize,
                    PreviousFileSize = prev.FileSize,
                    LastModifiedOn = prev.LastModifiedOn,
                    FileRelativePath = prev.FileRelativePath,
                    PreviousHash = prev.Hash,
                    Details = "Present in baseline scan, not found in target scan",
                    FilePath = prev.FilePath,
                    FileAbsolutePath = prev.FileAbsolutePath,
                    CreatedOn = prev.CreatedOn,
                    MachineName = prev.MachineName,
                    IpAddress = prev.IpAddress,
                    MACAddress = prev.MACAddress
                });
                result.DeletedCount++;
            }

            result.Rows = result.Rows
                .OrderBy(r => GetStatusSortOrder(r.Status))
                .ThenBy(r => r.FileRelativePath, StringComparer.OrdinalIgnoreCase)
                .ToList();

            return result;
        }

        private static Dictionary<string, FileHashRecord> BuildLatestByRelativePath(IEnumerable<FileHashRecord> records)
        {
            var dict = new Dictionary<string, FileHashRecord>(StringComparer.OrdinalIgnoreCase);
            foreach (var record in records.OrderBy(r => r.CreatedOn).ThenBy(r => r.Id))
            {
                dict[record.FileRelativePath] = record;
            }
            return dict;
        }

        private static string GetRelativeParentDir(string relativePath)
        {
            return (Path.GetDirectoryName(relativePath) ?? string.Empty).Trim().TrimEnd('\\', '/').ToLowerInvariant();
        }

        private static string NormalizeExtension(string? ext, string fileName)
        {
            if (!string.IsNullOrEmpty(ext))
            {
                return ext;
            }
            return Path.GetExtension(fileName).ToLowerInvariant();
        }

        private static int GetStatusSortOrder(string status) => status switch
        {
            ComparisonStatus.Mismatch => 0,
            ComparisonStatus.Renamed => 1,
            ComparisonStatus.Moved => 2,
            ComparisonStatus.New => 3,
            ComparisonStatus.Deleted => 4,
            ComparisonStatus.Match => 5,
            _ => 6
        };
    }
}
