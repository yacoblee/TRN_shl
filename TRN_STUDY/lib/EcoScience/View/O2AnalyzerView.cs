using EcoScience.Data;
using EcoScience.Languages;
using EcoScience.Model;
using NamkangControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TsmReference;
using TsmReference.UI;

namespace EcoScience.View
{
    public partial class O2AnalyzerView : Form
    {
        private O2Analyzer _o2Analyzer;

        public O2AnalyzerView(O2Analyzer o2Analyzer)
        {
            InitializeComponent();

            _o2Analyzer = o2Analyzer;
            _o2Analyzer.O2AnalyzerConnectStateChanged += _o2Analyzer_O2AnalyzerConnectStateChanged;
            _o2Analyzer.O2AnalyzerAlarmOccurred += _o2Analyzer_O2AnalyzerAlarmOccurred;
            _o2Analyzer.O2AnalyzerDataReceived += _o2Analyzer_O2AnalyzerDataReceived;
            InitializeLanguages(_o2Analyzer);
            InitializeUi();
        }

        private void O2AnalyzerView_FormClosing(object sender, FormClosingEventArgs e)
        {
            _o2Analyzer.O2AnalyzerConnectStateChanged -= _o2Analyzer_O2AnalyzerConnectStateChanged;
            _o2Analyzer.O2AnalyzerAlarmOccurred -= _o2Analyzer_O2AnalyzerAlarmOccurred;
            _o2Analyzer.O2AnalyzerDataReceived -= _o2Analyzer_O2AnalyzerDataReceived;
        }
        private void stmSetting_Click(object sender, EventArgs e)
        {
            O2AnalyzerSettingView o2AnalyzerSettingView = new O2AnalyzerSettingView(_o2Analyzer);
            o2AnalyzerSettingView.Show();
        }
        private void stmLog_Click(object sender, EventArgs e)
        {
            var dlg = new LogViewer() { Culture = Langs.Culture };
            dlg.UpdatePath(_o2Analyzer.LogFilePath, true);
            dlg.Show(this);
        }
        private void O2AnalyzerView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { this.Close(); }
        }


        private void InitializeLanguages(O2Analyzer o2Analyzer)
        {
            if (Langs.Culture != _o2Analyzer.Culture) { Langs.Culture = _o2Analyzer.Culture; }

            lblO2AnalyzerFrontZone.Text = Langs.FrontCurtainZone;
            lblO2AnalyzerExitZone.Text = Langs.ExitCurtainZone;
            lblO2AnalyzerReflow.Text = Langs.O2AnalyzerReflow;
            lblO2AnalyzerSupply.Text = Langs.O2AnalyzerSupply;

            lblO2AnalyzerStatus.Text = Langs.O2AnalyzerStatus;
            lblAlarmStatus.Text = Langs.AlarmStatus;
            stmSetting.Text = Langs.Settings;
            stmLog.Text = Langs.Log;
            lblSensorVoltage.Text = Langs.SensorVoltage;
            lblO2Concentration.Text = Langs.O2Concentration;
        }
        private void InitializeUi()
        {
            UpdateUiO2AnalyzerSolValve(_o2Analyzer.O2AnalyzerSolValveState);
            UpdateUiAlarm(_o2Analyzer.AlarmMessage);
            UpdateUiConnect();
            UpdateUiData(O2Analyzer.REGISTER_SENSOR_VOLTAGE, _o2Analyzer.SensorVoltage);
            UpdateUiData(O2Analyzer.REGISTER_O2CONCENTRATION, _o2Analyzer.O2Concentration);
        }


        private void _o2Analyzer_O2AnalyzerConnectStateChanged(object sender, EventArgs e)
        {
            UpdateUiConnect();
        }
        private void _o2Analyzer_O2AnalyzerAlarmOccurred(object sender, string alarm)
        {
            UpdateUiAlarm(alarm);
        }
        private void _o2Analyzer_O2AnalyzerDataReceived(object sender, O2AnalyzerData e)
        {
            UpdateUiData(e.Register, e.Value);
        }
        private void UpdateUiO2AnalyzerSolValve(int o2AnalyzerSolValveState)
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { UpdateUiO2AnalyzerSolValve(o2AnalyzerSolValveState); }));
                    return;
                }

                if (o2AnalyzerSolValveState.IsBitOn(0)) { PanelHeaderStateChange(true, pnlO2AnalyzerFrontZoneHeader); }
                else { PanelHeaderStateChange(false, pnlO2AnalyzerFrontZoneHeader); }
                if (o2AnalyzerSolValveState.IsBitOn(1)) { PanelHeaderStateChange(true, pnlO2AnalyzerExitZoneHeader); }
                else { PanelHeaderStateChange(false, pnlO2AnalyzerExitZoneHeader); }
                if (o2AnalyzerSolValveState.IsBitOn(2)) { PanelHeaderStateChange(true, pnlO2AnalyzerReflowHeader); }
                else { PanelHeaderStateChange(false, pnlO2AnalyzerReflowHeader); }
                if (o2AnalyzerSolValveState.IsBitOn(3)) { PanelHeaderStateChange(true, pnlO2AnalyzerSupplyHeader); }
                else { PanelHeaderStateChange(false, pnlO2AnalyzerSupplyHeader); }
            }
            catch (Exception) { }
        }
        private void UpdateUiConnect()
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { UpdateUiConnect(); }));
                    return;
                }

                if (_o2Analyzer.IsConnected)
                {
                    lblO2AnalyzerStatusValue.Text = "Connected";
                    PanelStateChange(true, pnlO2AnalyzerStatus, pnlO2AnalyzerStatusHeader);
                    PanelStateChange(true, pnlSensorVoltage, pnlSensorVoltageHeader);
                    PanelStateChange(true, pnlO2Concentration, pnlO2ConcentrationHeader);
                }
                else
                {
                    lblO2AnalyzerStatusValue.Text = "Disconnected";
                    PanelStateChange(false, pnlO2AnalyzerStatus, pnlO2AnalyzerStatusHeader);
                    PanelStateChange(false, pnlSensorVoltage, pnlSensorVoltageHeader);
                    PanelStateChange(false, pnlO2Concentration, pnlO2ConcentrationHeader);
                }
                if (!_o2Analyzer.IsAlarm)
                {
                    UpdateUiAlarm("");
                }
            }
            catch (Exception) { }
        }
        private void UpdateUiAlarm(string alarm)
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { UpdateUiAlarm(alarm); }));
                    return;
                }

                if (_o2Analyzer.IsAlarm)
                {
                    lblAlarmStatusValue.Text = alarm;
                    PanelAlarmStateChange(true, pnlO2AnalyzerAlarm, pnlO2AnalyzerAlarmHeader);
                }
                else
                {
                    lblAlarmStatusValue.Text = "";
                    if (_o2Analyzer.IsConnected)
                    {
                        PanelStateChange(true, pnlO2AnalyzerAlarm, pnlO2AnalyzerAlarmHeader);
                    }
                    else
                    {
                        PanelStateChange(false, pnlO2AnalyzerAlarm, pnlO2AnalyzerAlarmHeader);
                    }
                }
            }
            catch (Exception) { }
        }
        private void UpdateUiData(byte register, float data)
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { UpdateUiData(register, data); }));
                    return;
                }

                switch (register)
                {
                    case O2Analyzer.REGISTER_O2CONCENTRATION:
                        lblO2ConcentrationValue.Text = ConvertO2AnalyzerO2Concentration(data);
                        break;
                    case O2Analyzer.REGISTER_SENSOR_VOLTAGE:
                        lblSensorVoltageValue.Text = ConvertO2AnalyzerSensorVoltage(data);
                        break;
                }
            }
            catch (Exception) { }
        }
        private string ConvertO2AnalyzerO2Concentration(float value)
        {
            if (value >= 10000)
            {
                value = (float)Math.Round(value / 10000, 2);
                return $"{value:0.00} %";
            }
            else
            {
                value = (float)Math.Round(value);
                return $"{value} ppm";
            }
        }
        private string ConvertO2AnalyzerSensorVoltage(float value)
        {
            if (value > 0)
            {
                value = (float)Math.Round(value / 1000, 2);
                return $"{value:0.00} mV";
            }
            else
            {
                value = (float)Math.Round(value);
                return $"{value} mV";
            }
        }
        private void PanelStateChange(bool state, CustomPanel pnl, CustomPanel pnlHeader)
        {
            if (state) { pnl.BorderColor = Color.Green; }
            else { pnl.BorderColor = Color.Gray; }
            PanelHeaderStateChange(state, pnlHeader);
            pnl.Refresh();
            pnlHeader.Refresh();
        }
        private void PanelHeaderStateChange(bool state, CustomPanel pnlHeader)
        {
            if (state)
            {
                pnlHeader.BackColor = Color.LimeGreen;
                pnlHeader.BackColor2 = Color.LightGreen;
                pnlHeader.BorderColor = Color.Green;
            }
            else
            {
                pnlHeader.BackColor = Color.Gray;
                pnlHeader.BackColor2 = Color.LightGray;
                pnlHeader.BorderColor = Color.Gray;
            }
            pnlHeader.Refresh();
        }
        private void PanelAlarmStateChange(bool isAlarm, CustomPanel pnl, CustomPanel pnlHeader)
        {
            if (!isAlarm)
            {
                if (_o2Analyzer.IsConnected)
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
            }
            else
            {
                pnl.BorderColor = Color.Crimson;
                pnlHeader.BackColor = Color.Crimson;
                pnlHeader.BackColor2 = Color.Pink;
                pnlHeader.BorderColor = Color.Crimson;
            }
            pnl.Refresh();
            pnlHeader.Refresh();
        }

        private void btnAlarmClear_Click(object sender, EventArgs e)
        {
            lblAlarmStatusValue.Text = "";
            //_o2Analyzer.SetAlarm(false, "");
            _o2Analyzer.SetAlarm(false, 0); 
            PanelAlarmStateChange(false, pnlO2AnalyzerAlarm, pnlO2AnalyzerAlarmHeader);
        }
    }
}
