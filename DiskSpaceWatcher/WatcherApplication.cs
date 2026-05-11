using Microsoft.Win32;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DiskSpaceWatcher
{
    internal class WatcherApplication : ApplicationContext
    {
        private static WatcherApplication _instance = null!;
        private static readonly object _lock = new();

        private NotifyIcon _icon;
        private readonly Task _checkTask;
        private readonly CancellationTokenSource _cancellationTokenSource = new();
        private List<DriveCheck> _currentDriveChecks = [];
        private Settings _settings = new();

        public WatcherApplication()
        {
            var splash = new StatupSplash();
            splash.Show();
            var stopwatch = Stopwatch.StartNew();
            AddNotifyIconForSystemTray();
            CreateAndUpdateIconContextMenu();
            var cancel = _cancellationTokenSource.Token;
            _checkTask = Task.Run(CreateScanTask(cancel), cancel);


            Task.Delay(TimeSpan.FromMilliseconds(Math.Max(2000 - stopwatch.ElapsedMilliseconds, 0))).Wait();
            stopwatch.Stop();
            splash.Close();
        }

        private Func<Task?> CreateScanTask(CancellationToken cancel)
        {
            return async () =>
            {
                while (!cancel.IsCancellationRequested)
                {
                    var lastRun = _currentDriveChecks;
                    _currentDriveChecks = RunScan();

                    //Check if any drive triggers a warning
                    //Update tooltip with current disk space info   
                    await ExceptionFreeDelayWithCancelation(cancel);
                }
            };
        }

        private static async Task ExceptionFreeDelayWithCancelation(CancellationToken cancel)
        {
            var delayTask = Task.Delay(TimeSpan.FromSeconds(3), cancel);
            var continuationTask = delayTask.ContinueWith(task => { }, cancel);
            await continuationTask;
        }

        [MemberNotNull(nameof(_icon))] //This is to satisfy the compiler that _icon is initialized before use, since it's used in CreateAndUpdateIconContextMenu which is called in the constructor.
        private void AddNotifyIconForSystemTray()
        {
            _icon = new NotifyIcon
            {
                Visible = true,
                Icon = SystemIcons.Application
            };
        }

        private void ExitApplication(object? sender, EventArgs e)
        {
            _cancellationTokenSource.Cancel();
            _icon.Visible = false;
            _icon.Dispose();
            Application.Exit();
        }

        private void CreateAndUpdateIconContextMenu()
        {
            if (_settings.RunOnStartup)
            {
                _icon.ContextMenuStrip = new ContextMenuStrip()
                {
                    Items = {
                        new ToolStripMenuItem("Disable run on startup", null, (_, _) => _settings.RunOnStartup = false),
                        new ToolStripMenuItem("Settings", null, (_, _) => new SettingsDialog(_settings).ShowDialog()),
                        new ToolStripMenuItem("Test Alert", null, (_, _) => PlayWarning()),
                        new ToolStripSeparator(),
                        new ToolStripMenuItem("Exit", null, ExitApplication)
                    }
                };
            }
            else
            {
                _icon.ContextMenuStrip = new ContextMenuStrip()
                {
                    Items = {
                        new ToolStripMenuItem("Run on startup", null, (_, _) => _settings.RunOnStartup = true),
                        new ToolStripMenuItem("Settings", null, (_, _) => new SettingsDialog(_settings).ShowDialog()),
                        new ToolStripMenuItem("Test Alert", null, (_, _) => PlayWarning()),
                        new ToolStripSeparator(),
                        new ToolStripMenuItem("Exit", null, ExitApplication)
                    }
                };
            }
        }



        private List<DriveCheck> RunScan()
        {
            var list = new List<DriveCheck>();
            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                list.Add(new DriveCheck
                {
                    DriveName = drive.Name,
                    FreeSpace = drive.AvailableFreeSpace,
                    TotalSpace = drive.TotalSize
                });
                //Should warnings move out of the scan?
                if (_settings.MonitoredDrives.Contains(drive.Name) && drive.AvailableFreeSpace < _settings.MinimumAvailable)
                {
                    PlayWarning();
                }
            }
            return list;
        }



        private void PlayWarning()
        {
            var alertBox = new AlertBox(_settings.AlertImageFile);
            using var audioFile = new AudioFileReader(_settings.AlertSoundFile);
            using var outputDevice = new WaveOutEvent();
            outputDevice.Init(audioFile);
            audioFile.Volume = 20.0f; // reduce the volume of the audio file itself to 10% of its original volume
            outputDevice.Play();
            alertBox.Show();
            while (outputDevice.PlaybackState == PlaybackState.Playing)
            {
                Thread.Sleep(1000);
            }
        }

        internal static WatcherApplication GetInstance()
        {
            lock(_lock)
            {
                _instance ??= new WatcherApplication();
                return _instance;
            }
        }

        internal void SettingsChanged()
        {
            _settings.SaveToConfig();
        }
    }
}