namespace CheckSumPro
{
    internal static class Program
    {
        private const string InstanceMutexName = @"Local\CheckSumPro_SingleInstance_Mutex";
        private const string ShowEventName = @"Local\CheckSumPro_ShowWindow_Event";
        private static readonly string IpcCommandFile = Path.Combine(Path.GetTempPath(), $"CheckSumPro_ipc_{Environment.UserName}.cmd");

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static int Main(string[] args)
        {
            if (CliRunner.ShouldRunCli(args))
            {
                return CliRunner.Run(args);
            }

            using var mutex = new Mutex(initiallyOwned: true, InstanceMutexName, out bool createdNew);
            if (!createdNew)
            {
                // Pass any Explorer right-click command (--open-scan / --verify) to the existing instance.
                TryWriteIpcArgs(args);
                try
                {
                    if (EventWaitHandle.TryOpenExisting(ShowEventName, out var existingEvent))
                    {
                        using (existingEvent)
                        {
                            existingEvent.Set();
                        }
                    }
                }
                catch { }
                return 0;
            }

            using var showEvent = new EventWaitHandle(initialState: false, EventResetMode.AutoReset, ShowEventName);
            using var shutdownEvent = new ManualResetEvent(initialState: false);

            ApplicationConfiguration.Initialize();
            using var mainForm = new MainMdiForm(args);

            var listenerThread = new Thread(() =>
            {
                WaitHandle[] handles = { showEvent, shutdownEvent };
                while (true)
                {
                    int signaled = WaitHandle.WaitAny(handles);
                    if (signaled == 1)
                    {
                        break;
                    }

                    string[]? forwardedArgs = TryReadAndClearIpcArgs();
                    if (!mainForm.IsDisposed && mainForm.IsHandleCreated)
                    {
                        try
                        {
                            mainForm.BeginInvoke(() =>
                            {
                                mainForm.ShowFromTray();
                                if (forwardedArgs != null && forwardedArgs.Length > 0)
                                {
                                    mainForm.HandleStartupArgs(forwardedArgs);
                                }
                            });
                        }
                        catch (InvalidOperationException)
                        {
                            break;
                        }
                    }
                }
            })
            {
                IsBackground = true,
                Name = "SingleInstanceListener"
            };
            listenerThread.Start();

            try
            {
                Application.Run(mainForm);
            }
            finally
            {
                shutdownEvent.Set();
                listenerThread.Join(TimeSpan.FromSeconds(2));
            }

            return 0;
        }

        private static void TryWriteIpcArgs(string[] args)
        {
            if (args.Length == 0) return;
            try
            {
                File.WriteAllLines(IpcCommandFile, args);
            }
            catch { }
        }

        private static string[]? TryReadAndClearIpcArgs()
        {
            try
            {
                if (!File.Exists(IpcCommandFile)) return null;
                string[] lines = File.ReadAllLines(IpcCommandFile);
                File.Delete(IpcCommandFile);
                return lines;
            }
            catch
            {
                return null;
            }
        }
    }
}
