using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using System.IO;
using System.Collections;
using System.Runtime.InteropServices;
using NamkangControls;
using TSM_Reflow.Controls;
using System.Net;
using System.Net.Sockets;
using System.Globalization;
using System.Threading;
using TsmReference;
using System.Linq;

namespace TSM_Reflow
{
    public partial class ConfigurationDialog
    {
        #region Fields
        public event TEvent Applied;

        public static int VISIBLE_ALL = 0;
        public static int VISIBLE_HEATER_STEP = 1;
        public static int VISIBLE_FLUX_VOLTAGE = 2;
        public static string DEFAULT_LANGUAGE = "English";
        public static string[] CVS_ITEMS = { "Cm", "M", "Inch", "mm" };
        public static string[] BLOWER_ITEMS = { "Hz", "RPM" };
        public static string[] LANGUAGE_ITEMS = { "Korean", "English" };
        public static string[] IMAGE_TYPES = { "TYPE1", "TYPE2", "TYPE3", "TYPE4", "TYPE5", "TYPE6", "TYPE7", "TYPE8" };

        private const string PASSWORD = "1111";
        private const int MAX_CHANNEL = 32;
        private const int MAX_TEMP = 400;

        private int TOP_HEATER_STEP = 0;
        private int BOTTOM_HEATER_STEP = 1;
        private int FRONT_HEATER_STEP = 2;
        private int COOL_HEATER_STEP = 3;
        private int EXIT_HEATER_STEP = 4;

        private Main main;
        private PREF _preference;

        private Label[] uiMain_Lbl_TmpOffset = new Label[19];
        private NTextBox[] uiMain_Tbx_TmpOffset_Top = new NTextBox[19];
        private NTextBox[] uiMain_Tbx_TmpOffset_Bot = new NTextBox[19];

        private Label[] uiLmt_Lbl_Tmp = new Label[16];
        private NTextBox[] uiLmt_Tbx_TmpTop_Upper = new NTextBox[16];
        private NTextBox[] uiLmt_Tbx_TmpTop_Lower = new NTextBox[16];

        private NTextBox[] uiLmt_Tbx_TmpBot_Upper = new NTextBox[16];
        private NTextBox[] uiLmt_Tbx_TmpBot_Lower = new NTextBox[16];

        private NTextBox[] uiMain_Txt_TCChannels = new NTextBox[38];
        private NTextBox[] uiMain_Txt_DisableTCChannels = new NTextBox[32];

        private Label[] uiLmt_Lbl_BMS = new Label[5];
        private NTextBox[] uiLmt_Tbx_BmsUpper = new NTextBox[5];
        private NTextBox[] uiLmt_Tbx_BmsLower = new NTextBox[5];

        private Label[] uiLmt_Lbl_CVS = new Label[2];
        private NTextBox[] uiLmt_Tbx_CvsUpper = new NTextBox[2];
        private NTextBox[] uiLmt_Tbx_CvsLower = new NTextBox[2];

        private Label[] uiLmt_Lbl_CVW = new Label[2];
        private NTextBox[] uiLmt_Tbx_CvwUpper = new NTextBox[2];
        private NTextBox[] uiLmt_Tbx_CvwLower = new NTextBox[2];

        private TextBox[] uiMaintenanceMessageTexts = new TextBox[10];
        private Label[] uiLbl_MaintenanceMessages = new Label[10];

        private Label[][][] HeaterStepLabels = new Label[2][][];
        private CheckBox[][][] HeaterStepTopChecks = new CheckBox[2][][];
        private CheckBox[][][] HeaterStepBottomChecks = new CheckBox[2][][];

        private CheckBox[][][] _heatingStepEntryExitCheckBoxes = new CheckBox[2][][];
        private CheckBox[][][] HeaterStepCoolChecks = new CheckBox[2][][];

        private List<NTextBox> uiTbx_CoolingSettingLimits = new List<NTextBox>();

        // 261107 jdh 알람5 추가
        private Label[] uiLblList_AlarmMsg = new Label[50 + 16 + 16];
        //private Label[] uiLblList_AlarmMsg = new Label[50 + 16];
        private TextBox[] uiTbxList_AlarmMsg = new TextBox[50 + 16 + 16];
        //private TextBox[] uiTbxList_AlarmMsg = new TextBox[50 + 16];

        private NFluxVoltageControl[] CtrPSASettings = new NFluxVoltageControl[10];

        private CheckBox[] ChkTopSensors = new CheckBox[16];
        private CheckBox[] ChkBotSensors = new CheckBox[16];
        private CheckBox[] ChkCoolSensors = new CheckBox[16];
        private CheckBox[] chkFmsCirculatingMotors = new CheckBox[3];
        private CheckBox[] chkFmsCoolingMotors = new CheckBox[6];
        private CheckBox[] chkAutoCleaningMotors = new CheckBox[2];

        private Label[] InputAddr1 = new Label[64];
        private TextBox[] InputName1 = new TextBox[64];
        private Label[] InputAddr2 = new Label[64];
        private TextBox[] InputName2 = new TextBox[64];

        private Label[] OutputAddr1 = new Label[64];
        private TextBox[] OutputName1 = new TextBox[64];
        private Label[] OutputAddr2 = new Label[64];
        private TextBox[] OutputName2 = new TextBox[64];

        private bool _reStart;
        private int VisibleStep;
        #endregion
    }
}
