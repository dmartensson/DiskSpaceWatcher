namespace DiskSpaceWatcher
{
    public partial class SettingsDialog : Form
    {
        private readonly Settings _settings;

        public SettingsDialog(Settings settings)
        {
            InitializeComponent();

            DriveSelection.Items.Clear();
            //Change to fetch this from settings class and mark the ones that are already being monitored
            var drives = DriveInfo.GetDrives();
            foreach (var drive in drives)
            {
                if (drive.IsReady)
                {
                    var freeSpaceGB = drive.AvailableFreeSpace / (1024.0 * 1024 * 1024);
                    var totalSpaceGB = drive.TotalSize / (1024.0 * 1024 * 1024);
                    //Adjust size display dependent on the size of the drive, MB, GB, TB
                    DriveSelection.Items.Add($"{drive.Name} - {freeSpaceGB:F2} GB free of {totalSpaceGB:F2} GB");
                }
            }

            _settings = settings;
            AlertSoundInput.Text = _settings.AlertSoundFile;
            AlertImageInput.Text = _settings.AlertImageFile;
            //CheckIntervalInput.Value = _settings.CheckIntervallSeconds;
            foreach (var drive in _settings.MonitoredDrives)
            {
                for (int i = 0; i < DriveSelection.Items.Count; i++)
                {
                    if (DriveSelection.Items[i].ToString()?.StartsWith(drive) == true)
                    {
                        DriveSelection.SetItemChecked(i, true);
                        break;
                    }
                }
            }
        }

        private void AlertSoundDialogButton_Click(object sender, EventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Audio Files|*.wav;|All Files|*.*", //*.mp3;*.ogg;*.flac;*.aac;*.wma  (Not sure if these formats work with the componen I use
                Multiselect = false,
                Title = "Select Alert Sound"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                AlertSoundInput.Text = dialog.FileName;
            }
        }

        private void ConfirmSettingsButton_Click(object sender, EventArgs e)
        {
            //Call a method on WatcherApplication to update the settings based on the user input in this dialog
            WatcherApplication.GetInstance().SettingsChanged();
             SettingsDialog.ActiveForm?.Close();
        }

        private void CancelSettingsButton_Click(object sender, EventArgs e)
        {
            SettingsDialog.ActiveForm?.Close();
        }
    }
}
