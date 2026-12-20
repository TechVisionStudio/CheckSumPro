using System.Collections.Concurrent;
using CheckSumPro.Models;

namespace CheckSumPro.Services
{
    public sealed class FolderWatcherService : IDisposable
    {
        private const int MaxLogEntries = 1000;
        private readonly List<FileSystemWatcher> _watchers = new();
        private readonly ConcurrentDictionary<string, DateTime> _debounce = new(StringComparer.OrdinalIgnoreCase);
        private readonly LinkedList<WatcherEventRecord> _events = new();
        private readonly object _lock = new();
        private List<string> _excludePatterns = new();

        public event Action<WatcherEventRecord>? EventOccurred;
        public event Action<bool>? RunningStateChanged;

        public bool IsRunning { get; private set; }
        public int WatchedFolderCount { get { lock (_lock) return _watchers.Count; } }

        public IReadOnlyList<WatcherEventRecord> GetRecentEvents()
        {
            lock (_lock)
            {
                return _events.ToList();
            }
        }

        public void ClearEvents()
        {
            lock (_lock)
            {
                _events.Clear();
            }
        }

        public void Start(IEnumerable<string> folders, string? excludePatternsRaw)
        {
            Stop();

            _excludePatterns = FileHashService.ParseExcludePatterns(excludePatternsRaw);

            lock (_lock)
            {
                foreach (string folder in folders.Where(f => !string.IsNullOrWhiteSpace(f) && Directory.Exists(f)).Distinct(StringComparer.OrdinalIgnoreCase))
                {
                    string root = Path.GetFullPath(folder);
                    var watcher = new FileSystemWatcher(root)
                    {
                        IncludeSubdirectories = true,
                        NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.LastWrite | NotifyFilters.Size,
                        InternalBufferSize = 64 * 1024
                    };

                    watcher.Created += (_, e) => HandleEvent(root, "Created", e.FullPath, "File or folder created");
                    watcher.Changed += (_, e) => HandleEvent(root, "Modified", e.FullPath, "Content or metadata modified");
                    watcher.Deleted += (_, e) => HandleEvent(root, "Deleted", e.FullPath, "File or folder deleted");
                    watcher.Renamed += (_, e) => HandleEvent(root, "Renamed", e.FullPath, $"Renamed from '{Path.GetFileName(e.OldFullPath)}'");
                    watcher.Error += (_, e) => HandleEvent(root, "Error", root, e.GetException().Message);

                    watcher.EnableRaisingEvents = true;
                    _watchers.Add(watcher);
                }

                IsRunning = _watchers.Count > 0;
            }

            RunningStateChanged?.Invoke(IsRunning);
        }

        public void Stop()
        {
            lock (_lock)
            {
                foreach (var w in _watchers)
                {
                    w.EnableRaisingEvents = false;
                    w.Dispose();
                }
                _watchers.Clear();
                IsRunning = false;
            }
            _debounce.Clear();
            RunningStateChanged?.Invoke(false);
        }

        private void HandleEvent(string root, string changeType, string fullPath, string details)
        {
            if (changeType != "Error" && FileHashService.IsExcluded(root, fullPath, _excludePatterns))
            {
                return;
            }

            // Debounce noisy rapid-fire OS events for the same file + type within 600ms.
            string key = $"{changeType}|{fullPath}";
            DateTime now = DateTime.Now;
            if (_debounce.TryGetValue(key, out DateTime lastTime) && (now - lastTime).TotalMilliseconds < 600)
            {
                return;
            }
            _debounce[key] = now;

            var record = new WatcherEventRecord
            {
                Timestamp = now,
                ChangeType = changeType,
                WatchedRoot = root,
                FullPath = fullPath,
                Details = details
            };

            lock (_lock)
            {
                _events.AddFirst(record);
                while (_events.Count > MaxLogEntries)
                {
                    _events.RemoveLast();
                }
            }

            EventOccurred?.Invoke(record);
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
