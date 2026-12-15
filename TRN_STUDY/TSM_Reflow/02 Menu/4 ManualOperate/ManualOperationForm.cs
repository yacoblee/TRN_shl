using EcoScience.Model;
using NamkangControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using TsmReference;

namespace TSM_Reflow.Operate
{
    public partial class ManualOperationForm : Form
    {
        private Main main;
        private int zoneNum;

        private CheckBox[] uiChkHeaters;
        private CheckBox[] uiChkInverters;
        private CheckBox[] conveyerCheck;

        private CheckBox[] uiChkCoolers;

        private Timer closeTimer;
        private int closeCount;

        public int D37HeaterPowerOn { get; set; } = 0;
        public int D38HeaterPowerOn { get; set; } = 0;
        public int OperateValue { get; set; } = 0;
        public int N2InnerPurity { get; set; } = 0;

        // 260307 jdh 전시회

        // O2 Analyzer
        private bool _chkO2AnalyzerFrontZoneChecked;
        private bool _chkO2AnalyzerExitZoneChecked;
        private bool _chkO2AnalyzerReflowChecked;
        private bool _chkO2AnalyzerSupplyChecked;

        private O2Analyzer _o2Analyzer;
        public ManualOperationForm(Main main, O2Analyzer o2Analyzer)
        {
            InitializeComponent();
            this.main = main;
            this.zoneNum = Main.HEAT_NUMBER * 2;

            // 260307 jdh 전시회
            //if (o2Analyzer != null && PREF2.Get.AutoN2Concentration)
            if (o2Analyzer != null && PREF2.Get.AutoN2Concentration && !PREF2.Get.UseN2BalanceMode)
            {
                _o2Analyzer = o2Analyzer;
                _o2Analyzer.O2AnalyzerDataReceived += _o2Analyzer_O2AnalyzerDataReceived;
                this.main.N2PressureChanged += Main_N2PressureChanged;
                this.main.FlowRatePvChanged += Main_FlowRatePvChanged;
                this.main.O2AnalyzerSolValveStateChanged += Main_O2AnalyzerSolValveStateChanged;
            }
        }

        public void InitializeManualOperationForm()
        {
            uiChkHeaters_Initialize(D37HeaterPowerOn, D38HeaterPowerOn);

            uiPanel_EntranceHeater.Visible = PREF.Get().SetFrontZoneUse;
            bool useCoolPanel = PREF.Get().SetCoolZoneUse && PREF.Get().SetCoolNo > 0;
            uiPanel_CoolHeaters.Visible = useCoolPanel;

            //if ( !Preference.Get().SetFrontZoneUse && !useCoolPanel )
            //{
            //    int y = customCoolPanel.Location.Y;
            //    customBlowerInfoPanel.Location = new Point( customBlowerInfoPanel.Location.X, y );
            //    customConveyerInfoPanel.Location = new Point( customN2SupplyPanel.Width + 10, y );

            //    y = cusotmInnerPurityPanel.Location.Y;
            //    customN2SupplyPanel.Location = new Point( customN2SupplyPanel.Location.X, y );

            //    int width = !Preference.Get().SetShowInnerPurity ? customPanel6.Width / 2 - 5 : customPanel6.Width / 3 - 5;

            //    customConveyerInfoPanel.Width = customConveyerInfoPanel.Width + 122;
            //    customBlowerInfoPanel.Width = customConveyerInfoPanel.Width + 40;

            //    cusotomPSAPanel.Width = width + 2;
            //    customN2SupplyPanel.Width = !Preference.Get().SetShowInnerPurity || !main.IsUsePSA() ? customBlowerInfoPanel.Width : width;
            //    cusotmInnerPurityPanel.Width = !Preference.Get().SetShowInnerPurity || !main.IsUsePSA() ? customConveyerInfoPanel.Width : width;

            //    cusotmInnerPurityPanel.Location = new Point( customN2SupplyPanel.Location.X + customN2SupplyPanel.Width + 5, y );
            //    int pointx = !Preference.Get().SetShowInnerPurity ? customN2SupplyPanel.Location.X + customN2SupplyPanel.Width + 5 :
            //                                                   cusotmInnerPurityPanel.Location.X + cusotmInnerPurityPanel.Width + 5;
            //    cusotomPSAPanel.Location = new Point( pointx, y );
            //}

            if (PREF.Get().SetFrontZoneUse)
            {
                int index = main.GetIdx_ZoneAdr(PREF.Get().SetTopTempControlModel ? zoneNum / 2 : zoneNum);
                uiChkEntryHeater.CheckedChanged += new EventHandler(uiChkHeaters_CheckedChanged);
                uiChkEntryHeater.Checked = index <= 15 ? (D37HeaterPowerOn & Main.TEMPS_INDEX_VALUES[index]) == Main.TEMPS_INDEX_VALUES[index] :
                        (D38HeaterPowerOn & Main.TEMPS_INDEX_VALUES[index]) == Main.TEMPS_INDEX_VALUES[index];
            }
            if (PREF.Get().SetCoolZoneUse)
            {
                uiChkCoolers_Initialize(D37HeaterPowerOn, D38HeaterPowerOn);
            }

            ExitZone_Initialize(D37HeaterPowerOn, D38HeaterPowerOn);

            uiChkInverters_Initialize();
            uiChkConveyors_Initialize();

            // N2
            pnlN2.Visible = PREF.Get().SetAirMode == false && PV.Get.AirMode.ToUpper() == "N2";
            //var n2SupplyName = Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR_N2SUPPLY_GENERAL;
            //var n2SupplyType = PREF.Get().SetN2SupplyType;
            //var isN2SuppyCheck = false;
            //var inN2On = operateValue.IsBitOn(13);

            //if (n2SupplyType == PREF.N2_SUPPLY_NORMAL)
            //{
            //    n2SupplyName = Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR_N2SUPPLY_GENERAL;
            //    isN2SuppyCheck = inN2On;
            //}
            //else if (n2SupplyType == PREF.N2_SUPPLY_FLUX)
            //{
            //    n2SupplyName = Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR_N2SUPPLY_FLOW_RATE;
            //    isN2SuppyCheck = inN2On && main._D239PSAValveVoltage != 0;
            //}

            chkN2In.Text = Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR_N2SUPPLY_GENERAL;
            chkN2In.Checked = OperateValue.IsBitOn(13);

            // PSA
            bool psa = main.IsPSAUsed();
            pnlPSA.Visible = psa;
            if (psa)
            {
                checkbox_Operate_PSA_PSAUse.Checked = REF.IsOn(main._d35, REF.B11);
            }

            // N2 PURITY
            bool ispurity = REF.IsOn(N2InnerPurity, REF.B00);
            pnlN2Purity.Visible = PREF.Get().SetShowInnerPurity;
            checkInnerPurity.Checked = PREF.Get().SetShowInnerPurity && ispurity;


            closeTimer = new Timer();
            closeTimer.Interval = 300;
            closeTimer.Enabled = false;
            closeTimer.Tick += delegate
            {
                if (closeCount == 9 || main._plcPort.IsEmptyWriteCommands())
                {
                    closeTimer.Enabled = false;
                    this.Cursor = System.Windows.Forms.Cursors.Default;
                    btnOk.ForeColor = Color.Black;
                    btnOk.Text = Langs.BUTTON_OK;
                    btnOk.Click += uiBtnApply_Click;
                }
                else
                {
                    closeCount++;
                }
            };

            // 260307 jdh 전시회
            InitializeFlowRatePpmMonitoring();
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool ret = base.ProcessCmdKey(ref msg, keyData);
            if (!ret)
            {
                if (keyData == (Keys.Enter))
                {
                    Apply();
                    return true;
                }
                if (keyData == (Keys.Escape))
                {
                    this.Close();
                    this.Dispose();
                    return true;
                }
                else if (keyData == (Keys.F1))
                {
                    Main.ShowDialog_Help(4);
                }
            }
            return ret;
        }

        private void OperateDialog_Shown(object sender, EventArgs e)
        {
            this.Text = Langs.OPERATE;
            label_Operate_Heater.Text = Langs.OPERATE_DIALOG_HEATER;
            groupBox5.Text = Langs.TOP;
            groupBox6.Text = Langs.BOTTOM;
            label_Operate_InputZoneHeater.Text = Langs.OPERATE_DIALOG_HEATER;
            uiChkEntryHeater.Text = PREF.Get().SetZoneFrontName;
            label_Operate_CoolingZone.Text = Langs.OVEN_SETTING_DIALOG_TAB_TEMP_SETTING_COOL_ZONE;
            label_Operate_PSA.Text = Langs.OVEN_SETTING_DIALOG_TAB_PSA;
            checkbox_Operate_PSA_PSAUse.Text = Langs.USE;
            label_Operate_BlowerFanInfo.Text = Langs.OPERATE_DIALOG_BLOWERFAN_INFO;
            label_Operate_ConveyorInfo.Text = Langs.OPERATE_DIALOG_CONVEYOR_INFO;
            label_Operate_OvenInfo.Text = Langs.OVEN_SETTING_DIALOG_TAB_N2ANDAIR_N2SUPPLY;
            label1.Text = Langs.OPERATE_INTERNAL_PURITY;
            checkInnerPurity.Text = Langs.OPERATE_INTERNAL_PURITY;

            btnOk.Text = Langs.BUTTON_OK;
            btnCancel.Text = Langs.BUTTON_CANCEL;

            ExitZone_ChangeLanguage();
        }

        private void uiChkHeaters_Initialize(int zon1, int zon2)
        {
            if (zoneNum > 0)
            {
                uiChkHeaters = new CheckBox[zoneNum];

                int panelWidth = topPanel.Width;
                int xoffset = 5;
                int pieceWidth = (panelWidth / (zoneNum / 2)) - xoffset;

                if (!PREF.Get().SetDirectionLeftToRight)
                {
                    for (int i = 0; i < zoneNum - 1; i++)
                    {
                        if (i % 2 != 0)
                        {
                            xoffset += pieceWidth + 5;
                        }
                    }
                }

                Font f = new System.Drawing.Font("맑은 고딕", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));

                for (int i = 0; i < zoneNum; i++)
                {
                    bool top = i % 2 == 0;
                    int index = main.GetIdx_ZoneAdr(PREF.Get().SetTopTempControlModel ? i / 2 : i);

                    uiChkHeaters[i] = new CheckBox();
                    uiChkHeaters[i].CheckedChanged += new EventHandler(uiChkHeaters_CheckedChanged);
                    uiChkHeaters[i].Click += uiChkHeaters_Click;
                    uiChkHeaters[i].Checked = index <= 15 ?
                        (zon1 & Main.TEMPS_INDEX_VALUES[index]) == Main.TEMPS_INDEX_VALUES[index] :
                        (zon2 & Main.TEMPS_INDEX_VALUES[index]) == Main.TEMPS_INDEX_VALUES[index];
                    uiChkHeaters[i].Enabled = !(PREF.Get().SetTopTempControlModel && !top);
                    uiChkHeaters[i].Size = new Size(pieceWidth + 3, topPanel.Height);
                    uiChkHeaters[i].Location = new Point(xoffset, 0);
                    //zoneCheck[i].Font = f;

                    if (top)
                    {
                        uiChkHeaters[i].Text = ((i / 2) + 1).ToString() + PREF.Get().SetZoneTopName;
                        topPanel.Controls.Add(uiChkHeaters[i]);
                    }
                    else
                    {
                        uiChkHeaters[i].Text = ((i / 2) + 1).ToString() + PREF.Get().SetZoneBotName;
                        botPanel.Controls.Add(uiChkHeaters[i]);
                        if (PREF.Get().SetDirectionLeftToRight)
                        {
                            xoffset += pieceWidth + 5;
                        }
                        else
                        {
                            xoffset -= (pieceWidth + 5);
                        }
                    }
                }
            }
        }

        private void uiChkCoolers_Initialize(int zon1, int zon2)
        {
            bool useCoolPanel = PREF.Get().SetCoolZoneUse && PREF.Get().SetCoolNo > 0;
            if (useCoolPanel)
            {
                int coolNum = PREF.Get().SetCoolNo;

                uiChkCoolers = new CheckBox[coolNum];

                int panelWidth = coolPanel.Width;
                int xoffset = 5;
                int pieceWidth = (panelWidth / coolNum) - xoffset;

                Font f = new System.Drawing.Font("맑은 고딕", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));

                int totalIndex = (PREF.Get().SetTopTempControlModel ? zoneNum / 2 : zoneNum) + (PREF.Get().SetFrontZoneUse ? 1 : 0);

                if (PREF.Get().Options_OnlyUse1stCoolZone)
                {
                    int index = main.GetIdx_ZoneAdr(totalIndex);
                    uiChkCoolers[0] = new CheckBox();
                    uiChkCoolers[0].Text = 1 + PREF.Get().SetZoneCoolName;
                    uiChkCoolers[0].CheckedChanged += new EventHandler(uiChkHeaters_CheckedChanged);
                    uiChkCoolers[0].Checked = index <= 15 ? (zon1 & Main.TEMPS_INDEX_VALUES[index]) == Main.TEMPS_INDEX_VALUES[index] :
                            (zon2 & Main.TEMPS_INDEX_VALUES[index]) == Main.TEMPS_INDEX_VALUES[index];
                    uiChkCoolers[0].Size = new Size(pieceWidth + 3, topPanel.Height);
                    uiChkCoolers[0].Location = new Point(xoffset, 0);
                    xoffset += pieceWidth + 5;

                    coolPanel.Controls.Add(uiChkCoolers[0]);
                }
                else
                {
                    for (int i = 0; i < coolNum; i++)
                    {
                        int index = main.GetIdx_ZoneAdr(i + totalIndex);
                        uiChkCoolers[i] = new CheckBox();
                        uiChkCoolers[i].Text = (i + 1) + PREF.Get().SetZoneCoolName;
                        uiChkCoolers[i].CheckedChanged += new EventHandler(uiChkHeaters_CheckedChanged);
                        uiChkCoolers[i].Checked = index <= 15 ? (zon1 & Main.TEMPS_INDEX_VALUES[index]) == Main.TEMPS_INDEX_VALUES[index] :
                                (zon2 & Main.TEMPS_INDEX_VALUES[index]) == Main.TEMPS_INDEX_VALUES[index];
                        uiChkCoolers[i].Size = new Size(pieceWidth + 3, topPanel.Height);
                        uiChkCoolers[i].Location = new Point(xoffset, 0);
                        xoffset += pieceWidth + 5;

                        coolPanel.Controls.Add(uiChkCoolers[i]);
                    }
                }
            }
        }

        private void uiChkInverters_Initialize()
        {
            if (Main.BMS_NAMES != null && Main.BMS_NAMES.Length > 0)
            {
                uiChkInverters = new CheckBox[Main.BMS_NAMES.Length];

                int panelWidth = blowerFanPanel.Width;
                int xoffset = 5;
                int pieceWidth = (panelWidth / Main.BMS_NAMES.Length) - xoffset;
                for (int i = 0; i < Main.BMS_NAMES.Length; i++)
                {
                    uiChkInverters[i] = new CheckBox();
                    uiChkInverters[i].CheckedChanged += uiChkInverters_CheckedChanged;
                    uiChkInverters[i].Text = Main.BMS_NAMES[i];
                    uiChkInverters[i].Checked = REF.IsOn(OperateValue, REF.BLOWER_VALUES[i]);
                    uiChkInverters[i].Size = new Size(pieceWidth, blowerFanPanel.Height);
                    uiChkInverters[i].Location = new Point(xoffset, 0);

                    blowerFanPanel.Controls.Add(uiChkInverters[i]);

                    xoffset += pieceWidth + 5;
                }
            }
        }

        private void uiChkConveyors_Initialize()
        {
            if (Main.CVS_NAMES != null && Main.CVS_NAMES.Length > 0)
            {
                conveyerCheck = new CheckBox[Main.CVS_NAMES.Length];

                int panelWidth = conveyerFanPanel.Width;
                int xoffset = 5;
                int pieceWidth = (panelWidth / Main.CVS_NAMES.Length) - xoffset;
                for (int i = 0; i < Main.CVS_NAMES.Length; i++)
                {
                    conveyerCheck[i] = new CheckBox();
                    //conveyerCheck[i].CheckedChanged += new EventHandler(CheckBox_CheckedChanged);
                    conveyerCheck[i].Checked = REF.IsOn(OperateValue, REF.CONVEYOR_SPEED_VALUES[i]);
                    conveyerCheck[i].Text = Main.CVS_NAMES[i];
                    conveyerCheck[i].Size = new Size(pieceWidth, conveyerFanPanel.Height);
                    conveyerCheck[i].Location = new Point(xoffset, 0);

                    conveyerFanPanel.Controls.Add(conveyerCheck[i]);

                    xoffset += pieceWidth + 5;
                }
            }
        }

        private void uiChkHeaters_Click(object sender, EventArgs e)
        {
            if (!IsBlowerMotorChecked())
            {
                MessageBox.Show(Langs.MESSAGE_OPERATOR_01, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                for (var i = 0; i < uiChkHeaters?.Length; i++)
                {
                    uiChkHeaters[i].Checked = false;
                }
                uiChkEntryHeater.Checked = false;
                for (var i = 0; i < uiChkCoolers?.Length; i++)
                {
                    uiChkCoolers[i].Checked = false;
                }
            }
        }

        private void uiChkHeaters_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox check = sender as CheckBox;
            //check.BackColor = check.Checked ? Color.LightGreen : System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            if (PREF.Get().SetTopTempControlModel && uiChkHeaters != null)
            {
                for (int i = 0; i < uiChkHeaters.Length; i++)
                {
                    if (i % 2 == 0 && uiChkHeaters[i] != null && uiChkHeaters[i].Equals(check))
                    {
                        if (uiChkHeaters[i + 1] != null)
                        {
                            uiChkHeaters[i + 1].Checked = check.Checked;
                        }
                        break;
                    }
                }
            }
        }

        private void uiChkInverters_CheckedChanged(object sender, EventArgs e)
        {
            var chk = sender as CheckBox;
            if (!chk.Checked)
            {
                MessageBox.Show(Langs.MESSAGE_OPERATOR_02, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                for (var i = 0; i < uiChkHeaters?.Length; i++)
                {
                    uiChkHeaters[i].Checked = false;
                }
                uiChkEntryHeater.Checked = false;
                for (var i = 0; i < uiChkCoolers?.Length; i++)
                {
                    uiChkCoolers[i].Checked = false;
                }
                ChkExitZone.Checked = false;
            }
        }

        private void uiBtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }

        private void uiBtnApply_Click(object sender, EventArgs e)
        {
            Apply();
        }

        private void Apply()
        {
            int d1005 = main.D1005N2InnerPurity;

            if (checkInnerPurity.Checked && PREF.Get().SetShowInnerPurity)
            {
                d1005 = REF.SetOn(d1005, REF.B00);
            }
            else
            {
                d1005 = REF.SetOff(d1005, REF.B00);
            }

            var plc = new Dictionary<DM, string>();


            if (pnlPSA.Visible && main.IsPSAUsed())
            {
                int d35 = main._d35;
                if (checkbox_Operate_PSA_PSAUse.Checked)
                {
                    d35 = REF.SetOn(d35, REF.B11);
                }
                else
                {
                    d35 = REF.SetOff(d35, REF.B11);
                }

                plc.Add(DM.D36PowerSwitches, GetD36Hex());
                plc.Add(DM.D35_SWITCH, d35.ToHex());
                //plc.Add(DM.D239_SV_PSAFlowValveVoltage, main.GetD239_PsaFlowValveVoltage(ChkN2In.Checked));
                plc.Add(DM.D1005_PV_N2InnerPurity, d1005.ToHex());
            }
            else
            {
                plc.Add(DM.D36PowerSwitches, GetD36Hex());
                //plc.Add(DM.D239_SV_PSAFlowValveVoltage, main.GetD239_PsaFlowValveVoltage(ChkN2In.Checked));
                plc.Add(DM.D1005_PV_N2InnerPurity, d1005.ToHex());
            }


            // 260317 jdh 전시회
            // Scale 4000
            // 즉 10L/min 세팅시 -> 400 Setting
            // N2 공급이 안될경우 0으로 세팅됨
            /* if (chkN2In.Checked)
             {
                 if (chkFrontZoneFlowRate.Checked) { plc.Add(DM.D3610_FrontZoneFlowRateSv, (txtFrontZoneFlowRateSv.Value * 40).ToHex()); }
                 if (chkExitZoneFlowRate.Checked) { plc.Add(DM.D3611_ExitZoneFlowRateSv, (txtExitZoneFlowRateSv.Value * 40).ToHex()); }
             }

             int d3620 = PV.Get.O2AnalyzerSolValveState;
             if (chkO2AnalyzerFrontZone.Checked) { d3620 = d3620.SetBit(0); }
             else { d3620 = d3620.ResetBit(0); }
             if (chkO2AnalyzerExitZone.Checked) { d3620 = d3620.SetBit(1); }
             else { d3620 = d3620.ResetBit(1); }
             if (chkO2AnalyzerReflow.Checked) { d3620 = d3620.SetBit(2); }
             else { d3620 = d3620.ResetBit(2); }
             if (chkO2AnalyzerSupply.Checked) { d3620 = d3620.SetBit(3); }
             else { d3620 = d3620.ResetBit(3); }
             plc.Add(DM.D3620_O2AnalyzerSolValveState, d3620.ToHex());*/
            // 261020 lkb TRN N2 발란스 적용
            // 기존 Eco 모드에서만 부분운전 유량 및 산소분석기 설정값 PLC 전송
            // 신규 N2 Balance 모드에서는 N2BalanceOperationForm에서 별도 제어
            if (PREF2.Get.AutoN2Concentration && !PREF2.Get.UseN2BalanceMode && !PREF.Get().SetAirMode)
            {
                // 260317 jdh 전시회
                // Scale 4000 : 10 L/min -> PLC Raw 400
                if (chkN2In.Checked)
                {
                    if (chkFrontZoneFlowRate.Checked)
                    {
                        plc.Add(DM.D3610_FrontZoneFlowRateSv,
                            (txtFrontZoneFlowRateSv.Value * 40).ToHex());
                    }

                    if (chkExitZoneFlowRate.Checked)
                    {
                        plc.Add(DM.D3611_ExitZoneFlowRateSv,
                            (txtExitZoneFlowRateSv.Value * 40).ToHex());
                    }
                }

                int d3620 = PV.Get.O2AnalyzerSolValveState;

                if (chkO2AnalyzerFrontZone.Checked)
                    d3620 = d3620.SetBit(0);
                else
                    d3620 = d3620.ResetBit(0);

                if (chkO2AnalyzerExitZone.Checked)
                    d3620 = d3620.SetBit(1);
                else
                    d3620 = d3620.ResetBit(1);

                if (chkO2AnalyzerReflow.Checked)
                    d3620 = d3620.SetBit(2);
                else
                    d3620 = d3620.ResetBit(2);

                if (chkO2AnalyzerSupply.Checked)
                    d3620 = d3620.SetBit(3);
                else
                    d3620 = d3620.ResetBit(3);

                plc.Add(DM.D3620_O2AnalyzerSolValveState, d3620.ToHex());
            }

            main?._plcPort?.Write(plc);

            Cursor = Cursors.WaitCursor;

            btnOk.Text = Langs.TRANSFERRING_DATA;
            btnOk.ForeColor = Color.Red;
            btnOk.Click -= uiBtnApply_Click;

            closeCount = 0;
            closeTimer.Enabled = true;
        }

        public string GetD36Hex()
        {
            int d36 = 0x0000;
            for (int i = 0; i < uiChkInverters.Length; i++)
            {
                if (uiChkInverters[i].Checked)
                {
                    d36 = d36.SetBit(REF.D36.B00_BMS1_POW_SWITCH + i);// += REF.BLOWER_VALUES[i];
                }
            }
            for (int i = 0; i < conveyerCheck.Length; i++)
            {
                if (conveyerCheck[i].Checked)
                {
                    d36 += REF.CONVEYOR_SPEED_VALUES[i];
                }
            }
            if (chkN2In.Checked)
            {
                d36 = d36.SetBit(REF.D36.B13_AIR_POW_SWITCH);
            }

            var d36Hex = d36.ToHex();

            int heaterPowerOn1 = 0x0000;
            int heaterPowerOn2 = 0x0000;

            for (int i = 0; i < zoneNum; i++)
            {
                if (!PREF.Get().SetTopTempControlModel || (PREF.Get().SetTopTempControlModel && i % 2 == 0))
                {
                    if (uiChkHeaters[i].Checked)
                    {
                        int index = main.GetIdx_ZoneAdr(PREF.Get().SetTopTempControlModel ? i / 2 : i);

                        if (index <= 15)
                        {
                            heaterPowerOn1 += Main.TEMPS_INDEX_VALUES[index];
                        }
                        else
                        {
                            heaterPowerOn2 += Main.TEMPS_INDEX_VALUES[index];
                        }
                    }
                }

            }

            int totalIndex = PREF.Get().SetTopTempControlModel ? zoneNum / 2 : zoneNum;

            if (PREF.Get().SetFrontZoneUse)
            {
                if (uiChkEntryHeater.Checked)
                {
                    int i = main.GetIdx_ZoneAdr(totalIndex);
                    if (i <= 15)
                    {
                        heaterPowerOn1 += Main.TEMPS_INDEX_VALUES[i];
                    }
                    else
                    {
                        heaterPowerOn2 += Main.TEMPS_INDEX_VALUES[i];
                    }
                }
                totalIndex += 1;
            }

            if (PREF.Get().SetCoolZoneUse)
            {
                if (PREF.Get().Options_OnlyUse1stCoolZone)
                {
                    int index = main.GetIdx_ZoneAdr(totalIndex);
                    if (uiChkCoolers[0].Checked)
                    {
                        if (index <= 15)
                        {
                            heaterPowerOn1 += Main.TEMPS_INDEX_VALUES[index];
                        }
                        else
                        {
                            heaterPowerOn2 += Main.TEMPS_INDEX_VALUES[index];
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < uiChkCoolers?.Length; i++)
                    {
                        int index = main.GetIdx_ZoneAdr(totalIndex + i);
                        if (uiChkCoolers[i].Checked)
                        {
                            if (index <= 15)
                            {
                                heaterPowerOn1 += Main.TEMPS_INDEX_VALUES[index];
                            }
                            else
                            {
                                heaterPowerOn2 += Main.TEMPS_INDEX_VALUES[index];
                            }
                        }
                    }
                }
            }

            ExitZone_Apply(ref heaterPowerOn1, ref heaterPowerOn2);

            d36Hex += heaterPowerOn1.ToHex(4);
            d36Hex += heaterPowerOn2.ToHex(4);

            return d36Hex;
        }

        private bool IsBlowerMotorChecked()
        {
            var isChecked = true;
            for (var i = 0; i < uiChkInverters?.Length; i++)
            {
                isChecked &= uiChkInverters[i].Checked;
            }
            return isChecked;
        }

        // 260307 jdh 전시회
        private void ChkN2In_Click(object sender, EventArgs e)
        {
            if (!chkN2In.Checked)
            {
                // Flow Rate
                chkFrontZoneFlowRate.Checked = false;
                chkExitZoneFlowRate.Checked = false;
                txtFrontZoneFlowRateSv.Value = 0.0m;
                txtExitZoneFlowRateSv.Value = 0.0m;

                // O2 Analyzer
                _chkO2AnalyzerFrontZoneChecked = chkO2AnalyzerFrontZone.Checked;
                _chkO2AnalyzerExitZoneChecked = chkO2AnalyzerExitZone.Checked;
                _chkO2AnalyzerReflowChecked = chkO2AnalyzerReflow.Checked;
                _chkO2AnalyzerSupplyChecked = chkO2AnalyzerSupply.Checked;

                chkO2AnalyzerFrontZone.Checked = false;
                chkO2AnalyzerExitZone.Checked = false;
                chkO2AnalyzerReflow.Checked = false;
                chkO2AnalyzerSupply.Checked = false;
            }
            else
            {
                // Flow Rate
                chkFrontZoneFlowRate.Checked = true;
                chkExitZoneFlowRate.Checked = true;
                txtFrontZoneFlowRateSv.Value = Math.Round(PV.Get.FrontZoneFlowRateSv / 40.0m);
                txtExitZoneFlowRateSv.Value = Math.Round(PV.Get.ExitZoneFlowRateSv / 40.0m);

                // O2 Analyzer
                chkO2AnalyzerFrontZone.Checked = _chkO2AnalyzerFrontZoneChecked;
                chkO2AnalyzerExitZone.Checked = _chkO2AnalyzerExitZoneChecked;
                chkO2AnalyzerReflow.Checked = _chkO2AnalyzerReflowChecked;
                chkO2AnalyzerSupply.Checked = _chkO2AnalyzerSupplyChecked;
            }

            UpdateUiFrontExitFlowRateZone(chkN2In.Checked);
        }

        private void chkFrontZoneFlowRate_Click(object sender, EventArgs e)
        {
            if (!chkN2In.Checked)
            {
                chkFrontZoneFlowRate.Checked = false;
                MessageBox.Show(Langs.PleaseSetTheN2Supply);
            }
        }
        private void chkExitZoneFlowRate_Click(object sender, EventArgs e)
        {
            if (!chkN2In.Checked)
            {
                chkExitZoneFlowRate.Checked = false;
                MessageBox.Show(Langs.PleaseSetTheN2Supply);
            }
        }
        private void UpdateUiFrontExitFlowRateZone(bool enabled)
        {
            if (!enabled)
            {
                PanelStateChange(false, pnlFrontZoneFlowRate, pnlFrontZoneFlowRateHeader);
                PanelStateChange(false, pnlExitZoneFlowRate, pnlExitZoneFlowRateHeader);
                PanelStateChange(false, pnlN2Pressure, pnlN2PressureHeader);
            }
            else
            {
                PanelStateChange(true, pnlFrontZoneFlowRate, pnlFrontZoneFlowRateHeader);
                PanelStateChange(true, pnlExitZoneFlowRate, pnlExitZoneFlowRateHeader);
                PanelStateChange(true, pnlN2Pressure, pnlN2PressureHeader);
            }
        }

        private void Main_N2PressureChanged(object s, int val)
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { Main_N2PressureChanged(s, val); }));
                    return;
                }

                PLC.Get[(int)DM.D3605_N2Pressure] = val;
                string tempN2Pressure = Math.Round(val / 10.0f).ToString();
                lblN2Pressure.Text = tempN2Pressure;
                O2Analyzer.UpdateRealTimeLogRow(n2Pressure: tempN2Pressure);

            }
            catch (Exception) { }
        }
        private void Main_FlowRatePvChanged(object s, bool isFront, int val)
        {
            if (IsDisposed) { return; }
            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { Main_FlowRatePvChanged(s, isFront, val); }));
                    return;
                }

                if (isFront)
                {
                    PLC.Get[(int)DM.D3615_FrontZoneFlowRatePv] = val;
                    lblFrontZoneFlowRatePv.Text = Math.Round(val / 40.0f).ToString();
                }
                else
                {
                    PLC.Get[(int)DM.D3616_ExitZoneFlowRatePv] = val;
                    lblExitZoneFlowRatePv.Text = Math.Round(val / 40.0f).ToString();
                }
            }
            catch (Exception) { }
        }
        private void Main_O2AnalyzerSolValveStateChanged(object s, int val)
        {
            if (IsDisposed) { return; }
            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { Main_O2AnalyzerSolValveStateChanged(s, val); }));
                    return;
                }

                PLC.Get[(int)DM.D3620_O2AnalyzerSolValveState] = val;

                int o2AnalyzerSolValveState = PV.Get.O2AnalyzerSolValveState;
                UpdateUiO2AnalyzerSolValve(o2AnalyzerSolValveState);
            }
            catch (Exception) { }
        }

        public void InitializeFlowRatePpmMonitoring()
        {
            /*pnlN2FlowRate.Visible = PREF2.Get.AutoN2Concentration;
            pnlPpmMonitoring.Visible = PREF2.Get.AutoN2Concentration;

            if (PREF.Get().SetAirMode || !PREF2.Get.AutoN2Concentration)*/
            // 261020 lkb TRN N2 발란스 적용
            // 기존 Eco 모드에서만 부분운전의 유량 및 산소분석기 UI 표시
            bool useManualO2Analyzer =
                PREF2.Get.AutoN2Concentration &&
                !PREF2.Get.UseN2BalanceMode &&
                !PREF.Get().SetAirMode;

            pnlN2FlowRate.Visible = useManualO2Analyzer;
            pnlPpmMonitoring.Visible = useManualO2Analyzer;

            if (!useManualO2Analyzer)
            {
                int offset = 230;
                this.Height = this.Height - offset;
                btnOk.Location = new Point(btnOk.Location.X, btnOk.Location.Y - offset);
                btnCancel.Location = new Point(btnCancel.Location.X, btnCancel.Location.Y - offset);
                pnlManual.Height = pnlManual.Height - offset;
                return;
            }

            UpdateUiFrontExitFlowRateZone(chkN2In.Checked);

            //260318 jdh 소수점 추가, 로딩시 O2값 갱신되게 수정
            //26.03.19 lkb 로그기록 변수 추가
            string _frontFlowRateSV = Math.Round(PV.Get.FrontZoneFlowRateSv / 40.0m).ToString();
            string _exitFlowRateSV = Math.Round(PV.Get.ExitZoneFlowRateSv / 40.0m).ToString();
            string _N2pressure = PV.Get.N2Pressure.ToString();
            string _frontFlowRatePV = Math.Round(PV.Get.FrontZoneFlowRatePv / 40.0f).ToString();
            string _exitFlowRatePV = Math.Round(PV.Get.FrontZoneFlowRatePv / 40.0f).ToString();

            string _O2FrontPpmPV = "0";
            string _O2ExitPpmPV = "0";
            string _O2FReflowPpmPV = "0";
            string _O2FSupplyPpmPV = "0";


            txtFrontZoneFlowRateSv.Value = Math.Round(PV.Get.FrontZoneFlowRateSv / 40.0m);
            if (txtFrontZoneFlowRateSv.Value > 0) { chkFrontZoneFlowRate.Checked = true; }
            txtExitZoneFlowRateSv.Value = Math.Round(PV.Get.ExitZoneFlowRateSv / 40.0m);
            if (txtExitZoneFlowRateSv.Value > 0) { chkExitZoneFlowRate.Checked = true; }
            lblN2Pressure.Text = _N2pressure;
            lblFrontZoneFlowRatePv.Text = _frontFlowRatePV;
            lblExitZoneFlowRatePv.Text = _exitFlowRatePV;


            if (_o2Analyzer != null)
            {
                string _tempO2Ppm = ConvertO2AnalyzerO2Concentration(_o2Analyzer.O2Concentration);
                string _tempO2Unuit = ConvertO2AnalyzerO2ConcentrationUnit(_o2Analyzer.O2Concentration);

                if (PV.Get.O2AnalyzerSolValveState.IsBitOn(0))
                {
                    lblO2AnalyzerFrontZone.Text = _tempO2Ppm;
                    lblO2AnalyzerFrontZoneUnit.Text = _tempO2Unuit;
                    _O2FrontPpmPV = _o2Analyzer.O2Concentration.ToString(); 
                }
                else if (PV.Get.O2AnalyzerSolValveState.IsBitOn(1))
                {
                    lblO2AnalyzerExitZone.Text = _tempO2Ppm;
                    lblO2AnalyzerExitZoneUnit.Text = _tempO2Unuit;
                    _O2ExitPpmPV = _o2Analyzer.O2Concentration.ToString();
                }
                else if (PV.Get.O2AnalyzerSolValveState.IsBitOn(2))
                {
                    lblO2AnalyzerReflow.Text = _tempO2Ppm;
                    lblO2AnalyzerReflowUnit.Text = _tempO2Unuit;
                    _O2FReflowPpmPV = _o2Analyzer.O2Concentration.ToString();
                }
                else if (PV.Get.O2AnalyzerSolValveState.IsBitOn(3))
                {
                    lblO2AnalyzerSupply.Text = _tempO2Ppm;
                    lblO2AnalyzerSupplyUnit.Text = _tempO2Unuit;
                    _O2FSupplyPpmPV = _o2Analyzer.O2Concentration.ToString();
                }
            }

            O2Analyzer.UpdateRealTimeLogRow(fortPpmPv : _O2FrontPpmPV, exitPpmPv : _O2ExitPpmPV, reflowPpmPv : _O2FReflowPpmPV, supplyPpmPv : _O2FSupplyPpmPV);

            lblN2FlowRate.Text = Langs.N2FlowRate;
            lblO2Analyzer.Text = Langs.O2Analyzer;
            chkO2AnalyzerFrontZone.Text = Langs.FrontCurtainZone;
            chkO2AnalyzerExitZone.Text = Langs.ExitCurtainZone;
            chkO2AnalyzerReflow.Text = Langs.O2AnalyzerReflow;
            chkO2AnalyzerSupply.Text = Langs.O2AnalyzerSupply;
            chkFrontZoneFlowRate.Text = Langs.FrontCurtainZone;
            chkExitZoneFlowRate.Text = Langs.ExitCurtainZone;
            lblN2PressureHeader.Text = Langs.N2Pressure;

            int o2AnalyzerSolValveState = PV.Get.O2AnalyzerSolValveState;
            chkO2AnalyzerFrontZone.Checked = o2AnalyzerSolValveState.IsBitOn(0);
            chkO2AnalyzerExitZone.Checked = o2AnalyzerSolValveState.IsBitOn(1);
            chkO2AnalyzerReflow.Checked = o2AnalyzerSolValveState.IsBitOn(2);
            chkO2AnalyzerSupply.Checked = o2AnalyzerSolValveState.IsBitOn(3);

            UpdateUiO2AnalyzerSolValve(o2AnalyzerSolValveState);
        }

        private void chkPpmMonitoringFrontZone_Click(object sender, EventArgs e)
        {
            if (!chkN2In.Checked)
            {
                chkO2AnalyzerFrontZone.Checked = false;
                MessageBox.Show(Langs.PleaseSetTheN2Supply);
            }

            if (chkO2AnalyzerFrontZone.Checked)
            {
                chkO2AnalyzerExitZone.Checked = false;
                chkO2AnalyzerReflow.Checked = false;
                chkO2AnalyzerSupply.Checked = false;
            }
        }
        private void chkPpmMonitoringExitZone_Click(object sender, EventArgs e)
        {
            if (!chkN2In.Checked)
            {
                chkO2AnalyzerExitZone.Checked = false;
                MessageBox.Show(Langs.PleaseSetTheN2Supply);
            }

            if (chkO2AnalyzerExitZone.Checked)
            {
                chkO2AnalyzerFrontZone.Checked = false;
                chkO2AnalyzerReflow.Checked = false;
                chkO2AnalyzerSupply.Checked = false;
            }
        }
        private void chkPpmMonitoringReflow_Click(object sender, EventArgs e)
        {
            if (!chkN2In.Checked)
            {
                chkO2AnalyzerReflow.Checked = false;
                MessageBox.Show(Langs.PleaseSetTheN2Supply);
            }

            if (chkO2AnalyzerReflow.Checked)
            {
                chkO2AnalyzerFrontZone.Checked = false;
                chkO2AnalyzerExitZone.Checked = false;
                chkO2AnalyzerSupply.Checked = false;
            }
        }
        private void chkPpmMonitoringSupply_Click(object sender, EventArgs e)
        {
            if (!chkN2In.Checked)
            {
                chkO2AnalyzerSupply.Checked = false;
                MessageBox.Show(Langs.PleaseSetTheN2Supply);
            }

            if (chkO2AnalyzerSupply.Checked)
            {
                chkO2AnalyzerFrontZone.Checked = false;
                chkO2AnalyzerExitZone.Checked = false;
                chkO2AnalyzerReflow.Checked = false;
            }
        }

        private void ManualOperationForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            
        }
        private void UpdateUiO2AnalyzerSolValve(int o2AnalyzerSolValveState)
        {
            if (o2AnalyzerSolValveState.IsBitOn(0)) { PanelStateChange(true, pnlO2AnalyzerFrontZone, pnlO2AnalyzerFrontZoneHeader); }
            else { PanelStateChange(false, pnlO2AnalyzerFrontZone, pnlO2AnalyzerFrontZoneHeader); }
            if (o2AnalyzerSolValveState.IsBitOn(1)) { PanelStateChange(true, pnlO2AnalyzerExitZone, pnlO2AnalyzerExitZoneHeader); }
            else { PanelStateChange(false, pnlO2AnalyzerExitZone, pnlO2AnalyzerExitZoneHeader); }
            if (o2AnalyzerSolValveState.IsBitOn(2)) { PanelStateChange(true, pnlO2AnalyzerReflow, pnlO2AnalyzerReflowHeader); }
            else { PanelStateChange(false, pnlO2AnalyzerReflow, pnlO2AnalyzerReflowHeader); }
            if (o2AnalyzerSolValveState.IsBitOn(3)) { PanelStateChange(true, pnlO2AnalyzerSupply, pnlO2AnalyzerSupplyHeader); }
            else { PanelStateChange(false, pnlO2AnalyzerSupply, pnlO2AnalyzerSupplyHeader); }
        }
        private void PanelStateChange(bool state, CustomPanel pnl, CustomPanel pnlHeader)
        {
            if (state)
            {
                pnl.BorderColor = Color.Green;
                pnlHeader.BackColor = Color.LimeGreen;
                pnlHeader.BackColor2 = Color.LightGreen;
                pnlHeader.BorderColor = Color.Green;
            }
            else
            {
                pnl.BorderColor = Color.Gray;
                pnlHeader.BackColor = Color.Gray;
                pnlHeader.BackColor2 = Color.LightGray;
                pnlHeader.BorderColor = Color.Gray;
            }
            pnl.Refresh();
            pnlHeader.Refresh();
        }

        private void _o2Analyzer_O2AnalyzerDataReceived(object sender, O2AnalyzerData e)
        {
            if (e.Register == O2Analyzer.REGISTER_O2CONCENTRATION)
            {
                UpdateUiO2AnalyzerData(e.Value);
            }
        }
        private void UpdateUiO2AnalyzerData(float data)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => { UpdateUiO2AnalyzerData(data); }));
                return;
            }

            string _O2Value = ConvertO2AnalyzerO2Concentration(data);
            string _O2Unit = ConvertO2AnalyzerO2ConcentrationUnit(data);
            // pv 로그 데이터로우에 추가
            if (PV.Get.O2AnalyzerSolValveState.IsBitOn(0))
            {
                lblO2AnalyzerFrontZone.Text = _O2Value;
                lblO2AnalyzerFrontZoneUnit.Text = _O2Unit;
                //O2Analyzer.UpdateRealTimeLogRow(fortPpmPv: data.ToString());
            }
            else if (PV.Get.O2AnalyzerSolValveState.IsBitOn(1))
            {
                lblO2AnalyzerExitZone.Text = _O2Value;
                lblO2AnalyzerExitZoneUnit.Text = _O2Unit;
                //O2Analyzer.UpdateRealTimeLogRow(exitPpmPv: data.ToString());
            }
            else if (PV.Get.O2AnalyzerSolValveState.IsBitOn(2))
            {
                lblO2AnalyzerReflow.Text = _O2Value;
                lblO2AnalyzerReflowUnit.Text = _O2Unit;
                //O2Analyzer.UpdateRealTimeLogRow(reflowPpmPv: data.ToString());
            }
            else if (PV.Get.O2AnalyzerSolValveState.IsBitOn(3))
            {
                lblO2AnalyzerSupply.Text = _O2Value;
                lblO2AnalyzerSupplyUnit.Text = _O2Unit;
                //O2Analyzer.UpdateRealTimeLogRow(supplyPpmPv: data.ToString());
            }

        }
        private string ConvertO2AnalyzerO2Concentration(float value)
        {
            if (value >= 10000)
            {
                value = (float)Math.Round(value / 10000, 2);
                return $"{value:0.00}";
            }
            else
            {
                value = (float)Math.Round(value);
                return $"{value}";
            }
        }
        private string ConvertO2AnalyzerO2ConcentrationUnit(float value)
        {
            if (value >= 10000)
            {
                return "%";
            }
            else
            {
                value = (float)Math.Round(value);
                return $"ppm";
            }
        }
    }
}
