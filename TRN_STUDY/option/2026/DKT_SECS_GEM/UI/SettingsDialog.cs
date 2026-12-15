using System;
using System.IO;
using System.Windows.Forms;
using DktSecsGem.Contract;
using DktSecsGem.Main;
using TsmReference;

namespace DktSecsGem.UI
{
    public partial class SettingsDialog : Form
    {
        public SettingsDialog()
        {
            InitializeComponent();
            ShowInTaskbar = false;
            ConfigureDktLayout();
            ApplyLanguage();
            LoadSettings();
        }

        private void ConfigureDktLayout()
        {
            chkApplyHsmsConnectionSettings.Checked = true;

            numPort.Min = 1M;
            numPort.Max = 65535M;
            numDeviceId.Min = 0M;
            numDeviceId.Max = 255M;
            SetRange(numT3, 1, 255);
            SetRange(numT5, 1, 255);
            SetRange(numT6, 1, 255);
            SetRange(numT7, 1, 255);
            SetRange(numT8, 1, 255);
            SetRange(numRetryCount, 0, 255);
            SetRange(numLinkTestInterval, 0, 255);
            SetRange(numPeriodicReportInterval, 1, 1440);
        }

        private static void SetRange(NumberBox control, int minimum, int maximum)
        {
            control.Min = minimum;
            control.Max = maximum;
        }

        private void ApplyLanguage()
        {
            Text = Langs.Text("SettingsTitle", "DKT SECS/GEM Settings");
            btnOK.Text = Langs.Text("Apply", "OK");
            btnCancel.Text = Langs.Text("Cancel", "Cancel");

            groupBox1.Text = Langs.Text("SettingsMonitoring", "DKT Monitoring");
            groupBox2.Text = Langs.Text("SettingsConnection", "SECS/GEM HSMS Connection");

            lblPeriodicReportInterval.Text = Langs.Text("PeriodicInterval", "Periodic Report Interval (min)");
            lblRtpmResultDirectory.Text = Langs.Text("RtpmResultDirectory", "RTPM Result Folder");
            lblRtpmResultDirectoryHint.Text = Langs.Text("RtpmResultDirectoryHint", "Reads existing RTPM results only.");

            tLabel12.Text = Langs.Text("CommunicationType", "Communication Type");
            tLabel13.Text = Langs.Text("DeviceId", "Device ID");
            tLabel14.Text = Langs.Text("IpAddress", "IP Address");
            tLabel15.Text = Langs.Text("Port", "Port");
            tLabel1.Text = Langs.Text("ModelName", "Model Name");
            tLabel5.Text = "T3";
            tLabel6.Text = "T5";
            tLabel7.Text = "T6";
            tLabel8.Text = "T7";
            tLabel9.Text = "T8";
            tLabel10.Text = Langs.Text("RetryCount", "Retry Count");
            tLabel11.Text = Langs.Text("LinkTestInterval", "Link Test Interval (sec)");

            var passive = cmbCommType.SelectedIndex == 1;
            cmbCommType.Items.Clear();
            cmbCommType.Items.Add(Langs.Text("Active", "Active"));
            cmbCommType.Items.Add(Langs.Text("Passive", "Passive"));
            cmbCommType.SelectedIndex = passive ? 1 : 0;
        }

        private void LoadSettings()
        {
            var cfg = CFG.Get;
            txtModelName.Text = cfg.ModelName;
            cmbCommType.SelectedIndex = cfg.PassiveMode ? 1 : 0;
            txtIP.IPAddress = cfg.IP;
            numPort.Int = cfg.Port;
            numDeviceId.Int = cfg.DeviceID;
            numT3.Int = cfg.T3;
            numT5.Int = cfg.T5;
            numT6.Int = cfg.T6;
            numT7.Int = cfg.T7;
            numT8.Int = cfg.T8;
            numRetryCount.Int = cfg.RetryCount;
            numLinkTestInterval.Int = cfg.LinkTestInterval;
            numPeriodicReportInterval.Int = cfg.PeriodicReportIntervalMinutes;
            txtRtpmResultDirectory.Text = cfg.RtpmResultDirectory;
        }

        private DktHsmsSettings BuildCandidate()
        {
            var result = new DktHsmsSettings
            {
                ModelName = (txtModelName.Text ?? string.Empty).Trim(),
                SoftwareRevision = Application.ProductVersion,
                PassiveMode = cmbCommType.SelectedIndex != 0,
                IpAddress = (txtIP.IPAddress ?? string.Empty).Trim(),
                Port = numPort.Int,
                DeviceId = numDeviceId.Int,
                T3 = numT3.Int,
                T5 = numT5.Int,
                T6 = numT6.Int,
                T7 = numT7.Int,
                T8 = numT8.Int,
                RetryCount = numRetryCount.Int,
                LinkTestInterval = numLinkTestInterval.Int,
                PeriodicReportIntervalMinutes = numPeriodicReportInterval.Int
            };
            result.Validate();
            return result;
        }

        private static void Save(DktHsmsSettings candidate, string resultDirectory)
        {
            var cfg = CFG.Get;
            cfg.ModelName = candidate.ModelName;
            cfg.PassiveMode = candidate.PassiveMode;
            cfg.IP = candidate.IpAddress;
            cfg.Port = candidate.Port;
            cfg.DeviceID = candidate.DeviceId;
            cfg.T3 = candidate.T3;
            cfg.T5 = candidate.T5;
            cfg.T6 = candidate.T6;
            cfg.T7 = candidate.T7;
            cfg.T8 = candidate.T8;
            cfg.RetryCount = candidate.RetryCount;
            cfg.LinkTestInterval = candidate.LinkTestInterval;
            cfg.PeriodicReportIntervalMinutes = candidate.PeriodicReportIntervalMinutes;
            cfg.RtpmResultDirectory = resultDirectory;
            CFG.Set();
        }

        private string ValidateResultDirectory()
        {
            var directory = (txtRtpmResultDirectory.Text ?? string.Empty).Trim();
            if (directory.Length == 0)
                return string.Empty;

            try
            {
                var root = Path.GetPathRoot(directory.Replace('/', '\\'));
                var driveRoot = root.Length == 3 && char.IsLetter(root[0]) && root[1] == ':' && root[2] == '\\';
                var networkRoot = root.StartsWith(@"\\", StringComparison.Ordinal) &&
                    root.Split(new[] { '\\' }, StringSplitOptions.RemoveEmptyEntries).Length == 2;
                if (!driveRoot && !networkRoot)
                    throw new ArgumentException();
                directory = Path.GetFullPath(directory);
                if (!Directory.Exists(directory))
                    throw new DirectoryNotFoundException();
                using (var entries = Directory.EnumerateFileSystemEntries(directory).GetEnumerator())
                    entries.MoveNext();
                return directory;
            }
            catch (Exception ex) when (ex is ArgumentException || ex is IOException ||
                                       ex is UnauthorizedAccessException || ex is NotSupportedException ||
                                       ex is System.Security.SecurityException)
            {
                throw new ArgumentException(Langs.Text("RtpmResultDirectoryInvalid",
                    "Select an existing, readable folder using its full path."));
            }
        }

        private void btnBrowseRtpmResultDirectory_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = Langs.Text("RtpmResultDirectory", "RTPM Result Folder");
                dialog.ShowNewFolderButton = false;
                var current = (txtRtpmResultDirectory.Text ?? string.Empty).Trim();
                if (Directory.Exists(current))
                    dialog.SelectedPath = current;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    txtRtpmResultDirectory.Text = dialog.SelectedPath;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                var candidate = BuildCandidate();
                var resultDirectory = ValidateResultDirectory();
                var no = TsmLangs.No;
                var answer = MsgBox2.ShowDialog(
                    this,
                    Langs.Text("ConfirmTitle", "Apply Settings"),
                    Langs.Text("ConfirmText", "Save the settings and restart SECS/GEM?"),
                    TsmLangs.Yes,
                    no);
                if (answer == no)
                    return;

                Save(candidate, resultDirectory);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    Langs.Text("ValidationTitle", "Invalid Settings"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnDownAlarmPolicy_Click(object sender, EventArgs e)
        {
        }
    }
}
