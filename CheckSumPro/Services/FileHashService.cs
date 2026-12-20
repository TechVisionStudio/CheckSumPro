using System.Security.Cryptography;
using System.Text.RegularExpressions;
using CheckSumPro.Models;

namespace CheckSumPro.Services
{
    public static class FileHashService
    {
        public static List<string> ParseExcludePatterns(string? rawPatterns)
        {
            if (string.IsNullOrWhiteSpace(rawPatterns))
            {
                return new List<string>();
            }

            return rawPatterns
                .Split(new[] { ';', ',', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public static bool IsExcluded(string rootDirectory, string fullPath, IReadOnlyList<string>? excludePatterns)
        {
            if (excludePatterns == null || excludePatterns.Count == 0)
            {
                return false;
            }

            string relativePath;
            try
            {
                relativePath = Path.GetRelativePath(rootDirectory, fullPath);
            }
            catch
            {
                relativePath = fullPath;
            }

            string normalizedRel = relativePath.Replace('/', '\\');
            string[] segments = normalizedRel.Split('\\', StringSplitOptions.RemoveEmptyEntries);
            string fileName = Path.GetFileName(fullPath);

            foreach (string rawPattern in excludePatterns)
            {
                string pattern = rawPattern.Trim().Replace('/', '\\').TrimEnd('\\');
                if (string.IsNullOrEmpty(pattern))
                {
                    continue;
                }

                bool hasWildcard = pattern.Contains('*') || pattern.Contains('?');
                bool hasSlash = pattern.Contains('\\');

                if (hasSlash)
                {
                    string regexStr = WildcardToRegex(pattern);
                    if (Regex.IsMatch(normalizedRel, regexStr, RegexOptions.IgnoreCase))
                    {
                        return true;
                    }
                    if (!hasWildcard && normalizedRel.Contains(pattern, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
                else if (hasWildcard)
                {
                    string regexStr = WildcardToRegex(pattern);
                    if (Regex.IsMatch(fileName, regexStr, RegexOptions.IgnoreCase))
                    {
                        return true;
                    }
                    if (segments.Any(seg => Regex.IsMatch(seg, regexStr, RegexOptions.IgnoreCase)))
                    {
                        return true;
                    }
                }
                else
                {
                    // Exact match on file name or any directory segment (e.g., ".git", "node_modules", "bin", "obj")
                    if (segments.Any(seg => string.Equals(seg, pattern, StringComparison.OrdinalIgnoreCase)))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public static IEnumerable<string> EnumerateFilesRecursively(
            string rootDirectory,
            IReadOnlyList<string>? excludePatterns = null)
        {
            var options = new EnumerationOptions
            {
                RecurseSubdirectories = true,
                IgnoreInaccessible = true,
                ReturnSpecialDirectories = false,
                AttributesToSkip = FileAttributes.ReparsePoint
            };

            foreach (string filePath in Directory.EnumerateFiles(rootDirectory, "*", options))
            {
                if (IsExcluded(rootDirectory, filePath, excludePatterns))
                {
                    continue;
                }
                yield return filePath;
            }
        }

        public static Task<string> ComputeSha256Async(string filePath, CancellationToken cancellationToken)
            => ComputeHashesAsync(filePath, new HashAlgorithmOptions(), cancellationToken)
                .ContinueWith(t => t.GetAwaiter().GetResult().Sha256, cancellationToken,
                    TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);

        public static async Task<ComputedFileHashes> ComputeHashesAsync(
            string filePath,
            HashAlgorithmOptions options,
            CancellationToken cancellationToken)
        {
            using var sha256 = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            using var md5 = options.IncludeMd5 ? IncrementalHash.CreateHash(HashAlgorithmName.MD5) : null;
            using var sha1 = options.IncludeSha1 ? IncrementalHash.CreateHash(HashAlgorithmName.SHA1) : null;
            using var sha512 = options.IncludeSha512 ? IncrementalHash.CreateHash(HashAlgorithmName.SHA512) : null;

            const int bufferSize = 1024 * 64;
            byte[] buffer = new byte[bufferSize];

            await using var stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite,
                bufferSize: bufferSize,
                useAsync: true);

            int bytesRead;
            while ((bytesRead = await stream.ReadAsync(buffer.AsMemory(0, buffer.Length), cancellationToken)) > 0)
            {
                sha256.AppendData(buffer, 0, bytesRead);
                md5?.AppendData(buffer, 0, bytesRead);
                sha1?.AppendData(buffer, 0, bytesRead);
                sha512?.AppendData(buffer, 0, bytesRead);
            }

            return new ComputedFileHashes
            {
                Sha256 = Convert.ToHexString(sha256.GetHashAndReset()).ToLowerInvariant(),
                Md5 = md5 != null ? Convert.ToHexString(md5.GetHashAndReset()).ToLowerInvariant() : null,
                Sha1 = sha1 != null ? Convert.ToHexString(sha1.GetHashAndReset()).ToLowerInvariant() : null,
                Sha512 = sha512 != null ? Convert.ToHexString(sha512.GetHashAndReset()).ToLowerInvariant() : null
            };
        }

        public static string NormalizeHashString(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }
            return input.Trim()
                .Replace(" ", string.Empty)
                .Replace("-", string.Empty)
                .Replace(":", string.Empty)
                .ToLowerInvariant();
        }

        private static string WildcardToRegex(string pattern)
        {
            return "^" + Regex.Escape(pattern).Replace(@"\*", ".*").Replace(@"\?", ".") + "$";
        }
    }
}
