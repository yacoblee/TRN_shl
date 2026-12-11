using Ajinextek;
using DeokilDIA.Data;
using DongAElectricParts.Config;
using LgitGwangju.Model;
using LgitGwangju.View;
using NamkangControls;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using TSM_Reflow.Controls;
using TsmReference;

namespace TSM_Reflow.File
{
    public partial class RecipeForm : Form
    {
        #region Events
        public event TEvent<string> RcpChangedByUser;
        public event TEvent<string> RcpCreated;
        public event TEvent<string> RcpDeleted;
        public event TEvent<string> RcpRevised;
        public event TEvent<string> RcpChangedByComm;
        #endregion

        #region Enums
        private enum PNL_MODE { POP = 0 };
        #endregion

        #region Properties
        public bool IsSleepMode { get; set; } = false;
        #endregion

        #region Variables
        public static bool IsOpen = false;

        public const int MODE_NA = -1;
        public const int MODE_LOAD = 0;
        public const int MODE_MODIFY = 1;
        public const int MODE_CREATE = 2;
        public const int MODE_DELETE = 3;
        public const int MODE_AUTO_READ = 4;
        public const int MODE_SETTING_CHANGE = 5;
        public const int MODE_SLEEP_MODE = 6;

        private const int OFFSET = 1;

        private Label[] LblTempNamesTop;
        private Label[] LblTempNamesBot;
        private Label[] LblBmsNames;
        private NTextBox[] TxtTmpValues;
        private NTextBox[] TxtBmsValues;
        private NTextBox[] TxtCvsValues;
        private TTextBox[] TxtCvwValues;
        private NTextBox[] TxtAcwValues;
        private List<TextBox> TxtTmpUslValues;
        private List<TextBox> TxtTmpLslValues;

        private Main _main;
        private int _heatZoneNum;
        private int _coolZoneNum;
        private int _frontZoneNum;
        private int _mode = MODE_NA;
        private string _autoFilePath;
        private Bitmap _m;
        private Hashtable _gemSvidList = new Hashtable();
        #endregion

        private IRF _irf;

        // 260929 jdh 동아전기 부품
        private CustomPanel _pnlDongAElectricPartsModelName;
        private TextBox _txtDongAElectricPartsModelName;
        private bool DongAElectricPartsModelNameIsOk;
        //private Label lblModelIsExist;

        // 동아전기부품 바코드와 매칭시키기위한 모델명 텍스트 박스 추가
        public void InitModelTextBoxDongAElectricParts()
        {
            if (PREF2.Get.IsDongAElectricParts)
            {
                if (_pnlDongAElectricPartsModelName == null)
                {
                    // 패널 설정
                    _pnlDongAElectricPartsModelName = new CustomPanel();
                    _pnlDongAElectricPartsModelName.BackColor = Color.FromArgb(239, 246, 253);
                    _pnlDongAElectricPartsModelName.BorderColor = SystemColors.MenuHighlight;
                    _pnlDongAElectricPartsModelName.BorderStyle = BorderStyle.FixedSingle;
                    _pnlDongAElectricPartsModelName.Curvature = 1;
                    _pnlDongAElectricPartsModelName.LabelPanel = SystemColors.Window;
                    _pnlDongAElectricPartsModelName.Location = new Point(13, 815);
                    _pnlDongAElectricPartsModelName.Name = "_pnlDongAElectricPartsModelName";
                    _pnlDongAElectricPartsModelName.Size = new Size(942, 86);
                    _pnlDongAElectricPartsModelName.UseLabel = false;

                    // 패널 이름 배경 UI
                    CustomPanel pnlPanelNameBackground = new CustomPanel();
                    pnlPanelNameBackground.Location = new Point(0, 0);
                    pnlPanelNameBackground.BackColor = Color.FromArgb(154, 192, 236);
                    pnlPanelNameBackground.BackColor2 = Color.FromArgb(181, 214, 242);
                    pnlPanelNameBackground.BorderColor = SystemColors.MenuHighlight;
                    pnlPanelNameBackground.BorderStyle = BorderStyle.FixedSingle;
                    pnlPanelNameBackground.Curvature = 1;
                    pnlPanelNameBackground.GradientMode = CustomPanel.LinearGradientModes.Vertical;
                    pnlPanelNameBackground.LabelPanel = SystemColors.Window;
                    pnlPanelNameBackground.Location = new Point(0, 0);
                    pnlPanelNameBackground.Name = "_pnlDongAElectricPartsPanelNameBackground";
                    pnlPanelNameBackground.Size = new Size(_pnlDongAElectricPartsModelName.Width, 33);
                    pnlPanelNameBackground.UseLabel = false;
                    _pnlDongAElectricPartsModelName.Controls.Add(pnlPanelNameBackground);

                    // 패널 이름 라벨
                    Label lblPanelName = new Label();
                    lblPanelName.AutoSize = true;
                    lblPanelName.Font = new Font("굴림", 8.25F, FontStyle.Bold, GraphicsUnit.Point, (byte)129);
                    lblPanelName.ForeColor = Color.Black;
                    lblPanelName.Location = new Point(15, 10);
                    lblPanelName.Name = "_lblDongAElectricPartsPanelName";
                    lblPanelName.Size = new Size(69, 11);
                    lblPanelName.Text = Langs.DongAElectricPartsModelName;
                    pnlPanelNameBackground.Controls.Add(lblPanelName);

                    // 텍스트 박스에 모델 설정할 때 기존에 설정된 모델명이 있을경우 경고하기 위한 라벨
                    //lblModelIsExist = new Label();
                    //lblModelIsExist.Location = new Point(115, 10);
                    //lblModelIsExist.AutoSize = true;
                    //lblModelIsExist.Font = new Font("굴림", 8.25F, FontStyle.Bold, GraphicsUnit.Point, (byte)129);
                    //lblModelIsExist.ForeColor = Color.Crimson;
                    //lblModelIsExist.Name = "_lblDongAElectricPartsModelIsExist";
                    //lblModelIsExist.Size = new Size(69, 11);
                    //lblModelIsExist.Text = Langs.DongAElectricPartsModelNameIsAlreadyExist;
                    //lblModelIsExist.Visible = false;
                    //pnlPanelNameBackground.Controls.Add(lblModelIsExist);

                    // 모델명 텍스트 박스
                    _txtDongAElectricPartsModelName = new TextBox();
                    _txtDongAElectricPartsModelName.Location = new Point(38, 38);
                    _txtDongAElectricPartsModelName.Font = new Font("굴림", 8.25F, FontStyle.Regular, GraphicsUnit.Point, (byte)129);
                    _txtDongAElectricPartsModelName.Name = "_txtDongAElectricPartsModelName";
                    _txtDongAElectricPartsModelName.Size = new Size(873, 42);
                    _txtDongAElectricPartsModelName.ReadOnly = _mode == MODE_MODIFY ? false : true;
                    _txtDongAElectricPartsModelName.CharacterCasing = CharacterCasing.Upper;
                    if (_mode == MODE_MODIFY) { _txtDongAElectricPartsModelName.TextChanged += _txtDongAElectricPartsModelName_TextChanged; }
                    _txtDongAElectricPartsModelName.Multiline = true;
                    _pnlDongAElectricPartsModelName.Controls.Add(_txtDongAElectricPartsModelName);

                    // 기타 UI 설정
                    customPanel1.Controls.Add(_pnlDongAElectricPartsModelName);
                    customPanel1.Height = customPanel1.Height + 100;
                    this.Height = this.Height + 100;
                    BtnPrint.Location = new Point(533, BtnPrint.Location.Y + 100);
                    BtnOK.Location = new Point(678, BtnOK.Location.Y + 100);
                    BtnCancel.Location = new Point(823, BtnCancel.Location.Y + 100);
                }
            }
        }

        private void _txtDongAElectricPartsModelName_TextChanged(object sender, EventArgs e)
        {
            CheckDongAElectricPartsModelName();
        }
        private void CheckDongAElectricPartsModelName()
        {
            if (_txtDongAElectricPartsModelName.Text == "")
            {
                DongAElectricPartsModelNameIsOk = true;
                if (_mode == MODE_MODIFY)
                {
                    _txtDongAElectricPartsModelName.BackColor = DongAElectricPartsModelNameIsOk ? Color.White : Color.Pink;
                }
                else
                {
                    _txtDongAElectricPartsModelName.BackColor = SystemColors.Control;
                }
            }
            else
            {
                int modelStringLength = DongAElectricPartsConfig.Get.ModelStringLength;
                string[] modelNames = _txtDongAElectricPartsModelName.Text.Split(',');

                DongAElectricPartsModelNameIsOk = modelStringLength > 0 && modelNames.All(x => x.Length == modelStringLength);

                if (_mode == MODE_MODIFY)
                {
                    _txtDongAElectricPartsModelName.BackColor = DongAElectricPartsModelNameIsOk ? Color.White : Color.Pink;
                }
                else
                {
                    _txtDongAElectricPartsModelName.BackColor = SystemColors.Control;
                }
            }
        }

        //private void _txtDongAElectricPartsModelName_TextChanged(object sender, EventArgs e)
        //{
        //    if (LstFileNameList.SelectedItem == null || _txtDongAElectricPartsModelName.Text == "")
        //    {
        //        lblModelIsExist.Visible = false;
        //        return;
        //    }

        //    string selectedRecipeName = Path.GetFileNameWithoutExtension(LstFileNameList.SelectedItem.ToString());

        //    string[] modelNames = DongAElectricPartsGetModelNameList(_txtDongAElectricPartsModelName.Text.ToUpperInvariant());

        //    var recipeModelList = DongAElectricParts.Config.RecipeModelConfig.Get.RecipeModelList;

        //    bool isVisible = false;
        //    string findRecipeName = "";
        //    for (int i = 0; i < recipeModelList.Count; i++)
        //    {
        //        if (isVisible) { break; }

        //        if (recipeModelList[i].RecipeName != selectedRecipeName)
        //        {
        //            for (int j = 0; j < modelNames.Length; j++)
        //            {
        //                if (recipeModelList[i].ModelNameList.Contains(modelNames[j]))
        //                {
        //                    isVisible = true;
        //                    findRecipeName = recipeModelList[i].RecipeName;
        //                    break;
        //                }
        //            }
        //        }
        //    }

        //    if (isVisible) { lblModelIsExist.Text = Langs.DongAElectricPartsModelNameIsAlreadyExist + $" [{findRecipeName}.tsm]"; }
        //    else { lblModelIsExist.Text = Langs.DongAElectricPartsModelNameIsAlreadyExist; }
        //    lblModelIsExist.Visible = isVisible;
        //}

        #region MainProcess
        public RecipeForm(Main main, int mode)
        {
            InitializeComponent();

            _irf = main;
            this._main = main;
            this._mode = mode;
            this._heatZoneNum = PREF.Get().SetZoneNo * 2;
            this._coolZoneNum = PREF.Get().SetCoolZoneUse ? PREF.Get().Options_OnlyUse1stCoolZone ? 1 : PREF.Get().SetCoolNo : 0;
            this._frontZoneNum = PREF.Get().SetFrontZoneUse ? 1 : 0;

            this.TxtRecipeDirPath.Text = Path.GetDirectoryName(PREF.Get().SetCurrentJobFileName);

            InitLblTempNames();
            InitTxtTempValues();
            InitTxtBmsValues();
            InitTxtCvsValues();
            InitTxtCvwValues();
            InitTxtAcwValues();

            CbbSubFanUse.Items.Add("ON");
            CbbSubFanUse.Items.Add("OFF");
            CbbSubFanUse.SelectedItem = "OFF";

            CmbAirType.Items.Add("N2");
            CmbAirType.Items.Add("Air");
            CmbAirType.SelectedItem = "Air";

            CmbAirUnit.Items.Add("PPM");
            CmbAirUnit.Items.Add("%");
            CmbAirUnit.SelectedItem = "PPM";

            TxtAirValue.Visible = true;

            // 시스템 설정에서 에어 모드로 설정한 경우,
            if (PREF.Get().SetAirMode)
            {
                LblAirUnit.Visible = false;
                LblAirValue.Visible = false;
                LblAirType.Visible = false;

                CmbAirType.Visible = false;
                TxtAirValue.Visible = false;
                CmbAirUnit.Visible = false;

                LblEcoPSAValue.Visible = false;
                LblFlowRate1.Visible = false;
                LblFlowRate2.Visible = false;
                LblFlowRate3.Visible = false;
                LblFlowRate4.Visible = false;
                LblFlowRate5.Visible = false;

                TxtFlowLiterPerMinute.Visible = false;
                TxtFlowCubicMeterPerSecond.Visible = false;
                TxtFlowSCFH.Visible = false;
                TxtFlowO2Level.Visible = false;
                TxtFlowSwingTimeSecond.Visible = false;

            }
            else
            {
                // 시스템 설정에서 질소 모드를 설정한 경우,
                CmbAirType.Enabled = _mode == MODE_MODIFY;
                CmbAirUnit.Enabled = _mode == MODE_MODIFY;

                if (PREF.Get().SetN2ModeOnly)
                {
                    CmbAirType.SelectedItem = "N2";
                }
                else if (PREF.Get().SetAirMode)
                {
                    CmbAirType.SelectedItem = "Air";
                }
                else
                {
                    if (_mode == MODE_SETTING_CHANGE)
                    {
                        CmbAirType.SelectedItem = PV.Get.AirMode == "N2" ? "N2" : "Air";
                    }
                    else
                    {
                        CmbAirType.SelectedItem = JOB.Buf.AirType == JOB.AMODE.N2 ? "N2" : "Air";
                    }
                }

                bool b = CmbAirType.SelectedItem != null && CmbAirType.SelectedItem.Equals("Air");
                LblAirUnit.Visible = !b;
                LblAirValue.Visible = !b;
                TxtAirValue.Visible = !b;
                CmbAirUnit.Visible = !b;

                if (main.IsPPM())
                {
                    CmbAirUnit.SelectedItem = "PPM";
                }
                else
                {
                    CmbAirUnit.SelectedItem = "%";
                }

                TxtAirValue.SetMin = !main.IsPPM() ? PREF.Get().SetPpmPercentLowerLimit : PREF.Get().SetPpmLowerLimit;
                TxtAirValue.SetMax = !main.IsPPM() ? PREF.Get().SetPpmPercentUpperLimit : PREF.Get().SetPpmUpperLimit;
                TxtAirValue.SetFloat = PREF.Get().OPT_UseFloatPointForN2 || !main.IsPPM();
                TxtAirValue.ReadOnly = _mode != MODE_MODIFY;
            }

            CbbSubFanUse.Enabled = _mode == MODE_MODIFY;

            TxtPcbStopCheckTime.SetMin = PREF.Get().SetPcbStopLowerLimit;
            TxtPcbStopCheckTime.SetMax = PREF.Get().SetPcbStopUpperLimit;
            TxtPcbStopCheckTime.ReadOnly = _mode != MODE_MODIFY;
            //nTextBox6.SetValue(this.main.PcbStopTime);

            TxtSmemaInterval.SetMax = 60;
            TxtSmemaInterval.ReadOnly = _mode != MODE_MODIFY;

            TxtN2BlockingTime.SetMax = 60;
            //nTextBox8.SetValue(this.main.N2StopTime);
            TxtN2BlockingTime.ReadOnly = _mode != MODE_MODIFY;
            TxtFileName.ReadOnly = _mode != MODE_CREATE;
            //textN2StopTime.KeyUp += new System.Windows.Forms.KeyEventHandler(this.text_KeyUp_Action);
            //checkSubCool.Checked = (this.main.exeFlag & Utils.A12) == Utils.A12;

            //label_File_Inverter.Text = Language.Language.getString(label_File_Inverter.Name) + " (" + Preference.Get().GetBlowerUnitString() + ")";
            //label_File_CVSpeed.Text = Language.Language.getString(label_File_CVSpeed.Name) + " (" + Preference.Get().GetCvsUnitString() + "/min)";
            this.Text = _mode == MODE_DELETE ? Langs.DELETE :
                        _mode == MODE_MODIFY ? Langs.EDIT :
                        _mode == MODE_CREATE ? Langs.SAVE_AS :
                        _mode == MODE_LOAD ? Langs.OPEN :
                        _mode == MODE_AUTO_READ ? Langs.AUTO_OPEN :
                        "NA";

            if (_mode == MODE_CREATE || _mode == MODE_SETTING_CHANGE)
            {
                LstFileNameList.Enabled = false;
                LoadData();
                string filename = Path.GetFileName(PREF.Get().SetCurrentJobFileName);
                TxtFileName.Text = filename.Substring(0, filename.LastIndexOf('.'));
            }

            if (_mode == MODE_MODIFY)
            {
                BtnAllApply.Visible = true;
                TxtAllApply.Visible = true;

                BtnAllApplyTemp.Visible = true;
                TxtAllApplyTemp.Visible = true;
            }
            else
            {
                BtnAllApply.Visible = false;
                TxtAllApply.Visible = false;

                BtnAllApplyTemp.Visible = false;
                TxtAllApplyTemp.Visible = false;
            }

            LblBot.Visible = !PREF.Get().SetTopTempControlModel;

            InitPnlTempUslLsl();

            AddTxtTempUslValues();

            AddTxtTempLslValues();

            AddPnlTempUslLslValues();

            SetMode(_mode);

            for (int idx = 0; idx < TxtTmpUslValues.Count; idx++)
            {
                TxtTmpUslValues[idx].Text = main.RD2300_TmpErrUcl[idx].ToString();
            }

            for (int idx = 0; idx < TxtTmpLslValues.Count; idx++)
            {
                TxtTmpLslValues[idx].Text = main.RD2400_TmpErrLcl[idx].ToString();
            }

            // 260923 jdh
            InitModelTextBoxDongAElectricParts();
        }

        public RecipeForm(Main main, int mode, string fileName) : this(main, mode)
        {
            if (LstFileNameList.Items.Contains(fileName))
            {
                LstFileNameList.SelectedItem = fileName;
                SelectJobFile();
            }
        }

        private void LoadData()
        {
            int index = 0;

            for (int i = 0; i < TxtTmpValues.Length; i++)
            {
                if (i % 2 == 0)
                {
                    TxtTmpValues[i].SetValue(_main.SV_TMP[index++]);
                }
                else
                {
                    if (PREF.Get().SetTopTempControlModel || (i >= _heatZoneNum))
                    {
                    }
                    else
                    {
                        TxtTmpValues[i].SetValue(_main.SV_TMP[index++]);
                    }
                }
            }

            for (int i = 0; i < TxtBmsValues.Length; i++)
            {
                TxtBmsValues[i].SetValue(PV.Get.BmsSv[i]);
            }

            if (TxtCvsValues != null)
            {
                for (int i = 0; i < TxtCvsValues.Length; i++)
                {
                    TxtCvsValues[i].SetValue(PV.Get.CvsSvConverted[i]);
                }
            }

            if (TxtCvwValues != null)
            {
                for (int i = 0; i < TxtCvwValues.Length; i++)
                {
                    TxtCvwValues[i].Decimal = PV.Get.CvwSvs[i];
                }
            }

            if (PREF.Get().AcwUsed)
            {
                for (var i = 0; i < TxtAcwValues?.Length; i++)
                {
                    TxtAcwValues[i].SetValue((double)PV.Get.AcwSvs[i]);
                }
            }

            if (!PREF.Get().SetAirMode)
            {
                TxtAirValue.SetValue(PV.Get.AirSv);

                if (PREF.Get().UsePSASettings)
                {
                    var i = PREF.Get().PSASettingIndex;
                    var settings = PREF.Get().PSASettings;

                    if (0 <= i && i < settings.Length)
                    {
                        var flow = settings[i].Flow; // Liter Per Minute.

                        TxtFlowLiterPerMinute.Text = flow.ToString();                   // Flow. Liter Per Minute.
                        TxtFlowCubicMeterPerSecond.Text = (flow * 0.06f).ToString();         // Flow. Cubic meter per second.
                        TxtFlowSCFH.Text = (flow * 2.11888f).ToString();      // Flow. SCFH. standard cubic feet per hour.
                        TxtFlowO2Level.Text = settings[i].O2Level.ToString();  // O2 ppm.
                        TxtFlowSwingTimeSecond.Text = settings[i].SwingTimeD234.ToString();  // Swing Time.
                    }
                }
            }

            TxtPcbStopCheckTime.SetValue(PV.Get.D286PcbStopErrorCheckTime);
            TxtN2BlockingTime.SetValue(PV.Get.D261N2BlockingTime);
            TxtSmemaInterval.SetValue(PV.Get.D260SmemaInterval.ToDouble());
            CbbSubFanUse.SelectedItem = PV.Get.D39Readonly[12] ? "ON" : "OFF";
        }

        private void SetMode(int mode)
        {
            if (mode < MODE_NA && mode > MODE_SETTING_CHANGE)
                return;

            switch (mode)
            {
                case MODE_MODIFY:
                    SetReadOnly(TxtTmpUslValues, false);
                    SetReadOnly(TxtTmpLslValues, false);
                    break;

                default:
                    SetReadOnly(TxtTmpUslValues, true);
                    SetReadOnly(TxtTmpLslValues, true);
                    break;
            }
        }

        private void InitPnlTempUslLsl()
        {
            PnlTempUsls.ColumnStyles[0].SizeType = SizeType.Percent;
            PnlTempUsls.ColumnStyles[0].Width = 50f;

            PnlTempLsls.ColumnStyles[0].SizeType = SizeType.Percent;
            PnlTempLsls.ColumnStyles[0].Width = 50f;

            int totalZoneNum = (_heatZoneNum / 2) + _frontZoneNum + _coolZoneNum + PREF2.Get.CountExitZone;

            for (int i = 1; i < totalZoneNum; i++)
            {
                PnlTempUsls.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, PnlTempUsls.ColumnStyles[0].Width));
                PnlTempLsls.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, PnlTempLsls.ColumnStyles[0].Width));
            }
        }

        private void AddTxtTempUslValues()
        {
            TxtTmpUslValues = new List<TextBox>();

            int loopEnd = _heatZoneNum + _frontZoneNum + _coolZoneNum + PREF2.Get.CountExitZone;

            for (int i = 0; i < loopEnd; i++)
            {
                TxtTmpUslValues.Add(new TextBox
                {
                    Text = "0",
                    Dock = DockStyle.Fill,
                    Margin = new Padding(1, 0, 1, 0),
                    Font = new Font("굴림", 8.5f, FontStyle.Regular)
                });
            }
        }

        private void AddTxtTempLslValues()
        {
            TxtTmpLslValues = new List<TextBox>();

            int loopEnd = _heatZoneNum + _frontZoneNum + _coolZoneNum + PREF2.Get.CountExitZone;

            for (int i = 0; i < loopEnd; i++)
            {
                TxtTmpLslValues.Add(new TextBox
                {
                    Text = "0",
                    Dock = DockStyle.Fill,
                    Margin = new Padding(1, 0, 1, 0),
                    Font = new Font("굴림", 8.5f, FontStyle.Regular)
                });
            }
        }

        private void AddPnlTempUslLslValues()
        {
            if (PREF.Get().SetDirectionLeftToRight)
            {
                var index = 0;

                for (int idx = 0; idx < PREF.Get().SetZoneNo; idx++, index++)
                {
                    PnlTempUsls.Controls.Add(TxtTmpUslValues[2 * idx + 0], index, 0);
                    PnlTempLsls.Controls.Add(TxtTmpLslValues[2 * idx + 0], index, 0);

                    PnlTempUsls.Controls.Add(TxtTmpUslValues[2 * idx + 1], index, 1);
                    PnlTempLsls.Controls.Add(TxtTmpLslValues[2 * idx + 1], index, 1);
                }

                if (PREF.Get().SetFrontZoneUse)
                {
                    PnlTempUsls.Controls.Add(TxtTmpUslValues[PREF.Get().IdxEntryZone], index, 0);
                    PnlTempLsls.Controls.Add(TxtTmpLslValues[PREF.Get().IdxEntryZone], index, 0);
                    index++;
                }

                if (PREF.Get().SetCoolZoneUse)
                {
                    if (PREF.Get().Options_OnlyUse1stCoolZone)
                    {
                        PnlTempUsls.Controls.Add(TxtTmpUslValues[PREF.Get().IdxCoolZone], index, 0);
                        PnlTempLsls.Controls.Add(TxtTmpLslValues[PREF.Get().IdxCoolZone], index, 0);
                        index++;
                    }
                    else
                    {
                        for (int idx = 0; idx < _coolZoneNum; idx++, index++)
                        {
                            PnlTempUsls.Controls.Add(TxtTmpUslValues[idx + PREF.Get().IdxCoolZone], index, 0);
                            PnlTempLsls.Controls.Add(TxtTmpLslValues[idx + PREF.Get().IdxCoolZone], index, 0);
                        }
                    }
                }

                if (PREF2.Get.UseExitZone)
                {
                    PnlTempUsls.Controls.Add(TxtTmpUslValues[PREF2.Get.IndexExitZone], index, 0);
                    PnlTempLsls.Controls.Add(TxtTmpLslValues[PREF2.Get.IndexExitZone], index, 0);
                }
            }
            else
            {
                int idx2 = 0;

                if (PREF2.Get.UseExitZone)
                {
                    PnlTempUsls.Controls.Add(TxtTmpUslValues[PREF2.Get.IndexExitZone], idx2, 0);
                    PnlTempLsls.Controls.Add(TxtTmpLslValues[PREF2.Get.IndexExitZone], idx2, 0);
                    idx2++;
                }

                if (PREF.Get().SetCoolZoneUse)
                {
                    int coolZoneIdx = PREF.Get().IdxCoolZone;
                    if (PREF.Get().Options_OnlyUse1stCoolZone)
                    {
                        PnlTempUsls.Controls.Add(TxtTmpUslValues[_coolZoneNum - 1 + coolZoneIdx], idx2, 0);
                        PnlTempLsls.Controls.Add(TxtTmpLslValues[_coolZoneNum - 1 + coolZoneIdx], idx2, 0);
                    }
                    else
                    {
                        for (int idx = _coolZoneNum - 1; idx >= 0; idx--, idx2++)
                        {
                            PnlTempUsls.Controls.Add(TxtTmpUslValues[idx + coolZoneIdx], idx2, 0);
                            PnlTempLsls.Controls.Add(TxtTmpLslValues[idx + coolZoneIdx], idx2, 0);
                        }
                    }
                }

                if (PREF.Get().SetFrontZoneUse)
                {
                    PnlTempUsls.Controls.Add(TxtTmpUslValues[PREF.Get().IdxEntryZone], idx2, 0);
                    PnlTempLsls.Controls.Add(TxtTmpLslValues[PREF.Get().IdxEntryZone], idx2, 0);
                    idx2++;
                }

                for (int idx = PREF.Get().NumHeatZone - 1; idx >= 0; idx--, idx2++)
                {
                    PnlTempUsls.Controls.Add(TxtTmpUslValues[idx], idx2, 1);
                    PnlTempLsls.Controls.Add(TxtTmpLslValues[idx], idx2, 1);
                    idx--;
                    PnlTempUsls.Controls.Add(TxtTmpUslValues[idx], idx2, 0);
                    PnlTempLsls.Controls.Add(TxtTmpLslValues[idx], idx2, 0);
                }
            }

        }

        private void InitLblTempNames()
        {
            int heatZoneTopCount = _heatZoneNum / 2;
            int entryZoneCount = _frontZoneNum;
            int coolZoneCount = _coolZoneNum;
            int totalLength = heatZoneTopCount + entryZoneCount + coolZoneCount + PREF2.Get.CountExitZone;

            if (totalLength > 0)
            {
                LblTempNamesTop = new Label[totalLength];
                LblTempNamesBot = new Label[totalLength];

                int panelWidth = PnlTempNamesTop.Width;
                int xoffset = OFFSET;
                int pieceWidth = (panelWidth / (totalLength)) - xoffset;

                if (!PREF.Get().SetDirectionLeftToRight)
                {
                    for (int i = 0; i < totalLength - 1; i++)
                    {
                        xoffset += pieceWidth + OFFSET;
                    }
                }

                for (int i = 0; i < heatZoneTopCount; i++)
                {
                    LblTempNamesTop[i] = GetLabel(PREF.Get().SetZoneTopName + (i + 1).ToString(), xoffset, pieceWidth, PnlTempNamesTop.Height);
                    PnlTempNamesTop.Controls.Add(LblTempNamesTop[i]);

                    if (PREF.Get().SetDirectionLeftToRight)
                    {
                        xoffset += pieceWidth + OFFSET;
                    }
                    else
                    {
                        xoffset -= (pieceWidth + OFFSET);
                    }
                }

                panelWidth = PnlTempNamesBot.Width;
                xoffset = OFFSET;

                if (!PREF.Get().SetDirectionLeftToRight)
                {
                    for (int i = 0; i < totalLength - 1; i++)
                    {
                        xoffset += pieceWidth + OFFSET;
                    }
                }

                var totalCount = 0;
                for (int i = 0; i < heatZoneTopCount; i++, totalCount++)
                {
                    LblTempNamesBot[totalCount] = GetLabel(PREF.Get().SetZoneBotName + (i + 1).ToString(), xoffset, pieceWidth, PnlTempNamesBot.Height);
                    PnlTempNamesBot.Controls.Add(LblTempNamesBot[totalCount]);

                    if (PREF.Get().SetDirectionLeftToRight)
                    {
                        xoffset += pieceWidth + OFFSET;
                    }
                    else
                    {
                        xoffset -= (pieceWidth + OFFSET);
                    }
                }

                for (int i = 0; i < entryZoneCount; i++, totalCount++)
                {
                    LblTempNamesTop[totalCount] = GetLabel(PREF.Get().SetZoneFrontName, xoffset, pieceWidth, PnlTempNamesTop.Height);
                    PnlTempNamesTop.Controls.Add(LblTempNamesTop[totalCount]);
                    if (PREF.Get().SetDirectionLeftToRight)
                    {
                        xoffset += pieceWidth + OFFSET;
                    }
                    else
                    {
                        xoffset -= (pieceWidth + OFFSET);
                    }
                }

                for (int i = 0; i < coolZoneCount; i++, totalCount++)
                {
                    LblTempNamesTop[totalCount] = GetLabel(PREF.Get().SetZoneCoolName + (i + 1).ToString(), xoffset, pieceWidth, PnlTempNamesTop.Height);
                    PnlTempNamesTop.Controls.Add(LblTempNamesTop[totalCount]);

                    if (PREF.Get().SetDirectionLeftToRight)
                    {
                        xoffset += pieceWidth + OFFSET;
                    }
                    else
                    {
                        xoffset -= (pieceWidth + OFFSET);
                    }
                }

                for (int i = 0; i < PREF2.Get.CountExitZone; i++, totalCount++)
                {
                    LblTempNamesTop[totalCount] = GetLabel(PREF2.Get.ExitZoneName, xoffset, pieceWidth, PnlTempNamesTop.Height);
                    PnlTempNamesTop.Controls.Add(LblTempNamesTop[totalCount]);
                }
            }
        }

        private void InitTxtTempValues()
        {
            int labelIndex = _heatZoneNum / 2;
            int frontIndex = _frontZoneNum;
            int coolIndex = _coolZoneNum;
            int totalLength = labelIndex + frontIndex + coolIndex + PREF2.Get.CountExitZone;

            if (totalLength > 0)
            {
                TxtTmpValues = new NTextBox[totalLength * 2];

                int panelWidth = PnlTempNamesTop.Width;
                int xoffset = OFFSET;
                int pieceWidth = (panelWidth / (totalLength)) - xoffset;

                if (!PREF.Get().SetDirectionLeftToRight)
                {
                    for (int i = 0; i < totalLength * 2 - 1; i++)
                    {
                        if (i % 2 != 0)
                        {
                            xoffset += pieceWidth + OFFSET;
                        }
                    }
                }

                for (int i = 0; i < totalLength * 2; i++)
                {
                    float min = 0;
                    float max = 400;

                    try
                    {
                        min = i % 2 == 0 ? PREF.Get().SetTempLowerTopLimit[i / 2] : PREF.Get().SetTempLowerBottomLimit[i / 2];
                        max = i % 2 == 0 ? PREF.Get().SetTempUpperTopLimit[i / 2] : PREF.Get().SetTempUpperBottomLimit[i / 2];
                    }
                    catch
                    {
                        min = PREF.Get().SetTempLowerTopLimit[0];
                        max = PREF.Get().SetTempUpperTopLimit[0];
                    }

                    TxtTmpValues[i] = new NTextBox(0, min, max, "℃", (i % 2 == 0 ? "Top" : "Bottom") + "Zone" + (i / 2 + 1).ToString());
                    TxtTmpValues[i].ReadOnly = _mode != MODE_MODIFY;
                    TxtTmpValues[i].Size = new Size(pieceWidth, PnlTempValuesTop.Height);
                    TxtTmpValues[i].Location = new Point(xoffset, 0);
                    TxtTmpValues[i].TabIndex = i;

                    if (i % 2 == 0)
                    {
                        PnlTempValuesTop.Controls.Add(TxtTmpValues[i]);
                    }
                    else
                    {
                        if (PREF.Get().SetTopTempControlModel || (i >= _heatZoneNum))
                        {
                            TxtTmpValues[i].Enabled = false;
                        }
                        PnlTempValuesBot.Controls.Add(TxtTmpValues[i]);
                        if (PREF.Get().SetDirectionLeftToRight)
                        {
                            xoffset += pieceWidth + OFFSET;
                        }
                        else
                        {
                            xoffset -= (pieceWidth + OFFSET);
                        }
                    }
                }
            }
        }

        private void InitTxtBmsValues()
        {
            if (Main.BMS_NAMES != null && Main.BMS_NAMES.Length != 0)
            {
                LblBmsNames = new Label[Main.BMS_NAMES.Length];
                TxtBmsValues = new NTextBox[Main.BMS_NAMES.Length];

                int panelWidth = PnlBmsNames.Width;
                int xoffset = OFFSET;
                int pieceWidth = (panelWidth / Main.BMS_NAMES.Length) - xoffset;

                for (int i = 0; i < Main.BMS_NAMES.Length; i++)
                {

                    LblBmsNames[i] = GetLabel(Main.BMS_NAMES[i], xoffset, pieceWidth, PnlBmsNames.Height);

                    TxtBmsValues[i] = new NTextBox(0, _main.ConvertBmsUnit(PREF.Get().SetFanLowerLimit[i] * 100), _main.ConvertBmsUnit(PREF.Get().SetFanUpperLimit[i] * 100), PREF.Get().GetBlowerUnitString(), Main.BMS_NAMES[i]);
                    TxtBmsValues[i].ReadOnly = _mode != MODE_MODIFY;
                    TxtBmsValues[i].Size = new Size(pieceWidth, PnlBmsNames.Height);
                    TxtBmsValues[i].Location = new Point(xoffset, 0);

                    PnlBmsNames.Controls.Add(LblBmsNames[i]);
                    PnlBmsValues.Controls.Add(TxtBmsValues[i]);

                    xoffset += pieceWidth + OFFSET;
                }
            }
        }

        private void InitTxtCvsValues()
        {
            if (Main.CVS_NAMES != null && Main.CVS_NAMES.Length > 0)
            {
                TxtCvsValues = new NTextBox[Main.CVS_NAMES.Length];

                var xoffset = OFFSET;
                var pieceWidth = (PnlCvs.Width / Main.CVS_NAMES.Length) - xoffset;

                for (int i = 0; i < Main.CVS_NAMES.Length; i++)
                {

                    TxtCvsValues[i] = new NTextBox(i,
                        0,
                        _main.ConvertCvsFromMilimeter(PREF.Get().SetCvsLowerLimit[i] * 10),
                        _main.ConvertCvsFromMilimeter(PREF.Get().SetCvsUpperLimit[i] * 10),
                        PREF.Get().GetCvsUnitString(),
                        Main.CVS_NAMES[i],
                        true,
                        PREF.Get().SetCvsUnit == PREF.CVS_M ? 2 : 1);
                    TxtCvsValues[i].ReadOnly = _mode != MODE_MODIFY;
                    TxtCvsValues[i].Size = new Size(pieceWidth, PnlCvs.Height);
                    TxtCvsValues[i].Location = new Point(xoffset, 0);

                    PnlCvs.Controls.Add(TxtCvsValues[i]);

                    xoffset += pieceWidth + OFFSET;
                }
            }
        }

        private void InitTxtCvwValues()
        {
            if (Main.CVW_NAMES != null && Main.CVW_NAMES.Length > 0)
            {
                TxtCvwValues = new TTextBox[Main.CVW_NAMES.Length];

                var xoffset = OFFSET;
                var pieceWidth = (PnlCvw.Width / Main.CVW_NAMES.Length) - xoffset;

                for (int i = 0; i < Main.CVW_NAMES.Length; i++)
                {

                    TxtCvwValues[i] = new TTextBox(i, true, 1, "mm")
                    {
                        ReadOnly = _mode != MODE_MODIFY,
                        Size = new Size(pieceWidth, PnlCvw.Height),
                        Location = new Point(xoffset, 0),
                    };
                    TxtCvwValues[i].LCL = (decimal)PREF.Get().SetCvwLowerLimit[i];
                    TxtCvwValues[i].UCL = (decimal)PREF.Get().SetCvwUpperLimit[i];
                    if (PREF2.Get.IsSamsungMedison && SamsungMedison.CFG.Get.Enabled && _mode == MODE_MODIFY)
                    {
                        TxtCvwValues[i].KeyUp += TxtCvws_KeyUp;
                    }

                    PnlCvw.Controls.Add(TxtCvwValues[i]);

                    xoffset += pieceWidth + OFFSET;
                }
            }
            else
            {
                LblCvw.Visible = false;
                PnlCvw.Visible = false;
            }
        }

        private void InitTxtAcwValues()
        {
            if (PREF.Get().AcwUsed && PREF.Get().AcwCnt > 0)
            {
                TxtAcwValues = new NTextBox[PREF.Get().AcwCnt];

                var xoffset = OFFSET;
                var pieceWidth = PnlAcw.Width / PREF.Get().AcwCnt - xoffset;

                for (var i = 0; i < PREF.Get().AcwCnt; i++)
                {
                    TxtAcwValues[i] = new NTextBox(i, 0, (double)PREF.Get().AcwOrg, PREF.Get().AcwMax[i], "mm", PREF.Get().AcwNames[i], true, 1);
                    TxtAcwValues[i].ReadOnly = _mode != MODE_MODIFY;
                    TxtAcwValues[i].Size = new Size(pieceWidth, PnlAcw.Height);
                    TxtAcwValues[i].Location = new Point(xoffset, 0);

                    PnlAcw.Controls.Add(TxtAcwValues[i]);

                    xoffset += pieceWidth + OFFSET;
                }
            }
            else
            {
                LblAcw.Visible = false;
                PnlAcw.Visible = false;
            }

        }

        private void TxtCvws_KeyUp(object sender, EventArgs e)
        {
            if (!PREF2.Get.IsSamsungMedison)
            {
                return;
            }
            if (!SamsungMedison.CFG.Get.Enabled)
            {
                return;
            }

            var txt = sender as TTextBox;
            var id = txt.ID;

            var totalWidthLimit = SamsungMedison.CFG.Get.TotalCvWidth - SamsungMedison.CFG.Get.MinGapBetween1LaneAnd2Lane;
            var totalWidthPv = TxtCvwValues[0].Decimal + TxtCvwValues[1].Decimal;

            if (id == 0)
            {
                if (totalWidthPv > totalWidthLimit)
                {
                    var old = TxtCvwValues[1].Decimal;
                    TxtCvwValues[1].Decimal = totalWidthLimit - TxtCvwValues[0].Decimal;

                    MsgBox2.ShowDialog(this, "Warning", $"1 레인의 설정값이 폭 최대 범위를 초과하여 2레인 폭 설정값을 변경합니다. [{old} → {TxtCvwValues[1].Decimal}]", "OK");
                }
            }
            else
            {
                if (totalWidthPv > totalWidthLimit)
                {
                    var old = TxtCvwValues[0].Decimal;
                    TxtCvwValues[0].Decimal = totalWidthLimit - TxtCvwValues[1].Decimal;

                    MsgBox2.ShowDialog(this, "Warning", $"2 레인의 설정값이 폭 최대 범위를 초과하여 1레인 폭 설정값을 변경합니다. [{old} → {TxtCvwValues[0].Decimal}]", "OK");
                }
            }
        }

        public void SetAutoFileName(string filePath)
        {
            _autoFilePath = filePath;
        }

        public void UpdateFileList()
        {
            if (TxtRecipeDirPath.Text.Length < 1)
                return;

            LstFileNameList.Items.Clear();

            var fileNameArray = Directory.GetFiles(TxtRecipeDirPath.Text, "*" + REF.JOB_FILE_EXTENSION);
            if (fileNameArray == null)
                return;
            if (fileNameArray.Length < 0)
                return;

            foreach (string name in fileNameArray)
            {
                if (System.IO.File.GetAttributes(name) != FileAttributes.Hidden)
                {
                    LstFileNameList.Items.Add(Path.GetFileName(name));
                }
            }
        }

        private void SetReadOnly(List<TextBox> tbxs, bool isReadOnly)
        {
            for (int idx = 0; idx < tbxs.Count; idx++)
            {
                tbxs[idx].ReadOnly = isReadOnly;
            }
        }

        private int GetNextSVID(int svid)
        {
            int type = PREF.Get().SetSecsGemType; // 0->72
            if (svid == -1)
            {
                return (int)REF.GEM_SVID.Zone_1_TopSV;
            }
            if (type == 0)
            { //7 zone 2cool 
                if (svid == (int)REF.GEM_SVID.Zone_7_BottomSV)
                {
                    return (int)REF.GEM_SVID.FrontZoneSV;
                }
            }
            else if (type == 1)
            {
                if (svid == (int)REF.GEM_SVID.Zone_12_BottomSV)
                {
                    return (int)REF.GEM_SVID.FrontZoneSV;
                }
            }
            if (svid == (int)REF.GEM_SVID.FrontZoneSV)
            {
                return (int)REF.GEM_SVID.CoolZone_1_SV;
            }
            return svid + 1;
        }

        private void uiTmpErrs_UpdateUI(List<TextBox> tbxs, int[] data)
        {
            if (tbxs == null || data == null)
                return;

            for (int idx = 0; idx < tbxs.Count; idx++)
            {
                tbxs[idx].Text = idx < data.Length ? data[idx].ToString() : "0";
            }
        }

        private Label GetLabel(string text, int x, int width, int height)
        {
            Label ret = new Label();
            ret.Text = text;
            ret.Size = new Size(width, height);
            //ret.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            //ret.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            ret.BackColor = Color.Transparent;
            ret.ForeColor = Color.SteelBlue;
            ret.Location = new Point(x, 0);
            ret.Font = new Font("Gulim", 8, FontStyle.Bold);
            ret.TextAlign = ContentAlignment.MiddleCenter;
            return ret;
        }

        public void SetList(string fileName)
        {
            this.Invoke(new Action(() =>
            {
                var filePath = fileName + REF.JOB_FILE_EXTENSION;
                if (LstFileNameList.Items.Contains(filePath))
                {
                    LstFileNameList.SelectedItem = filePath;
                    SelectJobFile();
                }
            }));
        }

        public void SetOneFileEditing(string filepath)
        {
            BtnBrowse.Enabled = false;
            TxtFileName.Enabled = false;

            LstFileNameList.Items.Clear();
            LstFileNameList.Items.Add(Path.GetFileName(filepath));
            LstFileNameList.SetSelected(0, true);

            TxtRecipeDirPath.Text = Path.GetDirectoryName(filepath);

            TxtFileName.Text = Path.GetFileNameWithoutExtension(filepath);

            LoadJobFile(filepath);
        }

        public void SetSleepMode(bool isSleepMode)
        {
            IsSleepMode = isSleepMode;

            LblCvw.Visible = !IsSleepMode;
            LblAcw.Visible = !IsSleepMode;
            PnlCvw.Visible = !IsSleepMode;
            PnlAcw.Visible = !IsSleepMode;
        }
        #endregion

        #region EventHandlers
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            uiPnl_EachTmpErr.Visible = PREF.Get().useEachTmpAlarm;
            IsOpen = true;

            if (_mode == MODE_LOAD || _mode == MODE_MODIFY || _mode == MODE_DELETE)
            {
                if (LstFileNameList?.Items?.Count > 0)
                {
                    var selectedItem = LstFileNameList.SelectedItem as string;
                    if (selectedItem == null || selectedItem == "")
                    {
                        LstFileNameList.SetSelected(0, true);
                    }
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool ret = base.ProcessCmdKey(ref msg, keyData);
            if (!ret)
            {
                if (keyData == (Keys.Enter))
                {
                    ConfigureRecipe();
                    return true;
                }
                else if (keyData == (Keys.Escape))
                {
                    this.Close();
                    this.Dispose();
                    return true;
                }
                else if (keyData == (Keys.F1))
                {
                    Main.ShowDialog_Help(1);
                }
            }
            return ret;
        }

        protected override void OnShown(EventArgs e)
        {
            switch (_mode)
            {
                case MODE_AUTO_READ: // For SECS/GEM
                    LoadRecipeByComm();
                    break;
                case MODE_SETTING_CHANGE: // For Setup Dialog
                    AutoSaveRecipe();
                    break;
                default:
                    SetLanguage();
                    break;
            }

            if (_mode == MODE_LOAD && PREF2.Get.IsLgitGwangju)
            {
                if (_main._lgitGwangju != null && _main._lgitGwangju.Mes.RmsLevel != (int)RmsLevelInfo.Lv2)
                {
                    // 260821 jdh RMS Lv4 설정시 레시피를 선택할 수 있던 버그 수정
                    if (_main._lgitGwangju.Mes.RmsLevel == (int)RmsLevelInfo.Lv4) { LstFileNameList.Enabled = false; }
                    else { LstFileNameList.Enabled = true; }

                    for (int i = 0; i < TxtCvwValues.Length; i++)
                    {
                        TxtCvwValues[i].Enabled = false;
                    }

                    if (_main._lgitGwangju.Mes.RmsLevel != (int)RmsLevelInfo.Lv3)
                    {
                        if (_main._lgitGwangju.IsAlarmState)
                        {
                            LgitGwangjuMessageBoxView msgbox = new LgitGwangjuMessageBoxView("Validation 확인 실패!");
                            msgbox.TopMost = true;
                            msgbox.BringToFront();
                            msgbox.ShowDialog();
                        }
                        else
                        {
                            LgitGwangjuMessageBoxView msgbox = new LgitGwangjuMessageBoxView("RMS와 설비 레시피 Validation 정상 확인 완료");
                            msgbox.TopMost = true;
                            msgbox.BringToFront();
                            msgbox.ShowDialog();
                        }
                    }
                }
            }
        }

        private void SetLanguage()
        {
            BtnBrowse.Text = Langs.BROWSE;
            LblFileInfo.Text = Langs.FILE_INFORATION;
            LblFileName.Text = Langs.FILENAME;
            LblCvs.Text = Langs.CVS + " (" + PREF.Get().GetCvsUnitString() + "/min)";
            LblCvw.Text = Langs.CVW;
            LblAcw.Text = Langs.AutoAcwTitle;
            LblPWBSec.Text = Langs.PWB_STOP;
            LblOnlyFirstFanStart.Text = Langs.FILE_DIALOG_ONLY_FIRST_FAN_START;
            LblBoardCallSignTime.Text = Langs.SEMEMA;
            LblBlockN2Time.Text = Langs.BLOCKN2;
            LblAirType.Text = Langs.MACHINE_TYPE;
            LblAirValue.Text = Langs.AMOUNT_OF_OXYGEN;
            LblAirUnit.Text = Langs.UNIT;
            LblBms.Text = Langs.INVERTER + " (" + PREF.Get().GetBlowerUnitString() + ")";
            LblTemp.Text = Langs.SET_TEMP;
            LblEcoPSAValue.Text = Langs.N2_VOLUME;
            LblTop.Text = Langs.TOP;
            LblBot.Text = Langs.BOTTOM;

            BtnOK.Text = Langs.BUTTON_OK;
            BtnCancel.Text = Langs.BUTTON_CANCEL;
            BtnPrint.Text = Langs.PRINT;

            LblTempError.Text = Langs.TmpErrAlarmSetting;
            LblTempUsl.Text = Langs.TmpUpperLimit;
            LblTempLsl.Text = Langs.TmpLowerLimit;
        }

        protected override void OnClosed(EventArgs e)
        {
            IsOpen = false;

            base.OnClosed(e);
        }

        private void BtnChangeFilePath_Click(object sender, EventArgs e)
        {
            var dlg = new FolderBrowserDialog();
            dlg.SelectedPath = TxtRecipeDirPath.Text;
            dlg.ShowNewFolderButton = false;

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                TxtRecipeDirPath.Text = dlg.SelectedPath;
            }
        }
        // 레시피 저장할 때 쓰는 기능
        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (PREF2.Get.IsDongAElectricParts)
            {
                if (_mode == MODE_MODIFY && !DongAElectricPartsModelNameIsOk)
                {
                    MessageBox.Show("올바른 모델명을 입력해주세요.");
                    return;
                }
            }
            ConfigureRecipe();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }

        private void uiBtnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                _m = new Bitmap(customPanel1.Width, customPanel1.Height);
                customPanel1.DrawToBitmap(_m, new Rectangle(Point.Empty, _m.Size));

                PrintPreviewDialog dlg = new PrintPreviewDialog();
                dlg.Document = printDocument1;
                dlg.ShowDialog(this);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void uiBtnPrint_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawImage(_m, 0, 0);
        }

        private void uiTxtSaveFileName_TextChanged(object sender, EventArgs e)
        {
            bool b = false;
            string ttt = TxtFileName.Text + REF.JOB_FILE_EXTENSION;
            foreach (string name in LstFileNameList.Items)
            {
                if (ttt.ToUpper().Equals(name.ToUpper()))
                {
                    b = true;
                    break;
                }
            }
            TxtFileName.ForeColor = b ? Color.Red : Color.Black;
        }

        private void uiTxtPath_TextChanged(object sender, EventArgs e)
        {
            UpdateFileList();
        }

        private void uiLstFileNames_MouseClick(object sender, MouseEventArgs e)
        {
            SelectJobFile();
        }

        private void uiCmbAirType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CmbAirType.Visible == false)
                return;

            bool b = CmbAirType.SelectedItem != null && CmbAirType.SelectedItem.Equals("Air");
            LblAirUnit.Visible = !b;
            LblAirValue.Visible = !b;
            TxtAirValue.Visible = !b;
            CmbAirUnit.Visible = !b;
        }

        private void uiCmbAirUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (TxtAirValue.Visible == false)
                return;

            bool percent = !CmbAirUnit.SelectedItem.Equals("PPM");
            TxtAirValue.SetMin = percent ? PREF.Get().SetPpmPercentLowerLimit : PREF.Get().SetPpmLowerLimit;
            TxtAirValue.SetMax = percent ? PREF.Get().SetPpmPercentUpperLimit : PREF.Get().SetPpmUpperLimit;
            TxtAirValue.SetFloat = PREF.Get().OPT_UseFloatPointForN2 || percent;
        }

        private void uiListFileNames_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectJobFile();
        }

        private void BtnAllApply_Click(object sender, EventArgs e)
        {
            var value = TxtAllApply.Text.ToInt();

            for (int i = 0; i < TxtTmpUslValues?.Count; i++)
            {
                TxtTmpUslValues[i].Text = value.ToString();
            }
            for (int i = 0; i < TxtTmpLslValues?.Count; i++)
            {
                TxtTmpLslValues[i].Text = value.ToString();
            }
        }

        private void BtnAllApplyTemp_Click(object sender, EventArgs e)
        {
            var value = TxtAllApplyTemp.Text.ToInt();

            for (int i = 0; i < PnlTempValuesTop.Controls?.Count; i++)
            {
                PnlTempValuesTop.Controls[i].Text = value.ToString();
            }
            for (int i = 0; i < PnlTempValuesBot.Controls?.Count; i++)
            {
                PnlTempValuesBot.Controls[i].Text = value.ToString();
            }
        }

        private void uiListFileNames_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            SelectJobFile();
            ConfigureRecipe();
        }
        #endregion

        #region ConfigureRecipe
        private async void ConfigureRecipe()
        {
            // 삼성전자 천안 AVP공정 PLP라인 TRN3-A124S
            if (PREF2.Get.IsSamsungCheonanAvpPlpTRN3A124SW)
            {
                if (_mode == MODE_CREATE)
                {
                    using (var dlg = new WaitingForm(this))
                    {
                        var jobData = JOB.LoadJob(PV.Get.JobFilePath);
                        jobData.SetDirectoryName(GetSelectedFileName().GetDirName());
                        jobData.SetFileName(GetSelectedFileName());

                        var permission = await _main.SamsungCheonanAvp.AskPermissionToCreateRecipe(jobData);
                        if (permission.IsNull())
                        {
                            await MsgBox2.ShowDialogAsync(this, Application.ProductName, "송신 메세지를 2회 재시도했지만 실패했습니다. 로더와의 통신 상태를 확인해주십시요.", Langs.BUTTON_OK);
                            Logs.Get.SeAvp.Info("메세지를 3회 재시도 했지만 실패했습니다. 확인해주십시요.");
                            return;
                        }
                        else if (permission == true)
                        {
                            Logs.Get.SeAvp.Info("로더에서 설정 변경을 허락했습니다. 설정을 변경합니다.");
                        }
                        else
                        {
                            await MsgBox2.ShowDialogAsync(this, Application.ProductName, "로더에서 설정 변경을 거절하여 설정을 변경할 수 없습니다. 확인해주십시요.", Langs.BUTTON_OK);
                            Logs.Get.SeAvp.Info("설정을 변경할 수 없습니다. 서버에서 거절했습니다. 확인해주십시요.");
                            return;
                        }
                    }
                }
                else if (_mode == MODE_MODIFY)
                {
                    using (var dlg = new WaitingForm(this))
                    {
                        var jobData = JOB.LoadJob(GetSelectedFileName());
                        SetSelectedJobDataForSamsungCheonanAvp(ref jobData);
                        var permission = await _main.SamsungCheonanAvp.AskPermissionToModifyRecipe(jobData);
                        if (permission.IsNull())
                        {
                            await MsgBox2.ShowDialogAsync(this, Application.ProductName, "송신 메세지를 2회 재시도했지만 실패했습니다. 로더와의 통신 상태를 확인해주십시요.", Langs.BUTTON_OK);
                            Logs.Get.SeAvp.Info("메세지를 3회 재시도 했지만 실패했습니다. 확인해주십시요.");
                            return;
                        }
                        else if (permission == true)
                        {
                            Logs.Get.SeAvp.Info("로더에서 설정 변경을 허락했습니다. 설정을 변경합니다.");
                        }
                        else
                        {
                            await MsgBox2.ShowDialogAsync(this, Application.ProductName, "로더에서 설정 변경을 거절하여 설정을 변경할 수 없습니다. 확인해주십시요.", Langs.BUTTON_OK);
                            Logs.Get.SeAvp.Info("설정을 변경할 수 없습니다. 서버에서 거절했습니다. 확인해주십시요.");
                            return;
                        }
                    }
                }
                else if (_mode == MODE_DELETE)
                {
                    using (var dlg = new WaitingForm(this))
                    {
                        var jobData = JOB.LoadJob(GetSelectedFileName());
                        var permission = await _main.SamsungCheonanAvp.AskPermissionToDeleteRecipe(jobData);
                        if (permission.IsNull())
                        {
                            await MsgBox2.ShowDialogAsync(this, Application.ProductName, "송신 메세지를 2회 재시도했지만 실패했습니다. 로더와의 통신 상태를 확인해주십시요.", Langs.BUTTON_OK);
                            Logs.Get.SeAvp.Info("메세지를 3회 재시도 했지만 실패했습니다. 확인해주십시요.");
                            return;
                        }
                        else if (permission == true)
                        {
                            Logs.Get.SeAvp.Info("로더에서 설정 변경을 허락했습니다. 설정을 변경합니다.");
                        }
                        else
                        {
                            await MsgBox2.ShowDialogAsync(this, Application.ProductName, "로더에서 설정 변경을 거절하여 설정을 변경할 수 없습니다. 확인해주십시요.", Langs.BUTTON_OK);
                            Logs.Get.SeAvp.Info("설정을 변경할 수 없습니다. 서버에서 거절했습니다. 확인해주십시요.");
                            return;
                        }
                    }
                }
            }

            // 삼성메디슨 사양일 경우 편집이나 열기에서 ID Check를 한다.
            if (_mode == MODE_MODIFY || _mode == MODE_LOAD)
            {
                if (PREF2.Get.IsSamsungMedison && SamsungMedison.CFG.Get.Enabled)
                {
                    if (!PREF.Get().Users.ContainsKey("Manager"))
                    {
                        MsgBox2.ShowDialog(this, "Error", Langs.ThereIsNoID, TsmLangs.OK);
                        return;
                    }
                    var dlg = new IdCheckDialog(PREF.Get().Users["Manager"]);
                    var res = dlg.ShowDialog(this);
                    if (res == DialogResult.Cancel)
                    {
                        return;
                    }
                }
            }

            if (TxtFileName.Text.Length < 1)
            {
                return;
            }

            if (_mode == MODE_CREATE && PREF.Get().UseYuraNetwork)
            {
                if (TxtFileName.Text.Length > 25)
                {
                    var msg1 = "Job Name is too long. Please check job name length under 25.";
                    MessageBox.Show(msg1, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Debugs.Get.MMI.Info(msg1);
                    return;
                }
            }

            string msg;
            switch (_mode)
            {
                case MODE_DELETE: msg = Langs.MESSAGE_FILE_DELETE; break;
                case MODE_MODIFY: msg = Langs.MESSAGE_FILE_EDIT; break;
                case MODE_LOAD: msg = Langs.MESSAGE_FILE_OPEN; break;
                case MODE_CREATE: msg = Langs.MESSAGE_FILE_SAVE; break;
                default: msg = "NA"; break;
            }

            if (_mode == MODE_LOAD || DialogResult.OK == MessageBox.Show(msg, "TSM Reflow", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk))
            {
                string filename = GetSelectedFileName();
                switch (_mode)
                {
                    case MODE_LOAD: LoadRecipeByUser(filename); break;
                    case MODE_CREATE: SaveRecipe(filename); break;
                    case MODE_MODIFY: EditRecipe(filename); break;
                    case MODE_DELETE: RemvRecipe(filename); break;
                }
            }
        }

        private void SetSelectedJobDataForSamsungCheonanAvp(ref JOB jobData)
        {
            if (jobData == null)
                return;

            for (int i = 0; i < PREF2.Get.CountHeatZone; i++)
            {
                jobData.Heaters[i] = (float)TxtTmpValues[i].Decimal;
                jobData.UpperTmpErrs[i] = (int)TxtTmpUslValues[i].Text.TryToDeciaml();
                jobData.LowerTmpErrs[i] = (int)TxtTmpLslValues[i].Text.TryToDeciaml();
            }
            if (0 < PREF2.Get.CountEntryZone)
            {
                jobData.Heaters[PREF2.Get.IndexEntryZone] = (int)TxtTmpValues[PREF2.Get.IndexEntryZone].Decimal;
                jobData.UpperTmpErrs[PREF2.Get.IndexEntryZone] = (int)TxtTmpUslValues[PREF2.Get.IndexEntryZone].Text.TryToDeciaml();
                jobData.LowerTmpErrs[PREF2.Get.IndexEntryZone] = (int)TxtTmpLslValues[PREF2.Get.IndexEntryZone].Text.TryToDeciaml();
            }
            for (int i = 0; i < PREF2.Get.CountCoolZone; i++)
            {
                jobData.Heaters[PREF2.Get.IndexCoolZone + i] = (int)TxtTmpValues[PREF2.Get.IndexCoolZone + i].Decimal;
                jobData.UpperTmpErrs[PREF2.Get.IndexCoolZone + i] = (int)TxtTmpUslValues[PREF2.Get.IndexCoolZone + i].Text.TryToDeciaml();
                jobData.LowerTmpErrs[PREF2.Get.IndexCoolZone + i] = (int)TxtTmpLslValues[PREF2.Get.IndexCoolZone + i].Text.TryToDeciaml();
            }
            if (0 < PREF2.Get.CountExitZone)
            {
                jobData.Heaters[PREF2.Get.IndexExitZone] = (int)TxtTmpValues[PREF2.Get.IndexExitZone].Decimal;
                jobData.UpperTmpErrs[PREF2.Get.IndexExitZone] = (int)TxtTmpUslValues[PREF2.Get.IndexExitZone].Text.TryToDeciaml();
                jobData.LowerTmpErrs[PREF2.Get.IndexExitZone] = (int)TxtTmpLslValues[PREF2.Get.IndexExitZone].Text.TryToDeciaml();
            }

            for (int i = 0; i < PREF2.Get.CountBlower; i++)
            {
                jobData.Inverters[i] = (float)Math.Round(PV.Get.ConvertBmsUnitToHZ(TxtBmsValues[i].Decimal), 0);
            }

            for (int i = 0; i < PREF2.Get.CountCvs; i++)
            {
                jobData.CvSpeeds[i] = (float)Math.Round(PV.Get.ConvertCvsUnitToMM(TxtCvsValues[i].Decimal), 1);
            }

            for (int i = 0; i < PREF2.Get.CountAcw; i++)
            {
                jobData.Acws[i] = (float)TxtAcwValues[i].Decimal;
            }

            jobData.AirType = CmbAirType.SelectedItem.Equals("N2") ? JOB.AMODE.N2 : JOB.AMODE.O2;
            jobData.AirUnit = CmbAirUnit.SelectedItem.Equals("PPM") ? JOB.AUNIT.PPM : JOB.AUNIT.PCT;
            jobData.AirValue = (float)TxtAirValue.Decimal;
            jobData.SmemaInterval = TxtSmemaInterval.GetIntValue();
        }

        private string GetSelectedFileName()
        {
            return TxtRecipeDirPath.Text + "\\" + TxtFileName.Text + REF.JOB_FILE_EXTENSION;
        }

        private string[] GetTmpHexValues(ref bool changeTemp)
        {
            var hexes = new string[2];
            var values = new ArrayList();
            var totalCount = 0;

            hexes[0] = "";
            hexes[1] = "";

            WD.Get.Tmps = new float[32];

            for (int i = 0; i < TxtTmpValues?.Length; i++)
            {
                if (TxtTmpValues[i].Enabled)
                {
                    var val = TxtTmpValues[i].GetIntValue();
                    if (!changeTemp && val != _main.SV_TMP[_main.GetIdx_ZoneAdr(totalCount)])
                        changeTemp = true;

                    var val1 = (float)Data.DecimalPointable.Get().MultiplyTen(val);
                    var val2 = TempOffset.Get.ConvertValueDisplayToReal(_main.GetIdx_ZoneAdr(totalCount), (decimal)val1);

                    WD.Get.Tmps[_main.GetIdx_ZoneAdr(totalCount)] = (float)val2;
                    values.Add(val2.ToHex());

                    totalCount++;
                }
            }

            var tcChannels = PREF.Get().SetHardwareChannelAssigns;

            for (int i = 0; i < 32; i++)
            {
                int index = Array.IndexOf(tcChannels, i);
                if (index >= 0 && index < values.Count)
                {
                    if (i < 16)
                    {
                        hexes[0] += (string)values[index];
                    }
                    else
                    {
                        hexes[1] += (string)values[index];
                    }
                }
                else
                {
                    if (i < 16)
                    {
                        hexes[0] += PREF.Get().SetSVTempNotChannelAssigns[i].ToHex();
                    }
                    else
                    {
                        hexes[1] += PREF.Get().SetSVTempNotChannelAssigns[i].ToHex();
                    }

                }
            }

            return hexes;
        }

        private int GetCvs(int idx)
        {
            return (int)_main.ConvertCvsToMilimeter(TxtCvsValues[idx].GetFloat());
        }

        private string GetAirHex()
        {
            float fval = TxtAirValue.GetFloat();

            if (CmbAirUnit.SelectedItem.Equals("%"))
            {
                fval = fval * 100;
            }

            //int val = (int)fval;
            if (PREF.Get().OPT_UseFloatPointForN2)
            {
                fval *= 10f;
            }

            //if( uiCbx_AirType.Visible && !uiCbx_AirType.SelectedItem.Equals( "Air" ) ) {
            //    changeO2 = main.O2Sv != val;
            //}

            return fval.ToHex();
        }

        private string GetBlowerValues()
        {
            string value = "";
            string v1 = "";
            for (int i = 0; i < TxtBmsValues.Length; i++)
            {
                v1 = _main.ApplyBlowerValue(TxtBmsValues[i].GetIntValue()).ToHex();
                value += (v1 + v1);
            }
            return value;
        }

        private int GetD39_SettingChanged(bool changeTmp)
        {
            int d39 = changeTmp ? 0x000F : 0x000E;

            if (PREF.Get().SetN2ModeOnly)
            {
                d39 = d39.SetBit(9);
            }
            else
            {
                if (PREF.Get().SetAirMode)
                {
                    // 시스템 설정 창에서 에어 모드로 설정한 경우,
                    d39 = d39.ResetBit(9);
                }
                else
                {
                    if (CmbAirType.SelectedItem.Equals("N2"))
                    {
                        // 시스템 설정 창에서 질소 모드로 설정하고 레시피에서도 질소로 선택한 경우,
                        d39 = d39.SetBit(9);
                    }
                    else
                    {
                        // 시스템 설정에서 질소 모드로 설정하고 레시피에서는 에어로 선택한 경우,
                        d39 = d39.ResetBit(9);
                    }
                }
            }

            if (CmbAirUnit.SelectedItem.Equals("PPM"))
            {
                d39 = d39.SetBit(10);
                d39 = d39.SetBit(11);
            }
            if (CbbSubFanUse.SelectedItem.Equals("ON"))
            {
                d39 = d39.SetBit(12);
            }

            return d39;
        }

        private string GetPcbStopValues()
        {
            return TxtPcbStopCheckTime.GetIntValue().ToHex();
        }

        private string GetD260_SmemaInterval()
        {
            return (TxtSmemaInterval.GetIntValue() * 10).ToHex();
        }

        private string GetD261_N2BlockTime()
        {
            return (TxtN2BlockingTime.GetIntValue() * 600).ToHex();
        }

        private string GetD35_ActionFlag()
        {
            if (!_main.IsPSAUsed())
                return null;

            int d35 = PLC.Get[DM.D35_SWITCH];

            if (CmbAirType.SelectedItem.Equals("N2") && PREF.Get().UsePSA)
            {
                // 시스템 설정에서 PSA 사용 설정을 할 경우.
                if (!REF.IsOn(d35, REF.B11))
                {
                    if (_mode == MODE_AUTO_READ)
                    {
                        d35 = d35.SetBit(11); // PSA TURN ON
                    }
                    else if (DialogResult.OK == MessageBox.Show(Langs.MESSAGE_PSA_TO_OPERATE, "TSM Reflow", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk))
                    {
                        d35 = d35.SetBit(11); // PSA TURN ON
                    }
                }
            }
            else
            {
                d35 = d35.ResetBit(11); // PSA TURN OFF
            }

            return _main._d35 != d35 ? d35.ToHex() : null;
        }

        private void RemvRecipe(string filePath)
        {
            if (!System.IO.File.Exists(filePath))
                return;

            var msg = filePath + " : " + Langs.MESSAGE_DO_YOU_WANT_TO_DELETE_FILE;

            var rst = MessageBox.Show(msg, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
            if (rst == DialogResult.OK)
            {
                System.IO.File.Delete(filePath);

                // 동아전기부품 레시피 모델명 매칭 정보 삭제
                if (PREF2.Get.IsDongAElectricParts)
                {
                    string recipeName = Path.GetFileNameWithoutExtension(filePath);

                    var config = RecipeModelConfig.Get;

                    int removedCount = config.RecipeModelList.RemoveAll(x => string.Equals(x.RecipeName, recipeName, StringComparison.OrdinalIgnoreCase));

                    if (removedCount > 0) { RecipeModelConfig.Set(); }
                }

                TxtFileName.Text = string.Empty;

                UpdateFileList();

                RcpDeleted?.Invoke(this, filePath);
            }
        }
        #endregion

        #region LoadRecipe
        private void LoadJobFile(string jobFilePath)
        {
            JOB.Load(jobFilePath);

            LoadHeaters();      // 히팅존,냉각존의 목표 온도
            LoadInverters();    // 각 존의 열품 순환 모터 회전속도
            LoadCvSpeed();      // 컨베이어 이동 속도 목표값
            LoadCvWidth();      // 컨베이어 레일 폭 목표값
            LoadAcw();          // 자동 컨베이어 폭 조절 옵션
            LoadAirValue();     // 질소,에어 목표 농도 수치 
            LoadAirType();      // 제어타입
            LoadAirUnit();      // 단위 선택 ( ppm , % ) 
            LoadSubFanUse();    // 보조 냉각 팬 사용 여부
            LoadSmemaInterval();   // 앞/뒤설비간 스메마 신호
            LoadN2BlockTime();  // 질소 차단 지연시간 설정값
            LoadFlowrate();     // 유량계 목표 유량 설정값
            LoadPcbStop();      // 특정위치 PCB 정지 옵션 설정
            LoadLowerTmpErrs(); // 존 별 알람 하한 편차
            LoadUpperTmpErrs(); // 존 별 알람 상한 편차


            //LoadYuraType();
            //LoadYuraIP();
            //LoadYuraPort();
            //LoadYuraSelectCode();
            //LoadYuraInsertCode();
            //LoadYuraCompany();
            //LoadYuraArrayCount();
            //LoadYuraNetworkUse();
            //LoadYuraPlcCheckUse();
            //LoadYuraPhase();

            // 260929 jdh
            LoadDongAElectricPartsModelNameList(jobFilePath);
        }
        public void LoadDongAElectricPartsModelNameList(string jobFilePath)
        {
            if (PREF2.Get.IsDongAElectricParts)
            {
                string recipeName = Path.GetFileNameWithoutExtension(jobFilePath);

                if (!string.IsNullOrEmpty(recipeName))
                {
                    var config = DongAElectricParts.Config.RecipeModelConfig.Get;
                    //var modelNames = DongAElectricPartsGetModelNameList(_txtDongAElectricPartsModelName.Text.ToUpperInvariant());
                    var recipeModelInfo = config.RecipeModelList.FirstOrDefault(x => string.Equals(x.RecipeName, recipeName, StringComparison.OrdinalIgnoreCase));
                    // 261030 jdh null 검사 추가
                    if (recipeModelInfo?.ModelNameList != null)
                    {
                        _txtDongAElectricPartsModelName.Text = recipeModelInfo.ModelNameList.Join(",");
                    }
                }

                CheckDongAElectricPartsModelName();
            }
        }

        private void LoadJobFile(JOB job)
        {
            JOB.SetRecipeData(job);

            LoadHeaters();
            LoadInverters();
            LoadCvSpeed();
            LoadCvWidth();
            LoadAcw();
            LoadAirValue();
            LoadAirType();
            LoadAirUnit();
            LoadSubFanUse();
            LoadSmemaInterval();
            LoadN2BlockTime();
            LoadFlowrate();
            LoadPcbStop();
            LoadLowerTmpErrs();
            LoadUpperTmpErrs();
            //LoadYuraType();
            //LoadYuraIP();
            //LoadYuraPort();
            //LoadYuraSelectCode();
            //LoadYuraInsertCode();
            //LoadYuraCompany();
            //LoadYuraArrayCount();
            //LoadYuraNetworkUse();
            //LoadYuraPlcCheckUse();
            //LoadYuraPhase();
        }

        private void LoadLowerTmpErrs()
        {
            //main.RD2400_TmpErrLcl = JOB.Buf.LowerTmpErrs;
            uiTmpErrs_UpdateUI(TxtTmpLslValues, JOB.Buf.LowerTmpErrs);
        }

        private void LoadUpperTmpErrs()
        {
            //main.RD2300_TmpErrUcl = JOB.Buf.UpperTmpErrs;
            uiTmpErrs_UpdateUI(TxtTmpUslValues, JOB.Buf.UpperTmpErrs);
        }

        private void LoadFlowrate()
        {
            TxtFlowLiterPerMinute.Text = JOB.Buf.Flowrate[0].ToString();
            TxtFlowCubicMeterPerSecond.Text = JOB.Buf.Flowrate[1].ToString();
            TxtFlowSCFH.Text = JOB.Buf.Flowrate[2].ToString();
            TxtFlowO2Level.Text = JOB.Buf.Flowrate[3].ToString();
            TxtFlowSwingTimeSecond.Text = JOB.Buf.Flowrate[4].ToString();
        }

        private void LoadN2BlockTime()
        {
            int value = JOB.Buf.N2BlockingTime;
            TxtN2BlockingTime.SetValue(value);
            if (PREF.Get().UseLegacySecsGem)
            {
                _gemSvidList.Add((int)REF.GEM_SVID.SmemaTimeSV, value.ToString());
            }
        }

        private void LoadSmemaInterval()
        {
            TxtSmemaInterval.SetValue(JOB.Buf.SmemaInterval);
        }

        private void LoadSubFanUse()
        {
            CbbSubFanUse.SelectedItem = JOB.Buf.SubFanUse ? "ON" : "OFF";
        }

        private void LoadAirUnit()
        {
            if (CmbAirUnit.Visible)
            {
                CmbAirUnit.SelectedItem = JOB.Buf.AirUnit == JOB.AUNIT.PPM ? "PPM" : "%";
            }
        }

        private void LoadAirValue()
        {
            if (TxtAirValue != null)
            {
                var value = JOB.Buf.AirValue;
                TxtAirValue.SetValue(value);
                if (PREF.Get().UseLegacySecsGem)
                {
                    _gemSvidList.Add((int)REF.GEM_SVID.N2PPM_SV, value.ToString());
                }
            }
        }

        private void LoadAirType()
        {
            if (PREF.Get().SetN2ModeOnly)
            {
                CmbAirType.SelectedItem = "N2";
            }
            else if (PREF.Get().SetAirMode)
            {
                CmbAirType.SelectedItem = "Air";
            }
            else
            {
                CmbAirType.SelectedItem = JOB.Buf.AirType == JOB.AMODE.N2 ? "N2" : "Air";
            }

            uiCmbAirType_SelectedIndexChanged(null, null);

            if (PREF.Get().UseLegacySecsGem)
            {
                _gemSvidList.Add((int)REF.GEM_SVID.N2AIR_SV, CmbAirType.SelectedItem.Equals("N2") ? "1" : "0");
            }
        }

        private void LoadPcbStop()
        {
            TxtPcbStopCheckTime.SetValue(JOB.Buf.PcbStopCheckTime);
        }

        private void LoadHeaters()
        {
            int SVID = -1;
            for (int i = 0, idx = 0; i < TxtTmpValues.Length; i++)
            {
                if (TxtTmpValues[i].Enabled)
                {
                    var value = idx < JOB.Buf.Heaters.Count ? (int)JOB.Buf.Heaters[idx++] : 0;
                    TxtTmpValues[i].SetValue(value);

                    if (PREF.Get().UseLegacySecsGem)
                    {
                        SVID = GetNextSVID(SVID);
                        _gemSvidList.Add(SVID, value.ToString());
                    }
                }
            }
        }

        private void LoadInverters()
        {
            for (int i = 0; i < TxtBmsValues.Length; i++)
            {
                var value = _main.ConvertBmsUnit(i < JOB.Buf.Inverters.Count ? (int)JOB.Buf.Inverters[i] : 0);
                TxtBmsValues[i].SetValue(value);

                if (PREF.Get().UseLegacySecsGem)
                {
                    _gemSvidList.Add((int)REF.GEM_SVID.BlowerFan_1_SV + i, value.ToString());
                }
            }
        }

        private void LoadCvSpeed()
        {
            for (int i = 0; i < TxtCvsValues.Length; i++)
            {
                var value = _main.ConvertCvsFromMilimeter(i < JOB.Buf.CvSpeeds.Count ? JOB.Buf.CvSpeeds[i] : 0);
                TxtCvsValues[i].SetValue(value);
                if (PREF.Get().UseLegacySecsGem)
                {
                    _gemSvidList.Add((int)REF.GEM_SVID.ConveyorSpeed_1_SV + i, value.ToString());
                }
            }
        }

        private void LoadCvWidth()
        {
            for (int i = 0; i < TxtCvwValues?.Length; i++)
            {
                var value = i < JOB.Buf.CvWidths?.Count ? JOB.Buf.CvWidths[i] : 0;
                TxtCvwValues[i].Float = value;

                if (i < TxtAcwValues?.Length)
                {
                    TxtAcwValues[i].SetMax = value;
                }

                if (PREF.Get().UseLegacySecsGem)
                {
                    _gemSvidList.Add((int)REF.GEM_SVID.ConveyorWidth_1_SV + i, value.ToString("0.#"));
                }
            }
        }

        private void LoadAcw()
        {
            for (var i = 0; i < TxtAcwValues?.Length; i++)
            {
                var value = i < JOB.Buf.Acws?.Count ? JOB.Buf.Acws[i] : 0;
                TxtAcwValues[i].SetValue(value);

                //if( PREF.Get().SetUseSECS_GEM )
                //{
                //    gemSvidList.Add( (int)REF.GEM_SVID.ConveyorWidth_1_SV + i, value.ToString( "0.#" ) );
                //}
            }
        }

        private void ApplyRecipe(bool isNotAskModelchange, bool[] onlyCvwEnabled = null)
        {
            var changeTmp = false;
            var tmps = GetTmpHexValues(ref changeTmp);
            var plc = new Dictionary<DM, string>();
            var plc2 = new Dictionary<DM, string>();
            var d39 = GetD39_SettingChanged(changeTmp);
            var d40 = PLC.Get[DM.D40_SWITCH];

            if (!IsSleepMode) // 슬립 모드에서는 폭 변경을 진행하지 않는다.
            {
                var willChangeCvw1 = false;
                var willChangeCvw2 = false;
                var willChangeAcw1 = false;
                var willChangeAcw2 = false;

                if (PREF2.Get.IsCvw1Enabled)
                {
                    var isSvChangedCvw1 = PV.Get.CvwSvs[0] != TxtCvwValues[0].Decimal;
                    var isOutOfToleranceRangeOfCvw1 = PV.Get.CvwPvs[0].OutOfRange(TxtCvwValues[0].Decimal - PV.Get.D159CvwTolerance, TxtCvwValues[0].Decimal + PV.Get.D159CvwTolerance);
                    willChangeCvw1 = isSvChangedCvw1 || isOutOfToleranceRangeOfCvw1;

                    // lkb 한화비전, 레시피 변경시 폭 수정 안되는 현상, 추적 로그
                    Debugs.Get.MMI.Info(
                        $"[CVW CHECK] " +
                        $"SV={PV.Get.CvwSvs[0]}, " +
                        $"PV={PV.Get.CvwPvs[0]}, " +
                        $"Recipe={TxtCvwValues[0].Decimal}, " +
                        $"RecipeFloat={TxtCvwValues[0].Float}, " +
                        $"Tol={PV.Get.D159CvwTolerance}, " +
                        $"SvChanged={isSvChangedCvw1}, " +
                        $"OutOfTolerance={isOutOfToleranceRangeOfCvw1}, " +
                        $"WillChange={willChangeCvw1}");

                    // 삼성전자 가전에서 한쪽만 폭 변경을 하게끔하는데 사용하는 기능.
                    if (onlyCvwEnabled != null && !onlyCvwEnabled[0]) willChangeCvw1 = false;
                    if (PV.Get.PcbExists[0])
                    {
                        willChangeCvw1 = false;
                        Debugs.Get.MMI.Info("1레인에서 제품이 생산 중이므로 폭 변경 명령을 취소합니다. The conveyor width change is canceled, because the products are being produced in 1 lane.");
                    }

                    if (willChangeCvw1)
                    {
                        plc.Add(DM.D282_SV_CVW1, (TxtCvwValues[0].Float * 10f).ToHex());
                        d39 = d39.SetBit(REF.D39.B04_CVW1_ACTIVATE_SWITCH);
                        Debugs.Get.MMI.Info("컨베이어 폭 1 설정값 변경. setting value of conveyor width 1 is changed.");
                    }

                    if (PREF.Get().IsSingleAcwEnabled)
                    {
                        var isSvChangedAcw1 = PV.Get.AcwSvs[0] != TxtAcwValues[0].Decimal;
                        var isOutOfToleranceRangeOfAcw1 = PV.Get.AcwPvs[0].OutOfRange(TxtAcwValues[0].Decimal - PV.Get.D159CvwTolerance, TxtAcwValues[0].Decimal + PV.Get.D159CvwTolerance);
                        willChangeAcw1 = isSvChangedAcw1 || isOutOfToleranceRangeOfAcw1;
                        if (onlyCvwEnabled != null && !onlyCvwEnabled[0]) willChangeAcw1 = false;
                        if (PV.Get.PcbExists[0])
                        {
                            willChangeAcw1 = false;
                            Debugs.Get.MMI.Info("1레인에서 제품이 생산 중이므로 안티 폭 변경 명령을 취소합니다. The anti conveyor width change is canceled, because the products are being produced in 1 lane.");
                        }

                        if (willChangeCvw1 || willChangeAcw1)
                        {
                            plc.Add(DM.D283_SV_CVW2, (TxtAcwValues[0].GetFloat() * 10f).ToHex());
                            d39 = d39.SetBit(REF.D39.B06_CVW2_ACTIVATE_SWITCH);
                            Debugs.Get.MMI.Info("안티 컨베이어 폭 1 설정값 변경. setting value of the anti conveyor width 1 is changed.");
                        }
                    }

                    if (PREF.Get().IsDualAcwEnabled)
                    {
                        var isSvChangedAcw1 = PV.Get.AcwSvs[0] != TxtAcwValues[0].Decimal;
                        var isOutOfToleranceRangeOfAcw1 = PV.Get.AcwPvs[0].OutOfRange(TxtAcwValues[0].Decimal - PV.Get.D159CvwTolerance, TxtAcwValues[0].Decimal + PV.Get.D159CvwTolerance);
                        willChangeAcw1 = isSvChangedAcw1 || isOutOfToleranceRangeOfAcw1;
                        if (onlyCvwEnabled != null && !onlyCvwEnabled[0]) willChangeAcw1 = false;
                        if (PV.Get.PcbExists[0])
                        {
                            willChangeAcw1 = false;
                            Debugs.Get.MMI.Info("1레인에서 제품이 생산 중이므로 안티 폭 변경 명령을 취소합니다. The anti conveyor width change is canceled, because the products are being produced in 1 lane.");
                        }

                        if (willChangeCvw1 || willChangeAcw1)
                        {
                            plc.Add(DM.D8200_ACW_SV1, (TxtAcwValues[0].GetFloat() * 10f).ToHex());
                            d40 = d40.SetBit(REF.D40.B08_ACW1_ACTIVATE_SWITCH);
                            Debugs.Get.MMI.Info("안티 컨베이어 1 폭 설정값 변경.");
                        }
                    }
                }

                if (PREF2.Get.IsCvw2Enabled)
                {
                    var isSvChangedCvw2 = PV.Get.CvwSvs[1] != TxtCvwValues[1].Decimal;
                    var isOutOfToleranceRangeOfCvw2 = PV.Get.CvwPvs[1].OutOfRange(TxtCvwValues[1].Decimal - PV.Get.D159CvwTolerance, TxtCvwValues[1].Decimal + PV.Get.D159CvwTolerance);
                    willChangeCvw2 = isSvChangedCvw2 || isOutOfToleranceRangeOfCvw2;
                    // 삼성전자 가전에서 한쪽만 폭 변경을 하게끔하는데 사용하는 기능.
                    if (onlyCvwEnabled != null && !onlyCvwEnabled[1]) willChangeCvw2 = false;
                    if (PV.Get.PcbExists[1])
                    {
                        willChangeCvw2 = false;
                        Debugs.Get.MMI.Info("2레인에서 제품이 생산 중이므로 폭 변경 명령을 취소합니다. The conveyor width change is canceled, because the products are being produced in 2 lane.");
                    }

                    if (willChangeCvw2)
                    {
                        plc.Add(DM.D283_SV_CVW2, (TxtCvwValues[1].Float * 10f).ToHex());
                        d39 = d39.SetBit(REF.D39.B06_CVW2_ACTIVATE_SWITCH);
                        Debugs.Get.MMI.Info("컨베이어 폭 2 설정값 변경.");
                    }

                    if (PREF.Get().IsDualAcwEnabled)
                    {
                        var isSvChangedAcw2 = PV.Get.AcwSvs[1] != TxtAcwValues[1].Decimal;
                        var isOutOfToleranceRangeOfAcw2 = PV.Get.AcwPvs[1].OutOfRange(TxtAcwValues[1].Decimal - PV.Get.D159CvwTolerance, TxtAcwValues[1].Decimal + PV.Get.D159CvwTolerance);
                        willChangeAcw2 = isSvChangedAcw2 || isOutOfToleranceRangeOfAcw2;
                        if (onlyCvwEnabled != null && !onlyCvwEnabled[1]) willChangeAcw2 = false;
                        if (PV.Get.PcbExists[1])
                        {
                            willChangeAcw2 = false;
                            Debugs.Get.MMI.Info("2레인에서 제품이 생산 중이므로 안티 폭 변경 명령을 취소합니다. The change of anti conveyor width is canceled, because the products are producing in 2 lane.");
                        }

                        if (willChangeCvw2 || willChangeAcw2)
                        {
                            plc.Add(DM.D8300_ACW_SV2, (TxtAcwValues[1].GetFloat() * 10f).ToHex());
                            d40 = d40.SetBit(REF.D40.B09_ACW2_ACTIVATE_SWITCH);
                            Debugs.Get.MMI.Info("안티 컨베이어 2 폭 설정값 변경.");
                        }
                    }
                }

                // 사용자에게 폭 변경을 물어본다.
                if (!isNotAskModelchange && _mode != MODE_AUTO_READ)
                {
                    if (willChangeCvw1 || willChangeCvw2)
                    {
                        if (PREF2.Get.UseConfirmationMessageForCvw)
                        {
                            if (TsmLangs.No == MsgBox2.ShowDialog(this, "TSM Reflow", Langs.MESSAGE_CONVEYOR_WIDTH_ADJUST, TsmLangs.Yes, TsmLangs.No))
                            {
                                if (PREF2.Get.IsCvw1Enabled) d39 = d39.ResetBit(REF.D39.B04_CVW1_ACTIVATE_SWITCH);
                                if (PREF2.Get.IsCvw2Enabled) d39 = d39.ResetBit(REF.D39.B06_CVW2_ACTIVATE_SWITCH);
                                Debugs.Get.MMI.Info($"{Langs.MESSAGE_CONVEYOR_WIDTH_ADJUST} => {TsmLangs.No}");

                                //if(willChangeAcw1 || willChangeAcw2)
                                //{
                                //    if(PREF2.Get.UseConfirmationMessageForAcw)
                                //    {
                                //        if(TsmLangs.No == MsgBox2.ShowDialog(this, "TSM Reflow", Langs.MESSAGE_ANTI_CONVEYOR_WIDTH_ADJUST, TsmLangs.Yes, TsmLangs.No))
                                //        {
                                //            if(PREF2.Get.IsCvw1Enabled && PREF.Get().IsSingleAcwEnabled) d39 = d39.ResetBit(REF.D39.B06_CVW2_ACTIVATE_SWITCH);
                                //            if(PREF2.Get.IsCvw1Enabled && PREF.Get().IsDualAcwEnabled) d40 = d40.ResetBit(REF.D40.B08_ACW1_ACTIVATE_SWITCH);
                                //            if(PREF2.Get.IsCvw2Enabled && PREF.Get().IsDualAcwEnabled) d40 = d40.ResetBit(REF.D40.B09_ACW2_ACTIVATE_SWITCH);
                                //            Debugs.Get.DebugMMI.Info($"{Langs.MESSAGE_ANTI_CONVEYOR_WIDTH_ADJUST} => {TsmLangs.No}");
                                //        } 
                                //    }
                                //}
                            }
                        }

                    }
                    if (willChangeAcw1 || willChangeAcw2)
                    {
                        if (PREF2.Get.UseConfirmationMessageForAcw)
                        {
                            if (TsmLangs.No == MsgBox2.ShowDialog(this, "TSM Reflow", Langs.MESSAGE_ANTI_CONVEYOR_WIDTH_ADJUST, TsmLangs.Yes, TsmLangs.No))
                            {
                                if (PREF2.Get.IsCvw1Enabled && PREF.Get().IsSingleAcwEnabled) d39 = d39.ResetBit(REF.D39.B06_CVW2_ACTIVATE_SWITCH);
                                if (PREF2.Get.IsCvw1Enabled && PREF.Get().IsDualAcwEnabled) d40 = d40.ResetBit(REF.D40.B08_ACW1_ACTIVATE_SWITCH);
                                if (PREF2.Get.IsCvw2Enabled && PREF.Get().IsDualAcwEnabled) d40 = d40.ResetBit(REF.D40.B09_ACW2_ACTIVATE_SWITCH);
                                Debugs.Get.MMI.Info($"{Langs.MESSAGE_ANTI_CONVEYOR_WIDTH_ADJUST} => {TsmLangs.No}");
                            }
                        }
                    }
                }

                //// 제품을 생산하는 경우 폭 변경 명령을 취소한다.
                //if (PREF2.Get.IsCvw1Enabled && PV.Get.PcbExists[0])
                //{
                //    d39 = d39.ResetBit(REF.D39.B04_CVW1_ACTIVATE_SWITCH);
                //    if (PREF.Get().IsSingleAcwEnabled)
                //    {
                //        d39 = d39.ResetBit(REF.D39.B06_CVW2_ACTIVATE_SWITCH);
                //    }
                //    if (PREF.Get().IsDualAcwEnabled)
                //    {
                //        d40 = d40.ResetBit(REF.D40.B08_ACW1_ACTIVATE_SWITCH);
                //    }
                //}

                //if (PREF2.Get.IsCvw2Enabled && PV.Get.PcbExists[1])
                //{
                //    d39 = d39.ResetBit(REF.D39.B06_CVW2_ACTIVATE_SWITCH);
                //    if (PREF.Get().IsDualAcwEnabled)
                //    {
                //        d40 = d40.ResetBit(REF.D40.B09_ACW2_ACTIVATE_SWITCH);
                //    }
                //}
            }

            // tmp
            plc.Add(DM.D200_16CH_SV_TMP01, tmps[0]);
            plc.Add(DM.D216_16CH_SV_TMP16, tmps[1]);
            Debugs.Get.MMI.Info("온도 설정값 변경.");

            // cvs
            //plc.Add(DM.D284_SV_CVS1, GetCvs());
            if (PREF2.Get.IsCvs1Enabled && !PV.Get.PcbExists[0]) plc.Add(DM.D284_SV_CVS1, GetCvs(0).ToHex());
            if (PREF2.Get.IsCvs2Enabled && !PV.Get.PcbExists[1]) plc.Add(DM.D285_SV_CVS2, GetCvs(1).ToHex());
            Debugs.Get.MMI.Info("컨베이어 속도 1 설정값 변경.");

            // bms
            plc.Add(DM.D264_SV_BMS1, GetBlowerValues());
            Debugs.Get.MMI.Info("블로우 모터 설정값 변경.");

            // air
            plc.Add(DM.D287_SV_AIR, GetAirHex());
            Debugs.Get.MMI.Info("산소농도 설정값 변경.");

            plc.Add(DM.D286_SV_DELAY_TIME_PCB_STOP, GetPcbStopValues());
            Debugs.Get.MMI.Info("PCB 정지 시간 설정.");

            plc.Add(DM.D260_SV_SMEMA_INTERVAL, GetD260_SmemaInterval() + GetD261_N2BlockTime());
            Debugs.Get.MMI.Info("스메마 출력 간격 시간 및 질소 차단 시간 설정.");

            // 260327 jdh
            // 이규봉 대리님 수정 요청: 투입/배출 카운트 리셋이 1번만 되고있음
            // -> 카운트 리셋이 전부 되던지 아예 안되던지 해야하는게 맞는거같음
            // 전광석 부장님: 모든 라인 클리어 되는게 맞음 -> 일반 장비는 4라인까지 클리어
            // 코드 수정
            for (int i = 0; i < PREF.Get().SetPWBMonitor; i++)
            {
                switch (i)
                {
                    case 0:
                        plc2.Add(DM.D32_PV_PCB_IN_CNT1, "00000000"); // 2워드 초기화
                        break;
                    case 1:
                        plc2.Add(DM.D90_PV_PCB_IN_CNT2, "00000000");
                        break;
                    case 2:
                        plc2.Add(DM.D446_PV_PCB_IN_CNT_3, "00000000");
                        break;
                    case 3:
                        plc2.Add(DM.D448_PV_PCB_IN_CNT_4, "00000000");
                        break;
                }
            }

            Debugs.Get.MMI.Info("투입/배출 카운트 리셋.");

            if (_main.IsPSAUsed())
            {
                plc.Add(DM.D35_SWITCH, GetD35_ActionFlag());
                Debugs.Get.MMI.Info("PSA 설정 변경.");
            }

            if (PREF.Get().useEachTmpAlarm)
            {
                #region Tmp Errors
                WD.Get.ClearTmpErrs();

                for (int idx = 0; idx < TxtTmpLslValues.Count; idx++)
                {
                    WD.Get.TmpErrUcls[idx] = TxtTmpUslValues[idx].Text.ToInt();
                    if (PREF.Get().UseNewHanyoungController)
                        WD.Get.TmpErrLcls[idx] = TxtTmpLslValues[idx].Text.ToInt();
                    else
                        WD.Get.TmpErrLcls[idx] = -TxtTmpLslValues[idx].Text.ToInt();
                }

                var ucl = WD.Get.TmpErrUcls.Select(x => x.ToHex()).ToArray().Join("");
                var lcl = WD.Get.TmpErrLcls.Select(x => ((short)x).ToHex()).ToArray().Join("");

                plc.Add(DM.D2300_16CH_SV_TMP_UPPER_ERROR_EX, ucl.Substring(00, 64));
                plc.Add(DM.D2316_16CH_SV_TMP_UPPER_ERROR_EX, ucl.Substring(64, 64));

                plc.Add(DM.D2400_16CH_SV_TMP_LOWER_ERROR_EX, lcl.Substring(00, 64));
                plc.Add(DM.D2416_16CH_SV_TMP_LOWER_ERROR_EX, lcl.Substring(64, 64));

                Debugs.Get.MMI.Info(
                    $"온도 에러 범위 설정 변경." +
                    $"\r\n{WD.Get.TmpErrUcls.ToJson()}" +
                    $"\r\n{WD.Get.TmpErrLcls.ToJson()}");
                #endregion
                #region Tmp Warnings
                var uclWrn = new float[32];
                var lclWrn = new float[32];
                for (int i = 0; i < 32; i++)
                {
                    if (i < PREF.Get().CountOfEntireHeaters)
                    {
                        uclWrn[i] = WD.Get.GetTmpWrnUcl4Plc(i);
                        lclWrn[i] = WD.Get.GetTmpWrnLcl4Plc(i);
                    }
                    else
                    {
                        uclWrn[i] = 0;
                        lclWrn[i] = 0;
                    }
                }

                var uclWrnList = uclWrn.Select(x => x.ToHex()).ToArray().Join("");
                var lclWrnList = lclWrn.Select(x => x.ToHex()).ToArray().Join("");

                plc.Add(DM.D2350_16CH_SV_TMP_UPPER_WARNING_EX, uclWrnList.Substring(00, 64));
                plc.Add(DM.D2366_16CH_SV_TMP_UPPER_WARNING_EX, uclWrnList.Substring(64, 64));

                plc.Add(DM.D2450_16CH_SV_TMP_LOWER_WARNING_EX, lclWrnList.Substring(00, 64));
                plc.Add(DM.D2466_16CH_SV_TMP_LOWER_WARNING_EX, lclWrnList.Substring(64, 64));

                Debugs.Get.MMI.Info(
                    $"온도 경고 범위 설정 변경." +
                    $"\r\n{uclWrn.ToJson()}" +
                    $"\r\n{lclWrn.ToJson()}");
                #endregion
            }

            _main._plcPort.Write(plc);

            _main._plcPort.Write(
                new int[]
                {
                    (int)DM.D39_SettingChanged,
                    (int)DM.D40_SWITCH
                },
                new string[]
                {
                    d39.ToHex(),
                    d40.ToHex()
                });

            _main._plcPort.Write(plc2);
            Debugs.Get.MMI.Info("온도 변경 실행 플래그 변경, 컨베이어 폭 변경 실행 플래그 변경, 안티 컨베이어 폭 변경 실행 플래그 변경.");
            Debugs.Get.MMI.Info("안티 컨베이어 폭 변경 실행 플래그 변경.");
            WD.Set();

            if (PREF.Get().UsePSASettings)
            {
                ApplyPSASettings();
                if (PREF.Get().UsePSA)
                {
                    _irf.WritePLC_PSASettings();
                }
                Debugs.Get.MMI.Info("PSA 설정.");
            }

            StartClosingTimer();
        }

        private void StartClosingTimer()
        {
            Cursor = Cursors.WaitCursor;

            BtnOK.Text = Langs.TRANSFERRING_DATA;
            BtnOK.ForeColor = Color.Red;
            BtnOK.Click -= BtnOK_Click;

            var count = 0;
            var timer = new System.Timers.Timer(500);
            timer.AutoReset = false;
            timer.Elapsed += (s, e) =>
            {
                if (_main._plcPort.IsEmptyWriteCommands() || count > 20)
                {
                    CloseThis();
                }
                else
                {
                    count++;
                    timer.Start();
                }
            };
            timer.Start();
        }

        private void CloseThis()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => CloseThis()));
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
            Dispose();
        }

        private void ApplyPSASettings()
        {
            var flow = TxtFlowLiterPerMinute.Text.ToFloat();
            var ppm = TxtFlowO2Level.Text.ToFloat();
            var swingtime = TxtFlowSwingTimeSecond.Text.ToInt();

            if (flow != 0f && ppm != 0f)
            {
                var find = false;
                var settings = PREF.Get().PSASettings;

                for (int i = 0; i < PREF.Get().PSASettings.Length; i++)
                {
                    var f = settings[i].Flow;
                    var p = settings[i].O2Level;
                    var s = settings[i].SwingTimeD234;

                    if (flow == f && ppm == p && swingtime == s)
                    {
                        //settings[i].Use = true;
                        PREF.Get().PSASettingIndex = i;
                        find = true;
                        break;
                    }
                }

                if (!find)
                {
                    //PREF.Get().PSASettingIndex = 9;

                    //settings[9].Flow = flow;
                    //settings[9].O2Level = ppm;
                    //settings[9].SwingTimeD234 = swingtime;
                }

                if (PREF.Get().UsePSASettings)
                {
                    PV.Get.SetSetting_PSA();
                }
            }
        }


        private void LoadRecipeByUser(string jobFilePath)
        {
            _main.UpdateJobFilePath(jobFilePath);

            ApplyRecipe(false);

            RcpChangedByUser?.Invoke(this, jobFilePath);
        }

        private void LoadRecipeByComm()
        {
            if (_autoFilePath != null)
            {
                LoadJobFile(_autoFilePath);
                ApplyRecipe(false);
                RcpChangedByComm?.Invoke(this, _autoFilePath);
            }
        }

        public void LoadRecipe_Auto(string jobFilePath)
        {
            if (System.IO.File.Exists(jobFilePath))
            {
                LoadJobFile(jobFilePath);
                ApplyRecipe(true); // -- Model Change 서버가 열려 있을 경우 Load 되는 컨베이어 폭이 달라도 Message Box 없이 자동 적용
                RcpChangedByComm?.Invoke(this, jobFilePath);
            }
            else
            {
                Debugs.Get.MMI.Info($"The job file has not existed. : {jobFilePath}");
            }
        }

        public void LoadRecipe_Auto(JOB preJob1, JOB preJob2, JOB job1, JOB job2)
        {
            var jobPath = "";
            var cvwsEnabled = new bool[2];

            // T
            if (job1 != null && job2 != null)
            {
                cvwsEnabled[0] = cvwsEnabled[1] = true;

                LoadJobFile(job1);
                if (job2 != null)
                {
                    JOB.Buf.CvWidths[1] = job2.CvWidths[1];
                    TxtCvwValues[1].Float = JOB.Buf.CvWidths[1];
                    JOB.Buf.Acws[1] = job2.Acws[1];
                    TxtAcwValues[1].SetValue(JOB.Buf.Acws[1]);
                }
                jobPath = job1.FilePath;
            }
            // F
            else if (job1 != null && job2 == null)
            {
                cvwsEnabled[0] = true;

                LoadJobFile(job1);
                if (preJob2 != null)
                {
                    JOB.Buf.CvWidths[1] = preJob2.CvWidths[1];
                    TxtCvwValues[1].Float = JOB.Buf.CvWidths[1];
                    JOB.Buf.Acws[1] = preJob2.Acws[1];
                    TxtAcwValues[1].SetValue(JOB.Buf.Acws[1]);
                }
                jobPath = job1.FilePath;
            }
            // R
            else if (job1 == null && job2 != null)
            {
                cvwsEnabled[1] = true;

                LoadJobFile(job2);
                if (preJob1 != null)
                {
                    JOB.Buf.CvWidths[0] = preJob1.CvWidths[0];
                    TxtCvwValues[0].Float = JOB.Buf.CvWidths[0];
                    JOB.Buf.Acws[0] = preJob1.Acws[0];
                    TxtAcwValues[0].SetValue(JOB.Buf.Acws[0]);
                }
                jobPath = job2.FilePath;
            }

            ApplyRecipe(true, cvwsEnabled);

            RcpChangedByComm?.Invoke(this, jobPath);
        }

        private void SelectJobFile()
        {
            if (LstFileNameList.SelectedItem != null)
            {
                _gemSvidList.Clear();

                var fileName = LstFileNameList.SelectedItems[0].ToString();

                LoadJobFile(TxtRecipeDirPath.Text + "\\" + fileName);

                TxtFileName.Text = fileName.Substring(0, fileName.LastIndexOf('.'));
            }
        }
        #endregion

        #region SaveRecipe
        private void SaveJobFile(string filePath)
        {
            try
            {
                JOB.Buf.Heaters.Clear();
                for (int i = 0; i < TxtTmpValues.Length; i++)
                {
                    if (TxtTmpValues[i].Enabled)
                    {
                        JOB.Buf.Heaters.Add(TxtTmpValues[i].GetIntValue());
                    }
                }
                JOB.Buf.Inverters = TxtBmsValues?.Select(x => (float)_main.ApplyBlowerValue(x.GetIntValue())).ToList();
                JOB.Buf.CvSpeeds = TxtCvsValues?.Select(x => (float)_main.ConvertCvsToMilimeter(x.GetFloat())).ToList();
                JOB.Buf.CvWidths = TxtCvwValues?.Select(x => x.Float).ToList();
                JOB.Buf.Acws = TxtAcwValues?.Select(x => x.GetFloat()).ToList();
                for (int i = 0; i < TxtTmpUslValues.Count; i++)
                {
                    JOB.Buf.UpperTmpErrs[i] = TxtTmpUslValues[i].Text.ToInt();
                }
                for (int i = 0; i < TxtTmpLslValues.Count; i++)
                {
                    JOB.Buf.LowerTmpErrs[i] = TxtTmpLslValues[i].Text.ToInt();
                }

                JOB.Buf.AirType = CmbAirType.SelectedItem.Equals("N2") ? JOB.AMODE.N2 : JOB.AMODE.O2;
                JOB.Buf.AirUnit = CmbAirUnit.SelectedItem.Equals("PPM") ? JOB.AUNIT.PPM : JOB.AUNIT.PCT;
                JOB.Buf.AirValue = TxtAirValue.GetFloat();

                JOB.Buf.Flowrate = new float[]
                {
                    TxtFlowLiterPerMinute.Text.ToFloat(),
                    TxtFlowCubicMeterPerSecond.Text.ToFloat(),
                    TxtFlowSCFH.Text.ToFloat(),
                    TxtFlowO2Level.Text.ToFloat(),
                    TxtFlowSwingTimeSecond.Text.ToFloat(),
                };
                JOB.Buf.PcbStopCheckTime = TxtPcbStopCheckTime.GetIntValue();
                JOB.Buf.SubFanUse = CbbSubFanUse.SelectedItem.Equals("ON") ? true : false;
                JOB.Buf.SmemaInterval = TxtSmemaInterval.GetIntValue();
                JOB.Buf.N2BlockingTime = TxtN2BlockingTime.GetIntValue();


                //JOB.Buf.YuraType = uiRdo_Entrance.Checked ? JOB.YURA.ENTR : JOB.YURA.EXIT;
                //JOB.Buf.YuraIP = uiTxt_YURA_ServerIP.Text;
                //JOB.Buf.YuraPort = uiTxt_YURA_ServerPort.Text.ToInt();
                //JOB.Buf.YuraNetworkUse = uiChk_UseNetwork.Checked;
                //JOB.Buf.YuraPlcCheckUse = uiChk_UsePLC.Checked;
                //JOB.Buf.YuraSelectCode = uiTxt_YURA_SearchCode.Text.ToInt();
                //JOB.Buf.YuraInsertCode = uiTxt_YURA_InsertCode.Text.ToInt();
                //JOB.Buf.YuraCompanyNo = uiTxt_YURA_CompanyNo.Text;
                //JOB.Buf.YuraArrayCount = uiTxt_YURA_ArrayCount.Text;
                //JOB.Buf.YuraPhase = uiTxt_YuraPhase.Text.ToInt();

                JOB.Save(filePath);

                //var log = "";

                //log += JOB.Buf.Heaters?.Aggregate("\r\nTMP", (x1, x2) => $"{x1} | {x2}");
                //log += JOB.Buf.Inverters?.Aggregate("\r\nBMS", (x1, x2) => $"{x1} | {x2}");
                //log += JOB.Buf.CvSpeeds?.Aggregate("\r\nCVS", (x1, x2) => $"{x1} | {x2}");
                //log += JOB.Buf.CvWidths?.Aggregate("\r\nCVW", (x1, x2) => $"{x1} | {x2}");
                //log += JOB.Buf.Acws?.Aggregate("\r\nACW", (x1, x2) => $"{x1} | {x2}");
                //log += JOB.Buf.UpperTmpErrs?.Aggregate("\r\nUpTmpErr", (x1, x2) => $"{x1} | {x2}");
                //log += JOB.Buf.LowerTmpErrs?.Aggregate("\r\nLoTmpErr", (x1, x2) => $"{x1} | {x2}");
                //log += $"\r\nAirType | {JOB.Buf.AirType}";
                //log += $"\r\nAirUnit | {JOB.Buf.AirUnit}";
                //log += $"\r\nAirValue | {JOB.Buf.AirValue}";
                //log += JOB.Buf.Flowrate?.Aggregate("\r\nFlowrate", (x1, x2) => $"{x1} | {x2}");
                //log += $"\r\nPcbStopCheckTime | {JOB.Buf.PcbStopCheckTime}";
                //log += $"\r\nSubFanUse | {JOB.Buf.SubFanUse}";
                //log += $"\r\nSmemaInterval | {JOB.Buf.SmemaInterval}";
                //log += $"\r\nN2BlockingTime | {JOB.Buf.N2BlockingTime}";
                //log += $"\r\n YuraType | {JOB.Buf.YuraType}";
                //log += $"\r\n YuraIP | {JOB.Buf.YuraIP}";
                //log += $"\r\n YuraPort | {JOB.Buf.YuraPort}";
                //log += $"\r\n YuraNetworkUse | {JOB.Buf.YuraNetworkUse}";
                //log += $"\r\n YuraPlcCheckUse | {JOB.Buf.YuraPlcCheckUse}";
                //log += $"\r\n YuraSelectCode | {JOB.Buf.YuraSelectCode}";
                //log += $"\r\n YuraInsertCode | {JOB.Buf.YuraInsertCode}";
                //log += $"\r\n YuraCompanyNo | {JOB.Buf.YuraCompanyNo}";
                //log += $"\r\n YuraArrayCount | {JOB.Buf.YuraArrayCount}";
                //log += $"\r\n YuraPhase | {JOB.Buf.YuraPhase}";

                //Main.//SvLog?.Info($"{filePath}" + log);

                // 260929 jdh 동아 전기 부품
                if (PREF2.Get.IsDongAElectricParts)
                {
                    string recipeName = Path.GetFileNameWithoutExtension(filePath);

                    if (!string.IsNullOrEmpty(recipeName))
                    {
                        var config = DongAElectricParts.Config.RecipeModelConfig.Get;
                        var modelNames = DongAElectricPartsGetModelNameList(_txtDongAElectricPartsModelName.Text.ToUpperInvariant());
                        var recipeModelInfo = config.RecipeModelList.FirstOrDefault(x => string.Equals(x.RecipeName, recipeName, StringComparison.OrdinalIgnoreCase));

                        if (recipeModelInfo == null)
                        {
                            recipeModelInfo = new DongAElectricParts.Config.RecipeModelInfo();
                            recipeModelInfo.RecipeName = recipeName;
                            config.RecipeModelList.Add(recipeModelInfo);
                        }

                        // 현재 입력한 모델명 목록으로 저장합니다.
                        recipeModelInfo.ModelNameList = modelNames.ToList();

                        DongAElectricParts.Config.RecipeModelConfig.Set();
                    }
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        public string[] DongAElectricPartsGetModelNameList(string text)
        {
            if (string.IsNullOrEmpty(text)) { return new string[] { "" }; }

            return text.Split(',').Select(x => x.Trim()).Where(x => x.Length > 0).ToArray();
        }

        private void ChangeValues_SVID()
        {
            int SVID = -1;
            for (int i = 0; i < TxtTmpValues.Length; i++)
            {
                if (TxtTmpValues[i].Enabled)
                {
                    SVID = GetNextSVID(SVID);
                    GEM_SetSV(SVID, TxtTmpValues[i].GetIntValue().ToString());
                }
            }

            for (int i = 0; i < TxtBmsValues.Length; i++)
            {
                GEM_SetSV((int)REF.GEM_SVID.BlowerFan_1_SV + i, TxtBmsValues[i].GetIntValue().ToString());
            }

            for (int i = 0; i < TxtCvsValues.Length; i++)
            {
                GEM_SetSV((int)REF.GEM_SVID.ConveyorSpeed_1_SV + i, TxtCvsValues[i].GetFloat().ToString());
            }

            if (TxtCvwValues != null)
            {
                for (int i = 0; i < TxtCvwValues.Length; i++)
                {
                    GEM_SetSV((int)REF.GEM_SVID.ConveyorWidth_1_SV + i, TxtCvwValues[i].Float.ToString());
                }
            }

            GEM_SetSV((int)REF.GEM_SVID.N2AIR_SV, CmbAirType.SelectedItem.Equals("N2") ? "1" : "0");

            GEM_SetSV((int)REF.GEM_SVID.N2PPM_SV, TxtAirValue.GetIntValue().ToString());

            GEM_SetSV((int)REF.GEM_SVID.SmemaTimeSV, TxtN2BlockingTime.GetIntValue().ToString());
        }

        private void GEM_SetSV(int svid, string v)
        {
            if (PREF.Get().UseLegacySecsGem == false)
                return;

            if (_gemSvidList[svid] != null)
            {
                if (!_gemSvidList[svid].Equals(v))
                {
                    _gemSvidList[svid] = v;
                }
                else
                {
                    _gemSvidList.Remove(svid);
                }
            }
            else
            {
                _gemSvidList.Add(svid, v);
            }
        }

        public void EditRecipe(string filePath, bool modifyEventFlag = false)
        {
            try
            {
                // 섹잼 통신 값 갱신
                ChangeValues_SVID();
                _main.GEM_SendS6F11_ParamChanged(_gemSvidList, TxtFileName.Text);

                // 잡 파일 저장
                SaveJobFile(filePath);

                if (_mode == MODE_MODIFY)
                {
                    SelectJobFile();
                    RcpRevised?.Invoke(this, filePath);
                }
                else if (_mode == MODE_CREATE)
                {
                    if (modifyEventFlag)
                    {
                        RcpRevised?.Invoke(this, filePath);
                    }
                    else
                    {
                        RcpCreated?.Invoke(this, filePath);
                    }
                    _main.UpdateJobFilePath(filePath);
                    UpdateFileList();
                }
                else if (_mode == MODE_SETTING_CHANGE)
                {
                    RcpRevised?.Invoke(this, filePath);
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void SaveRecipe(string jobFilePath)
        {
            var fileExists = false;
            if (System.IO.File.Exists(jobFilePath))
            {
                string msg = jobFilePath + " : " + Langs.MESSAGE_THE_SAME_FILE_NAE_ALREADY_EXISTS_DO_YOU_WANT_TO_OVERWRITE_IT;
                if (DialogResult.OK != MessageBox.Show(msg, "TSM Reflow", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk))
                {
                    return;
                }
                fileExists = true;
            }
            _gemSvidList.Clear();
            EditRecipe(jobFilePath, fileExists);
        }

        private void AutoSaveRecipe()
        {
            if (_autoFilePath != null)
            {
                EditRecipe(_autoFilePath);
            }
            this.Close();
            this.Dispose();
        }
        #endregion
    }
}
