using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiskSpaceWatcher
{
    public class Settings
    {
        public Settings() 
        {
            LoadFromConfig();
        }


        public string AlertSoundFile { get; set; }
        public string AlertImageFile { get; set; }
        public int CheckIntervallSeconds { get; set; }
        public List<string> MonitoredDrives { get; set; } = [];
        public List<DriveCheck> Drives { get; set; } = [];
        public bool RunOnStartup { 
            get => CheckIfRunOnStartupEnabled(); 
            set => SetRunOnStartup(value); 
        }
        public long MinimumAvailable { get; internal set; }

        [MemberNotNull(nameof(AlertSoundFile), nameof(AlertImageFile))]
        public void LoadFromConfig()
        {
            AlertSoundFile = @"c:\dev\ding.wav";
            AlertImageFile = @"Media\light.gif";
            var settings = ConfigurationManager.AppSettings;
            if (string.IsNullOrWhiteSpace(settings[Constants.AlertSoundFile]) || string.IsNullOrWhiteSpace(settings[Constants.AlertImageFile]))
            {
                CreateAppSettingsFile();
            }
            AlertSoundFile = settings[Constants.AlertSoundFile] ?? AlertSoundFile;
            AlertImageFile = settings[Constants.AlertImageFile] ?? AlertImageFile;
            CheckIntervallSeconds = int.TryParse(settings[Constants.CheckIntervallSeconds], out var seconds) 
                ? seconds 
                : CheckIntervallSeconds;
            RunOnStartup = CheckIfRunOnStartupEnabled();
            MinimumAvailable = long.TryParse(settings[Constants.MinimumAvailable], out var minAvailable)
                ? minAvailable
                : MinimumAvailable;


            var drives = settings[Constants.MonitoredDrives];
            if (!string.IsNullOrWhiteSpace(drives))
            {
                MonitoredDrives = [.. drives.Split(',').Select(d => d.Trim())];
            }

            var list = new List<DriveCheck>();
            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                list.Add(new DriveCheck
                {
                    DriveName = drive.Name,
                    FreeSpace = drive.AvailableFreeSpace,
                    TotalSpace = drive.TotalSize
                });
            }
            Drives = list;
        }

        private void CreateAppSettingsFile()
        {
            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            var settings = config.AppSettings.Settings;
            settings.Add(Constants.AlertSoundFile, AlertSoundFile);
            settings.Add(Constants.CheckIntervallSeconds, "300");
            settings.Add(Constants.AlertImageFile, AlertImageFile);
            settings.Add(Constants.MinimumAvailable, (10L * 1024 * 1024 * 1024 * 1024).ToString()); // Default to 100 GB    
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }

        private void SetRunOnStartup(bool enable)
        {
            var rk = GetRunOnStartupRegistryKey();
            if (enable)
            {
                rk.SetValue(Constants.AppName, Application.ExecutablePath);
            }
            else
            {
                rk.DeleteValue(Constants.AppName, false);
            }
        }

        private static RegistryKey GetRunOnStartupRegistryKey()
        {
            return Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true) ?? throw new Exception("Failed to access registry!");
        }

        private static bool CheckIfRunOnStartupEnabled()
        {
            return GetRunOnStartupRegistryKey().GetValue(Constants.AppName) != null;
        }

        internal void SaveToConfig()
        {
            
        }
    }
}
