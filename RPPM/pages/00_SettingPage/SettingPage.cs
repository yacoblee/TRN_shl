using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NamkangControls;
using System.IO;
using System.IO.Ports;
using System.Collections;
using RPPM.Language;
using TsmReference;
using RPPM.dialogs;

namespace RPPM
{
    public partial class SettingPage : UserControl
    {
        #region Fields
        private const int ZONE_NAME_SIZE = 50;

        private Color SELECT_COLOR = Color.Lime;
        private Color UN_SELECT_COLOR = Color.Gray;

        private Main main;
        private RPPMsOptionProperties properties;


        private NumericUpDown[] DistanceUpdowns = new NumericUpDown[18];

        private TextBox[] uiSensorNames = new TextBox[16];
        private CheckBox[] uiAutoRotationEnableds = new CheckBox[16];
        private NTextBox[] uiZoneMaxDensityValues = new NTextBox[16];
        private NTextBox[] uiZoneMinDensityValues = new NTextBox[16];

        private TextBox[] uiZoneNames = new TextBox[18];
        private NTextBox[] uiZoneLengths = new NTextBox[18];
        private NTextBox[] uiZoneValues = new NTextBox[18];
        private Label[] uiZoneEnabledLabels = new Label[18];
        private CheckBox[] uiZoneEnableds = new CheckBox[18];

        private bool isProfilePageCreated;

        private int[] tempData = new int[2];

        private Point[] defaultLocationPanel =
        {
            new Point(15, 7),
            new Point(343, 7),      //세팅, FTP 
            new Point(15, 211),
            new Point(343, 211),    //TC Count, Distance
            new Point(15, 352),     //Zone
        };

        private Size[] defaultSizePanel =
        {
            new Size(325, 198),
            new Size(430, 198),
            new Size(325, 135),
            new Size(430, 135),
            new Size(758, 139),
        };

        private int _rotationValue = 0;
        private int _zoneNumber;

        public bool SetHWStatus
        {
            get
            {
                return isProfilePageCreated;
            }
            set
            {
                isProfilePageCreated = value;
            }
        }

        public int SensorNo
        {
            get { return Convert.ToInt32(uiSensorNumber.Value); }
        }

        public int SensorDelayTime
        {
            get { return Convert.ToInt32(uiSensorReadingDelayTime.Value); }
        }

        public int DataReadTime
        {
            get { return Convert.ToInt32(uiSensorReadingTime.Value); }
        }

        public int DataReadEndTime
        {
            get
            {
                return Convert.ToInt32(uiSensorReadingEndTime.Value);
            }
        }

        public int ConveyorLength
        {
            get { return Convert.ToInt32(uiConveyorLength.Value); }
        }

        public int SensorOrigin
        {
            get { return Convert.ToInt32(uiSensorOrigin.Value); }
        }

        public int SensorInterval
        {
            get { return Convert.ToInt32(uiSensorInterval.Value); }
        }

        public int ZoneOrigin
        {
            get { return Convert.ToInt32(uiZoneOrigin.Value); }
        }

        private int AutoRotationMode
        {
            get { return uiAllAutoRotationEnabled.Checked ? 0 : _rotationValue; }
        }

        public int ZoneNumber
        {
            get { return Convert.ToInt32(uiZoneNumber.Value); }
        }

        public int LaneNumber
        {
            get
            {
                try
                {
                    return Convert.ToInt32(uiLaneNumber.Value);
                }
                catch
                {
                }
                return 1;
            }
        }

        public int[] MaxDensityValues
        {
            get
            {
                int[] ret = new int[uiZoneMaxDensityValues.Length];
                for (int i = 0; i < ret.Length; i++)
                {
                    ret[i] = uiZoneMaxDensityValues[i].GetIntValue();
                }
                return ret;
            }
        }

        public int[] MinDensityValues
        {
            get
            {
                int[] ret = new int[uiZoneMinDensityValues.Length];
                for (int i = 0; i < ret.Length; i++)
                {
                    ret[i] = uiZoneMinDensityValues[i].GetIntValue();
                }
                return ret;
            }
        }

        public string SelectedGlobalLanguage
        {
            get { return uiGlobalLanguageList.SelectedItem.ToString(); }
        }
        #endregion

        public SettingPage(Main _main)
        {
            InitializeComponent();

            main = _main;
            properties = _main.Pref;
            Dock = DockStyle.Fill;
            uiProfilerList.Items.Add(RPPMsOptionProperties.PROFILE_O210KA);

            InitializeAll();
        }

        private void LoadPREF()
        {
            chkRightToLeft.Checked = PREF.Get().RightToLeft;
            chkIsWafer.Checked = PREF.Get().IsWafer;
            chkUseDebugLog.Checked = PREF.Get().UseDebugLog;
            
        }

        private void SavePREF()
        {
            PREF.Get().RightToLeft = chkRightToLeft.Checked;
            PREF.Get().IsWafer = chkIsWafer.Checked;
            PREF.Get().UseDebugLog = chkUseDebugLog.Checked;

            PREF.Set();

            main.UseDebugLog(PREF.Get().UseDebugLog);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            MoveControlsToCenter();
        }

        private void uiZoneEnableds_CheckedChanged(object sender, EventArgs e)
        {
            var enable = sender as CheckBox;
            for (int i = 0; i < uiZoneEnableds.Length; i++)
            {
                if (enable.Equals(uiZoneEnableds[i]))
                {
                    uiZoneValues[i].Enabled = uiZoneNumber.Enabled || !enable.Checked;
                    return;
                }
            }
        }

        private void uiSaveButton_Click(object sender, EventArgs e)
        {
            var rst = MessageBox.Show(Langs.WOULD_YOU_WANT_TO_SAVE_THIS_SETTINGS, "TSM RPPM", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rst == DialogResult.Yes)
            {
                SaveSettings();

                main?.RestartRppmCom();
            }
        }

        private void uiZoneNumber_ValueChanged(object sender, EventArgs e)
        {
            InitializeZoneNumberUI();
        }

        private void uiSensorNumber_ValueChanged(object sender, EventArgs e)
        {
            int sensorNumber = uiSensorNumber.Value.ToInt();

            for (int i = 0; i < uiAutoRotationEnableds.Length; i++)
            {
                var visible = i < sensorNumber;

                uiAutoRotationEnableds[i].Visible = visible;
                uiZoneMaxDensityValues[i].Visible = visible;
                uiZoneMinDensityValues[i].Visible = visible;
                uiSensorNames[i].Visible = visible;
            }
        }

        private void uiPlcSerialPortList_SelectionChangeCommitted(object sender, EventArgs e)
        {
            var port = uiPlcSerialPortList.SelectedItem.ToString();
            var number = uiSensorNumber.Value.ToInt();
            var delay = uiSensorReadingDelayTime.Value.ToInt();
            var read = uiSensorReadingTime.Value.ToInt();
            var end = uiSensorReadingEndTime.Value.ToInt();

            main.RppmCom.ChangeSettings(port, number, delay, read, end, AutoRotationMode);
        }

        private void uiGlobalLanguageList_SelectionChangeCommitted(object sender, EventArgs e)
        {
            InitializeGlobalLanguage();
        }

        private void uiAllZoneEnableds_CheckedChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < uiZoneEnabledLabels.Length; i++)
            {
                uiZoneEnableds[i].Checked = uiAllZoneEnabled.Checked;
            }
        }

        private void uiAllApplyButton_ZoneLength_Click(object sender, EventArgs e)
        {
            int v = textDistanceRange.GetIntValue();
            if (v >= 0)
            {
                for (int i = 0; i < uiZoneLengths.Length; i++)
                {
                    uiZoneLengths[i].SetValue(v);
                }
            }
        }

        private void uiAllApplyButton_MaxDensities_Click(object sender, EventArgs e)
        {
            int v = uiMaxPpmLimit.GetIntValue();
            if (v >= 0)
            {
                for (int i = 0; i < uiZoneMaxDensityValues.Length; i++)
                {
                    uiZoneMaxDensityValues[i].SetValue(v);
                }
            }
        }

        private void uiAllApplyButton_MinDensities_Click(object sender, EventArgs e)
        {
            int v = uiMinPpmLimit.GetIntValue();
            if (v >= 0)
            {
                for (int i = 0; i < uiZoneMinDensityValues.Length; i++)
                {
                    uiZoneMinDensityValues[i].SetValue(v);
                }
            }
        }

        private void uiPlcSerialPortList_Click(object sender, EventArgs e)
        {
            InitializePlcSerialPortList();
        }

        private void uiAllAutoRotationEnabled_CheckedChanged(object sender, EventArgs e)
        {
            SetAutoRotMode();
        }

        private void uiAutoRotationEnableds_CheckedChanged(object sender, EventArgs e)
        {
            if (!uiAllAutoRotationEnabled.Checked)
            {
                _rotationValue = GetAutoRotationEnable(true);
            }
        }


        private int GetAutoRotationEnable(bool changeColor)
        {
            int ret = 0;
            for (int i = 0; i < uiAutoRotationEnableds.Length; i++)
            {
                if (uiAutoRotationEnableds[i].Checked)
                {
                    ret += (int)Math.Pow(2, i);
                }
                if (changeColor)
                {
                    uiAutoRotationEnableds[i].BackColor = uiAutoRotationEnableds[i].Checked ? SELECT_COLOR : UN_SELECT_COLOR;
                }
            }
            return ret;
        }

        public string GetSensorName(int index)
        {
            if (uiSensorNames != null && uiSensorNames.Length > index)
            {
                return uiSensorNames[index].Text;
            }
            return "Zone" + (index + 1);
        }

        public string GetZoneName(int index)
        {
            return uiZoneNames[index].Text;
        }

        private NTextBox GetNTextBox(int x, int y)
        {
            NamkangControls.NTextBox box = new NamkangControls.NTextBox();
            box.Location = new System.Drawing.Point(x, y);
            box.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            //box.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            box.SetDecimalPlace = 1;
            box.SetMax = 5000D;
            box.SetMin = 0D;
            box.Size = new System.Drawing.Size(ZONE_NAME_SIZE, 21);
            box.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            return box;
        }

        private TextBox GetTextBox(int x, int y)
        {
            TextBox box = new TextBox();
            box.Location = new System.Drawing.Point(x, y);
            box.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            box.TextAlign = HorizontalAlignment.Center;
            // box.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            box.MaxLength = 7;
            box.Size = new System.Drawing.Size(ZONE_NAME_SIZE, 21);
            box.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            return box;
        }

        private void InitUI_AutoRot(int value)
        {
            for (int i = 0; i < uiAutoRotationEnableds.Length; i++)
            {
                var use = value.IsBitOn(i);
                uiAutoRotationEnableds[i].Checked = use;
                uiAutoRotationEnableds[i].BackColor = use ? SELECT_COLOR : UN_SELECT_COLOR;
            }
        }


        public void SetRppmSerialPortState(bool error)
        {
            if (uiPlcSerialPortListLabel != null)
            {
                uiPlcLinkStatus.ButtonChecked = !error;
            }
        }

        public void SetZoneValue(int index, int temp)
        {
            if (uiZoneEnableds[index].Checked)
            {
                uiZoneValues[index].SetValue(temp);
            }

            int distance = uiZoneLengths[index].GetIntValue();
            temp = uiZoneValues[index].GetIntValue();
            main.ProfilePage.AddZoneDataPoints(index, distance, temp);
        }

        public void SetZoneSize(int i)
        {
            if (uiZoneNumber.Value != i)
            {
                if (i > 0)
                {
                    uiZoneNumber.Value = i;
                    InitializeZoneNumberUI();
                }
            }
        }

        public void SetZoneNumber(bool disconnected)
        {
            uiZoneNumber.Enabled = disconnected;

            int size = Convert.ToInt32(uiZoneNumber.Value);
            for (int i = 0; i < size; i++)
            {
                uiZoneValues[i].Enabled = !uiZoneEnableds[i].Checked || disconnected;
            }
        }

        private void SetAutoRotMode()
        {
            uiPnl_AutoRot.Visible = !uiAllAutoRotationEnabled.Checked;

            if (!uiAllAutoRotationEnabled.Checked)
            {
                InitUI_AutoRot(_rotationValue);
            }
        }

        public void SetZoneSerise()
        {
            if (uiZoneNumber.Enabled)
            {
                int size = Convert.ToInt32(uiZoneNumber.Value);

                for (int i = 0; i < size; i++)
                {
                    int temp = uiZoneValues[i].GetIntValue();
                    int dist = uiZoneLengths[i].GetIntValue();

                    main.ProfilePage.AddZoneDataPoints(i, dist, temp);
                }
            }
        }


        public void MoveControlsToCenter()
        {
            var halfWidth = Width / 2;
            var halfHeight = Height / 2;

            panel8.Location = new Point(halfWidth - (panel8.Width / 2), halfHeight - (panel8.Height / 2) - 10);
        }

        private void SaveSettings()
        {
            if (uiPlcSerialPortList.SelectedItem != null)
            {
                properties.SetSequencer = uiPlcSerialPortList.SelectedItem.ToString();
            }
            properties.SetProfilerModel = uiProfilerList.SelectedItem.ToString();
            properties.SetCVLength = Convert.ToInt32(uiConveyorLength.Value);

            properties.SetIpAddress = textFTPHostIP.Text;
            properties.SetPort = Convert.ToInt32(textPort.Text);
            properties.SetUserName = textUser.Text;
            properties.SetPassword = textPassword.Text;
            properties.SetEquipment = textEquipment.Text;

            properties.SetLanguage = uiGlobalLanguageList.SelectedItem.ToString();
            properties.SetDataSaveTime = Convert.ToInt32(uiLogInterval.Value);

            properties.SetN2SensorNo = Convert.ToInt32(uiSensorNumber.Value);
            properties.SetN2SensorFRQ = Convert.ToInt32(uiSensorReadingDelayTime.Value);
            properties.SetN2DataReadTime = Convert.ToInt32(uiSensorReadingTime.Value);
            properties.SetN2DataReadEndTime = Convert.ToInt32(uiSensorReadingEndTime.Value);

            properties.SetUseAutoChange = !uiAllAutoRotationEnabled.Checked;
            properties.SetAutoRotateValue = AutoRotationMode;
            properties.SetPcbSensorNo = Convert.ToInt32(uiLaneNumber.Value);

            properties.SetDistanceSensor = Convert.ToInt32(uiSensorOrigin.Value);
            properties.SetDistanceTCandTC = Convert.ToInt32(uiSensorInterval.Value);
            properties.SetDistanceTCandZone = Convert.ToInt32(uiZoneOrigin.Value);
            properties.SetZoneSize = Convert.ToInt32(uiZoneNumber.Value);


            for (int i = 0; i < properties.SetZoneDistance.Length; i++)
            {
                properties.SetZoneDistance[i] = uiZoneLengths[i].GetIntValue();
                properties.SetZoneTemps[i] = uiZoneValues[i].GetIntValue();
                properties.SetZoneNames[i] = uiZoneNames[i].Text;
                properties.SetZoneUseMMITemps[i] = uiZoneEnableds[i].Checked;
                if (i < uiZoneMaxDensityValues.Length)
                {
                    properties.SetZoneMaxPPM[i] = uiZoneMaxDensityValues[i].GetIntValue();
                    properties.SetZoneMinPPM[i] = uiZoneMinDensityValues[i].GetIntValue();
                    properties.SetZoneNameByTables[i] = uiSensorNames[i].Text;
                }
            }
            properties.SetUseAutoRot = uiAllAutoRotationEnabled.Checked;

            for (int i = 0; i < uiAutoRotationEnableds.Length; i++)
            {
                properties.SetUseAutoRotChecks[i] = uiAutoRotationEnableds[i].Checked;
            }

            main?.ProfilePage?.NotifyDataSaveTimeChanged();

            Settings.Save(properties);

            SavePREF();
        }



        public void ChangeGlobalLanguage(string selectedLanguage = null)
        {
            if (selectedLanguage != null)
            {
                uiNotice.SetLanguage(selectedLanguage);
            }

            uiPlcSerialPortListLabel.Text = Langs.SETTING_TEMP_CONTROLLER_PORT;
            uiProfilerListLabel.Text = Langs.SETTING_PROFILER_MODEL;
            uiLogIntervalLabel.Text = Langs.SETTING_N2_PPM_BACKUP_TIME;
            uiConveyorLengthLabel.Text = Langs.SETTING_CV_LENGTH;

            label5.Text = Langs.SETTING_FTP_HOST_IP;
            label6.Text = Langs.SETTING_FTP_PORT;
            label7.Text = Langs.SETTING_FTP_USER;
            label8.Text = Langs.SETTING_FTP_PASSWORD;
            label9.Text = Langs.SETTING_FTP_EQUIPMENT;

            uiSensorNumberLabel.Text = Langs.SETTING_N2_SENSOR_NO;
            uiSensorDelayTimeLabel.Text = Langs.SETTING_N2_SENSOR_FRQ;
            uiSensorReadingTimeLabel.Text = Langs.SETTING_DATA_READ_TIME;
            uiSensorReadingEndTimeLabel.Text = Langs.SETTING_DATA_READ_END_TIME;
            uiLaneNumberLabel.Text = Langs.SETTING_PCB_SENSOR_NO;

            uiSensorOriginLabel.Text = Langs.SETTING_PCB_COUNT_SENSOR_N2_SENSOR;
            uiSensorIntervalLabel.Text = Langs.SETTING_N2_SENSOR_AND_N2_SENSOR;
            uiZoneOriginLabel.Text = Langs.SETTING_1ST_N2_SENSOR_AND_1ST_ZONE;

            uiAllApplyButton_ZoneLength.Text = Langs.SETTING_ALL_APPLY;
            uiGlobalLanguageListLabel.Text = Langs.SETTING_LANGUAGE;
            uiSaveButton.Text = Langs.SETTING_SAVE;

            uiAllApplyButton_MaxDensities.Text = Langs.SETTING_ALL_APPLY;
            uiAllApplyButton_MinDensities.Text = Langs.SETTING_ALL_APPLY;

            groupBox1.Text = Langs.SETTING_GROUP_FTP;
            uiGeneralSettingGroup.Text = Langs.SETTING_GROUP_SETTING;
            uiSensorSettingGroup1.Text = Langs.SETTING_GROUP_N2_SENSOR_SETTING;
            uiSensorSettingGroup2.Text = Langs.SETTING_GROUP_N2_SENSOR_DISTANCE;
            uiZoneSettingGroup.Text = Langs.SETTING_GROUP_INFORMATION_ZONE;

            label19.Text = Langs.SETTING_DISTANCE;
            uiSensorNamesLabel.Text = Langs.SETTING_TABLE_ZONE_NAME;
            uiZoneNamesLabel.Text = Langs.SETTING_MMI_ZONE_NAME;
            uiZoneLengthLabel.Text = Langs.SETTING_UNIT_DISTANCE;
            uiZoneValuesLabel.Text = Langs.SETTING_UNIT_TEMPERATURE;
            uiAllZoneEnabled.Text = Langs.SETTING_MMI_TEMPERATURE;
            uiAllAutoRotationEnabled.Text = Langs.SETTING_AUTO_ROTATE;
            uiMaxDensitiesLabel.Text = Langs.SETTING_MAX_PPM;
            label26.Text = Langs.SETTING_MAX_PPM;
            label28.Text = Langs.SETTING_MIN_PPM;
            uiMinDensitiesLabel.Text = Langs.SETTING_MIN_PPM;
            lblRightToLeft.Text = Langs.Setting_RightToLeft;
        }

        private void uiShowDebugLogButton_Click(object sender, EventArgs e)
        {
            try
            {
                Debugs.Get.RPPM.ShowLog();
            }
            catch (Exception ex)
            {
                Debugs.Get.RPPM.Error(ex);
                MsgBox2.ShowDialog(this, "RPPM ERROR", $"{ex.Message}\r\n{ex.StackTrace}", TsmLangs.OK);
            }
        }

        private void uiBtnOption_Click(object sender, EventArgs e)
        {
            try
            {
                var opt = new OptionDialog();
                var rst = opt.ShowDialog(this);
                if (rst == DialogResult.OK)
                {

                }
                opt.Dispose();
                opt = null;
            }
            catch (Exception ex)
            {
                Debugs.Get.RPPM.Error(ex);
            }
        }
    }
}
