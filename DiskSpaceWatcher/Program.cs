namespace DiskSpaceWatcher
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(WatcherApplication.GetInstance());
        }
    }
}
