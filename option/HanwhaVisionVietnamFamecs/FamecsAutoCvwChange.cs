using PanasonicMewtocolEthernet;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;

namespace FamecsAutoCvwChange
{
    public class FamecsAutoCvwChange
    {
        //private NLogger6 _log = new NLogger6(@"Logs\FamecsAutoCvwChange", @"FamecsAutoCvwChange");
        private MewtocolEthernet _plcSocket;
        private FamecsStateViewer _stateViewer;
        private FamecsSettingDialog _settingDialog;
        private ToolStripMenuItem _menu;
        private ToolStripMenuItem _settingMenu;
        private ToolStripMenuItem _logMenu;

        private int _R700;
        private int _R702;
        private int _R703;
        private int _D10000;

        private int _R800;
        private int _R802;
        private int _R803;
        private int _D10001;


        private IRF RF;

        public FamecsAutoCvwChange(IRF rf)
        {
            Logs.Get.FamecsAutoCvwChange?.Info("[BEGIN]");

            RF = rf;
            RF.CvwSvChanged += RF_CvwSvChanged;

            _stateViewer = new FamecsStateViewer();
            _stateViewer.SetIP(CFG.Get.IP.Key);
            _stateViewer.SetPort(CFG.Get.IP.Value);
            _stateViewer.SetCvw(0);
            _stateViewer.SetComm(false);
            _stateViewer.SetReq(false);
            _stateViewer.SetAck(false);
            _stateViewer.Show(RF.MainForm);

            _settingDialog = new FamecsSettingDialog();
            _settingDialog.LoadData();

            _settingMenu = new ToolStripMenuItem("Setting");
            _settingMenu.Click += (s, e) =>
            {
                var res = _settingDialog.ShowDialog(RF.MainForm);
                if (res == DialogResult.OK)
                {
                    StopPlcSocket();

                    _stateViewer.SetIP(CFG.Get.IP.Key);
                    _stateViewer.SetPort(CFG.Get.IP.Value);
                    _stateViewer.SetCvw(0);
                    _stateViewer.SetComm(false);
                    _stateViewer.SetReq(false);
                    _stateViewer.SetAck(false);

                    StartPlcSocket();
                }
            };

            _logMenu = new ToolStripMenuItem("Log");
            _logMenu.Click += (s, e) =>
            {
                System.Diagnostics.Process.Start("baretail.exe", Logs.Get.FamecsAutoCvwChange.GetLogFilePath());
            };

            _menu = new ToolStripMenuItem("[FAMECS Auto CVW Change]");
            _menu.DropDownItems.Add(_settingMenu);
            _menu.DropDownItems.Add(_logMenu);

            RF.AddMenu(_menu);
        }

        public void Dispose()
        {
            StopPlcSocket();

            if (_stateViewer != null)
            {
                _stateViewer.Dispose();
                _stateViewer = null;
            }

            if (_settingDialog != null)
            {
                _settingDialog.Dispose();
                _settingDialog = null;
            }

            if (_menu != null)
            {

                if (_settingMenu != null)
                {
                    if (_menu.DropDownItems.Contains(_settingMenu))
                        _menu.DropDownItems.Remove(_settingMenu);

                    _settingMenu.Dispose();
                    _settingMenu = null;
                }

                if (_logMenu != null)
                {
                    if (_menu.DropDownItems.Contains(_logMenu))
                        _menu.DropDownItems.Remove(_logMenu);

                    _logMenu.Dispose();
                    _logMenu = null;
                }

                RF.RemoveMenu(_menu);

                _menu.Dispose();
                _menu = null;
            }


            RF.CvwSvChanged -= RF_CvwSvChanged;

            Logs.Get.FamecsAutoCvwChange?.Info("[END]");
        }

        public void Start()
        {
            StartPlcSocket();
        }

        private void StartPlcSocket()
        {
            if (_plcSocket == null)
            {
                _plcSocket = new MewtocolEthernet(CFG.Get.ID, CFG.Get.IP.Key, CFG.Get.IP.Value);

                _plcSocket.DataReceived += PlcSocket_DataReceived;
                _plcSocket.Connected += PlcSocket_Connected;
                _plcSocket.DataSent += PlcSocket_DataSent;
                _plcSocket.ExceptionThrown += PlcSocket_ExceptionThrown;
                _plcSocket.ResponseTimeoutOccurred += PlcSocket_ResponseTimeoutOccurred;

                if (CFG.Get.ReflowSide == ReflowSide.Front)
                {
                    _plcSocket.AddRCP("R0700", "R0702", "R0703");
                    _plcSocket.AddRD("D10000", 1);
                }
                else if (CFG.Get.ReflowSide == ReflowSide.Rear)
                {
                    _plcSocket.AddRCP("R0800", "R0802", "R0803");
                    _plcSocket.AddRD("D10001", 1);
                }
                _plcSocket.Start();
            }
            Logs.Get.FamecsAutoCvwChange?.Info("Start Communication.");
        }

        private void StopPlcSocket()
        {
            if (_plcSocket != null)
            {
                _plcSocket.Dispose();
                _plcSocket = null;
            }
            Logs.Get.FamecsAutoCvwChange?.Info("Stop communication.");
        }

        private void PlcSocket_ResponseTimeoutOccurred(object s, bool timeout)
        {
            Logs.Get.FamecsAutoCvwChange?.Info($"Response Timeout Occurred : {timeout}");
            if (timeout)
            {
                Logs.Get.FamecsAutoCvwChange?.Info("Response Timeout. Write D1257.08, Famecs Cooling Buffer Communication Error.");
                RF.WriteAlarm4(8);//.WriteDM(REF.DM.D1257_AlarmButtons4, 0.SetBit(8));
            }
        }

        private void PlcSocket_ExceptionThrown(object s, Exception ex)
        {
            Logs.Get.FamecsAutoCvwChange?.Error(ex);
        }

        private void PlcSocket_DataSent(object s, string data)
        {
            Logs.Get.FamecsAutoCvwChange?.Info($"[S] {data}");
        }

        private void PlcSocket_Connected(object s, bool connected)
        {
            Logs.Get.FamecsAutoCvwChange?.Info($"[C] {connected}");
            _stateViewer?.SetComm(connected);
            if (connected)
            {
                // only single or twin used.
                if (CFG.Get.ReflowSide == ReflowSide.Front)
                {
                    _plcSocket?.AddWD("D10000", (int)(RF.Pv.CvwSvs[0] * 10));
                    _plcSocket?.AddWCP("R0702", 1);
                }
                else
                {
                    _plcSocket?.AddWD("D10001", (int)(RF.Pv.CvwSvs[0] * 10));
                    _plcSocket?.AddWCP("R0802", 1);
                }
            }
            else
            {
                Logs.Get.FamecsAutoCvwChange?.Info("Disconnected. Write D1257.08, Famecs Cooling Buffer Communication Error.");
                RF.WriteAlarm4(8);//.WriteDM(REF.DM.D1257_AlarmButtons4, 0.SetBit(8));
            }
        }


        private void PlcSocket_DataReceived(object s, string address, int value)
        {
            //_log?.Info($"[R] {address} : {value}");

            if (CFG.Get.ReflowSide == ReflowSide.Front)
            {
                switch (address)
                {
                    // Front
                    case "R0700": // 통신 연결 확인
                        if (_R700 != value)
                            Logs.Get.FamecsAutoCvwChange?.Info($"R0700 = {value}");
                        _R700 = value;
                        if (_R700 == 1)
                        {
                            _plcSocket.AddWCP("R0700", 0);
                        }
                        break;

                    case "R0702":
                        if (_R702 != value)
                            Logs.Get.FamecsAutoCvwChange?.Info($"R0702 = {value}");
                        _R702 = value;
                        _stateViewer.SetReq(_R702 == 1);
                        break;

                    case "R0703":
                        if (_R703 != value)
                            Logs.Get.FamecsAutoCvwChange?.Info($"R0703 = {value}");
                        _R703 = value;
                        _stateViewer.SetAck(_R703 == 1);
                        break;
                    case "D10000":
                        if (_D10000 != value)
                        {
                            Logs.Get.FamecsAutoCvwChange?.Info($"D10000 = {value}");
                            _D10000 = value;
                            _stateViewer.SetCvw(value * 0.1f);
                        }
                        // 읽은 쿨링버퍼의 폭 정보와 리플로우의 폭 정보가 다르면 쿨링 버터의 폭 변경 시퀀스를 진행한다.
                        if (RF.Pv.CvwSvs[0] != value * 0.1m)
                        {
                            _plcSocket?.AddWD("D10000", (int)(RF.Pv.CvwSvs[0] * 10));
                            _plcSocket?.AddWCP("R0702", 1);
                        }
                        break;
                }
            }
            else
            {
                switch (address)
                {
                    // Rear
                    case "R0800": // 통신 연결 확인.
                        if (_R800 != value)
                            Logs.Get.FamecsAutoCvwChange?.Info($"R0800 = {value}");
                        _R800 = value;
                        if (value == 1)
                        {
                            _plcSocket.AddWCP("R0800", 0);
                        }
                        break;

                    case "R0802":
                        if (_R802 != value)
                            Logs.Get.FamecsAutoCvwChange?.Info($"R0802 = {value}");
                        _R802 = value;
                        _stateViewer.SetReq(_R802 == 1);
                        break;

                    case "R0803":
                        if (_R803 != value)
                            Logs.Get.FamecsAutoCvwChange?.Info($"R0803 = {value}");
                        _R803 = value;
                        _stateViewer.SetAck(_R803 == 1);
                        break;

                    case "D10001":
                        if (_D10001 != value)
                        {
                            Logs.Get.FamecsAutoCvwChange?.Info($"D10001 = {value}");
                            _D10001 = value;
                            _stateViewer.SetCvw(value * 0.1f);
                        }
                        // 읽은 쿨링버퍼의 폭 정보와 리플로우의 폭 정보가 다르면 쿨링 버터의 폭 변경 시퀀스를 진행한다.
                        if (RF.Pv.CvwSvs[0] != value * 0.1m)
                        {
                            _plcSocket?.AddWD("D10001", (int)(RF.Pv.CvwSvs[0] * 10));
                            _plcSocket?.AddWCP("R0802", 1);
                        }
                        break;
                }
            }
        }

        private void RF_CvwSvChanged(object s, int laneIndex, decimal oldCvw, decimal newCvw)
        {
            // only single or twin used.
            if (CFG.Get.ReflowSide == ReflowSide.Front)
            {
                _plcSocket?.AddWD("D10000", (int)(newCvw * 10));
                _plcSocket?.AddWCP("R0702", 1);
            }
            else
            {
                _plcSocket?.AddWD("D10001", (int)(newCvw * 10));
                _plcSocket?.AddWCP("R0802", 1);
            }
            Logs.Get.FamecsAutoCvwChange?.Info($"Cvw SV Changed : {oldCvw} => {newCvw}");
        }
    }
}
