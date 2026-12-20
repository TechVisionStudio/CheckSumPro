namespace CheckSumPro.Models
{
    public sealed class HashAlgorithmOptions
    {
        public bool IncludeMd5 { get; set; }
        public bool IncludeSha1 { get; set; }
        public bool IncludeSha512 { get; set; }
    }

    public sealed class ComputedFileHashes
    {
        public string Sha256 { get; set; } = string.Empty;
        public string? Md5 { get; set; }
        public string? Sha1 { get; set; }
        public string? Sha512 { get; set; }
    }

    public sealed class FileHashRecord
    {
        public long Id { get; set; }
        public Guid? ScanId { get; set; }
        public string? ScanSource { get; set; }
        public string ScanSourceDisplay => string.IsNullOrWhiteSpace(ScanSource) ? "Legacy" : ScanSource;
        public string? ScanNotes { get; set; }
        public string MachineName { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public string MACAddress { get; set; } = string.Empty;
        public string DirectoryPath { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string FileRelativePath { get; set; } = string.Empty;
        public string FileAbsolutePath { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string Hash { get; set; } = string.Empty;
        public string? Md5Hash { get; set; }
        public string? Sha1Hash { get; set; }
        public string? Sha512Hash { get; set; }
        public long? FileSize { get; set; }
        public string FileSizeDisplay => FormattingHelper.FormatFileSize(FileSize);
        public DateTime? LastModifiedOn { get; set; }
        public string? FileExtension { get; set; }
    }

    public static class FormattingHelper
    {
        public static string FormatFileSize(long? bytes)
        {
            if (!bytes.HasValue)
            {
                return string.Empty;
            }

            string[] units = { "B", "KB", "MB", "GB", "TB" };
            double value = bytes.Value;
            int unitIndex = 0;
            while (value >= 1024 && unitIndex < units.Length - 1)
            {
                value /= 1024;
                unitIndex++;
            }

            return unitIndex == 0 ? $"{bytes.Value:N0} B" : $"{value:0.##} {units[unitIndex]}";
        }
    }
}
