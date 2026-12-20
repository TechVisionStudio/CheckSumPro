namespace CheckSumPro.Models
{
    public sealed class ScanSummary
    {
        public string ScanKey { get; set; } = string.Empty;
        public Guid? ScanId { get; set; }
        public string? ScanSource { get; set; }
        public string ScanSourceDisplay => string.IsNullOrWhiteSpace(ScanSource) ? "Legacy" : ScanSource;
        public string? ScanNotes { get; set; }
        public string MachineName { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public string MACAddress { get; set; } = string.Empty;
        public string DirectoryPath { get; set; } = string.Empty;
        public DateTime StartedOn { get; set; }
        public DateTime EndedOn { get; set; }
        public int FileCount { get; set; }
        public long? TotalSizeBytes { get; set; }
        public string TotalSizeDisplay => FormattingHelper.FormatFileSize(TotalSizeBytes);
        public long FirstRecordId { get; set; }
        public long LastRecordId { get; set; }
        public bool IsLegacyGroup => !ScanId.HasValue;

        public string DisplayLabel =>
            $"{StartedOn:yyyy-MM-dd HH:mm:ss} | [{ScanSourceDisplay}] | {FileCount:N0} file(s) | {MachineName} | {DirectoryPath}" +
            (!string.IsNullOrWhiteSpace(ScanNotes) ? $" | Note: {ScanNotes}" : string.Empty) +
            (IsLegacyGroup ? " (Legacy)" : string.Empty);

        public override string ToString() => DisplayLabel;
    }

    public static class ComparisonStatus
    {
        public const string Match = "Match";
        public const string Mismatch = "Mismatch";
        public const string Renamed = "Renamed";
        public const string Moved = "Moved";
        public const string New = "New";
        public const string Deleted = "Deleted";
    }

    public sealed class ScanComparisonRow
    {
        public string Status { get; set; } = string.Empty;
        public string HashMatch { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string PreviousFileName { get; set; } = string.Empty;
        public string FileExtension { get; set; } = string.Empty;
        public long? FileSize { get; set; }
        public string FileSizeDisplay => FormattingHelper.FormatFileSize(FileSize);
        public long? PreviousFileSize { get; set; }
        public string PreviousFileSizeDisplay => FormattingHelper.FormatFileSize(PreviousFileSize);
        public string SizeChangeDisplay
        {
            get
            {
                if (!FileSize.HasValue || !PreviousFileSize.HasValue) return string.Empty;
                long diff = FileSize.Value - PreviousFileSize.Value;
                if (diff == 0) return "0 B";
                string sign = diff > 0 ? "+" : "-";
                return $"{sign}{FormattingHelper.FormatFileSize(Math.Abs(diff))}";
            }
        }
        public DateTime? LastModifiedOn { get; set; }
        public string FileRelativePath { get; set; } = string.Empty;
        public string CurrentHash { get; set; } = string.Empty;
        public string PreviousHash { get; set; } = string.Empty;
        public string? Md5Hash { get; set; }
        public string? Sha1Hash { get; set; }
        public string? Sha512Hash { get; set; }
        public bool PossibleSilentCorruption { get; set; }
        public string Details { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string FileAbsolutePath { get; set; } = string.Empty;
        public DateTime? CreatedOn { get; set; }
        public string MachineName { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public string MACAddress { get; set; } = string.Empty;
    }

    public sealed class ScanComparisonResult
    {
        public ScanSummary CurrentScan { get; set; } = new();
        public ScanSummary? PreviousScan { get; set; }
        public bool IsCustomBaseline { get; set; }
        public List<ScanComparisonRow> Rows { get; set; } = new();

        public int MatchCount { get; set; }
        public int MismatchCount { get; set; }
        public int SilentCorruptionCount { get; set; }
        public int RenamedCount { get; set; }
        public int MovedCount { get; set; }
        public int NewCount { get; set; }
        public int DeletedCount { get; set; }
    }

    public sealed class DuplicateFileRow
    {
        public int GroupNumber { get; set; }
        public string Hash { get; set; } = string.Empty;
        public int FileCountInGroup { get; set; }
        public long? FileSize { get; set; }
        public string FileSizeDisplay => FormattingHelper.FormatFileSize(FileSize);
        public long ReclaimableBytes { get; set; }
        public string ReclaimableDisplay => FormattingHelper.FormatFileSize(ReclaimableBytes);
        public string FileName { get; set; } = string.Empty;
        public string FileExtension { get; set; } = string.Empty;
        public DateTime? LastModifiedOn { get; set; }
        public string MachineName { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public string MACAddress { get; set; } = string.Empty;
        public string DirectoryPath { get; set; } = string.Empty;
        public string FileRelativePath { get; set; } = string.Empty;
        public string FileAbsolutePath { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }
    }

    public sealed class DashboardStats
    {
        public int TotalScans { get; set; }
        public int DistinctDirectories { get; set; }
        public int TrackedFilesLatest { get; set; }
        public long TotalTrackedBytesLatest { get; set; }
        public long TotalRowsStored { get; set; }
        public ScanSummary? LatestScan { get; set; }
        public ScanSummary? PreviousScanForLatest { get; set; }
        public List<ScanSummary> RecentScans { get; set; } = new();
    }

    public sealed class WatcherEventRecord
    {
        public DateTime Timestamp { get; set; }
        public string ChangeType { get; set; } = string.Empty;
        public string WatchedRoot { get; set; } = string.Empty;
        public string FullPath { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
    }
}
