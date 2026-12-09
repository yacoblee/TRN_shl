using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

using TsmReference;
using GEM2;

namespace SKH_ICN_2F_N70E103M
{
    public partial class SKH_ICN_2F_N70E103M
    {
        private IRF RF;

        private ToolStripMenuItem MenuMain;
        private ToolStripMenuItem MenuShowSettings;
        private ToolStripMenuItem MenuShowBarcodeLogs;
        private ToolStripMenuItem MenuShowSecsGemLogs;


        private EdgePcProtocol _EdgePcProtocol;
        private GemProtocol _Gem;
        private StateView _StateView;

        public SKH_ICN_2F_N70E103M(IRF rf)
        {
            Debugs.Get.SKHICN2.Info();

            RF = rf;
        }

        public void Init(bool on)
        {
            Debugs.Get.SKHICN2.Info(new { on });

            if (on)
            {
                // 옵션을 시작하거나 설정 변경으로 통신을 다시 구성할 때 PLC에는 직전 투입 허가가 남아 있을 수 있다.
                // NE7119의 실제 투입 허가 비트까지 함께 내려 외부 바코드와 X-GEM 판정을 새로 받기 전에는 투입되지 않게 한다.
                RF.WriteD1206_SmemaScanPending(Lane.All);
                InitMenu(true);
                InitStateView(true);
                InitEdgePcProtocol(true);
                InitSecsGemProtocol(true);
            }
            else
            {
                RF.WriteD1206_04_SmemaBlock(Lane.All, false);
                InitEdgePcProtocol(false);
                InitSecsGemProtocol(false);
                InitStateView(false);
                InitMenu(false);
            }
        }

        private void InitMenu(bool on)
        {
            Debugs.Get.SKHICN2.Info(new { on });

            if (on)
            {
                if (MenuShowSettings == null)
                {
                    MenuShowSettings = new ToolStripMenuItem(Langs.ShowSettings);
                    MenuShowSettings.Click += MenuShowSettings_Click;
                }
                if (MenuShowBarcodeLogs == null)
                {
                    MenuShowBarcodeLogs = new ToolStripMenuItem(Langs.ShowLogs);
                    MenuShowBarcodeLogs.Click += MenuShowLogs_Click;
                }
                if (MenuShowSecsGemLogs == null)
                {
                    MenuShowSecsGemLogs = new ToolStripMenuItem(Langs.ShowSecsGemLogs);
                    MenuShowSecsGemLogs.Click += MenuShowSecsGemLogs_Click;
                }

                if (MenuMain == null)
                {
                    MenuMain = new ToolStripMenuItem(Langs.SecsGem);
                    MenuMain.DropDownItems.Add(MenuShowSettings);
                    MenuMain.DropDownItems.Add(MenuShowBarcodeLogs);
                    MenuMain.DropDownItems.Add(MenuShowSecsGemLogs);

                    RF.AddMenu(MenuMain);
                }
            }
            else
            {
                if (MenuMain != null)
                {
                    RF.RemoveMenu(MenuMain);

                    MenuMain.DropDownItems.Remove(MenuShowSettings);
                    MenuMain.DropDownItems.Remove(MenuShowBarcodeLogs);
                    MenuMain.DropDownItems.Remove(MenuShowSecsGemLogs);

                    MenuMain.Dispose();
                    MenuMain = null;
                }
                if (MenuShowSettings != null)
                {
                    MenuShowSettings.Click -= MenuShowSettings_Click;
                    MenuShowSettings.Dispose();
                    MenuShowSettings = null;
                }
                if (MenuShowBarcodeLogs != null)
                {
                    MenuShowBarcodeLogs.Click -= MenuShowLogs_Click;
                    MenuShowBarcodeLogs.Dispose();
                    MenuShowBarcodeLogs = null;
                }
                if (MenuShowSecsGemLogs != null)
                {
                    MenuShowSecsGemLogs.Click -= MenuShowSecsGemLogs_Click;
                    MenuShowSecsGemLogs.Dispose();
                    MenuShowSecsGemLogs = null;
                }
            }
        }
        private void MenuShowSecsGemLogs_Click(object sender, EventArgs e)
        {
            Debugs.Get.SKHICN2.Info();

            try
            {
                System.Diagnostics.Process.Start("baretail.exe", $@"Logs\GemLog\{DateTime.Now:yyyyMMdd}\GEM_{DateTime.Now:yyyyMMdd}_[0001].LOG");
            }
            catch (Exception ex)
            {
                Debugs.Get.SKHICN2.Error(ex);
            }
        }
        private void MenuShowSettings_Click(object sender, EventArgs e)
        {
            Debugs.Get.SKHICN2.Info();

            try
            {
                var dialog = new SettingsDialog();
                var result = dialog.ShowDialog();
                if (result == DialogResult.OK)
                {
                    _StateView?.UpdateSettings();

                    _EdgePcProtocol?.Restart();

                    _Gem.Stop();
                    _Gem.Start();
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.SKHICN2.Error(ex);
            }
        }
        private void MenuShowLogs_Click(object sender, EventArgs e)
        {
            Debugs.Get.SKHICN2.Info();

            try
            {
                System.Diagnostics.Process.Start("baretail.exe", Debugs.Get.SKHICN2.GetFilePath());
            }
            catch (Exception ex)
            {
                Debugs.Get.SKHICN2.Error(ex);
            }
        }

        private void InitEdgePcProtocol(bool on)
        {
            Debugs.Get.SKHICN2.Info(new { on });

            if (on)
            {
                if (_EdgePcProtocol == null)
                {
                    _EdgePcProtocol = new EdgePcProtocol(RF);
                    _EdgePcProtocol.ConnectedChanged += _EdgePcProtocol_ConnectedChanged;
                    _EdgePcProtocol.BarcodeInfoChanged += _EdgePcProtocol_BarcodeInfoChanged;
                    _EdgePcProtocol.Start(true);
                }
            }
            else
            {
                if (_EdgePcProtocol != null)
                {
                    _EdgePcProtocol.Start(false);
                    _EdgePcProtocol.ConnectedChanged -= _EdgePcProtocol_ConnectedChanged;
                    _EdgePcProtocol.BarcodeInfoChanged -= _EdgePcProtocol_BarcodeInfoChanged;
                    _EdgePcProtocol.Dispose();
                    _EdgePcProtocol = null;
                }
            }
        }
        private void _EdgePcProtocol_ConnectedChanged(object s, bool connected)
        {
            Debugs.Get.SKHICN2.Info(new { connected });

            // 연결 상태를 표시한다.
            _StateView?.SetEdgePcConnected(connected);
        }
        private void _EdgePcProtocol_BarcodeInfoChanged(object s, BarcodeInfo info)
        {
            Debugs.Get.SKHICN2.Info(new { Barcode = info.ToJson() });

            // 바뀐 바코드 정보를 표시한다.
            _StateView?.SetEdgePcBarcode(info);

            if (info.LaneNo == 1)
            {
                _Gem.StartPcbLoadSequence1(info);
            }
            else if (info.LaneNo == 2)
            {
                _Gem.StartPcbLoadSequence2(info);
            }
        }

        private void InitSecsGemProtocol(bool on)
        {
            Debugs.Get.SKHICN2.Info(new { on });

            if (on)
            {
                if (_Gem == null)
                {
                    _Gem = new GemProtocol(RF);
                    _Gem.ConnectedChanged += _Gem_ConnectedChanged;
                    _Gem.CommunicatedChanged += _Gem_CommunicatedChanged;
                    _Gem.ControlStateChanged += _Gem_ControlStateChanged;
                    _Gem.MessageReceived += _Gem_MessageReceived;
                    _Gem.RescanBarcode += _Gem_RescanBarcode;
                    _Gem.Received5CompleteEvent += _Gem_Received5CompleteEvent;
                    _Gem.Start();
                }

                _StateView?.SetEdgePcIpPort(CFG.Get.EdgePcAddress.IP, CFG.Get.EdgePcAddress.Port);
            }
            else
            {
                if (_Gem != null)
                {
                    _Gem.Dispose();
                    _Gem = null;
                }
            }
        }
        public void _Gem_Received5CompleteEvent(object sender, Received5Complete data)
        {
            _EdgePcProtocol.SendRequest8(data);
        }
        private void _Gem_RescanBarcode(object s, Lane lane)
        {
            Debugs.Get.SKHICN2.Info(new { lane });

            _EdgePcProtocol?.RescanBarcode(lane);
        }
        private void _Gem_MessageReceived(object s, int[] e1)
        {
            Debugs.Get.SKHICN2.Info(new { msg = e1?.ToJson() });
        }

        private void _Gem_ControlStateChanged(object s, GEM2.ControlState controlState)
        {
            Debugs.Get.SKHICN2.Info(new { controlState });
            _EdgePcProtocol.Gem2ControlState = controlState;
            _StateView?.SetSecsGemControlState(controlState);
        }
        private void _Gem_CommunicatedChanged(object s, bool established)
        {
            Debugs.Get.SKHICN2.Info(new { established });

            _StateView?.SetSecsGemEstablished(established);
        }
        private void _Gem_ConnectedChanged(object s, bool connected)
        {
            Debugs.Get.SKHICN2.Info(new { connected });

            _StateView?.SetSecsGemConnected(connected);
        }

        private void InitStateView(bool on)
        {
            Debugs.Get.SKHICN2.Info(new { on });

            if (on)
            {
                if (_StateView == null)
                {
                    _StateView = new StateView();

                    _StateView.BtnRescanBarcodeClicked += _StateView_BtnRescanBarcodeClicked;
                    _StateView.BtnRestartEdgePcClicked += _StateView_BtnRestartEdgePcClicked;
                    _StateView.BtnOfflineClicked += _StateView_BtnOfflineClicked;
                    _StateView.BtnLocalClicked += _StateView_BtnLocalClicked;
                    _StateView.BtnRemoteClicked += _StateView_BtnRemoteClicked;
                    _StateView.BtnRestartSecsGemClicked += _StateView_BtnRestartSecsGemClicked;

                    _StateView.Show(RF.MainForm);

                    RF.ChangeMainFormLocation(new Point(0, 0));
                    RF.ChangeMainFormWidth(Screen.PrimaryScreen.WorkingArea.Width - _StateView.ClientSize.Width);
                    RF.ChangeMainFormHeight(Screen.PrimaryScreen.WorkingArea.Height);
                }
            }
            else
            {
                if (_StateView != null)
                {
                    _StateView.Close();
                    _StateView.BtnRescanBarcodeClicked -= _StateView_BtnRescanBarcodeClicked;
                    _StateView.BtnRestartEdgePcClicked -= _StateView_BtnRestartEdgePcClicked;
                    _StateView.BtnOfflineClicked -= _StateView_BtnOfflineClicked;
                    _StateView.BtnLocalClicked -= _StateView_BtnLocalClicked;
                    _StateView.BtnRemoteClicked -= _StateView_BtnRemoteClicked;
                    _StateView.BtnRestartSecsGemClicked -= _StateView_BtnRestartSecsGemClicked;
                    _StateView.Dispose();
                    _StateView = null;
                }
            }
        }
        private void _StateView_BtnRestartSecsGemClicked(object s, params object[] e)
        {
            Debugs.Get.SKHICN2.Info();

            _Gem.Stop();
            _Gem.Start();
        }
        private void _StateView_BtnRemoteClicked(object s, params object[] e)
        {
            Debugs.Get.SKHICN2.Info();

            _Gem?.ChangeControlState(GEM2.ControlState.Remote);
        }
        private void _StateView_BtnLocalClicked(object s, params object[] e)
        {
            Debugs.Get.SKHICN2.Info();

            _Gem?.ChangeControlState(GEM2.ControlState.Local);
        }
        private void _StateView_BtnOfflineClicked(object s, params object[] e)
        {
            Debugs.Get.SKHICN2.Info();

            _Gem?.ChangeControlState(GEM2.ControlState.Offline);
        }
        private void _StateView_BtnRestartEdgePcClicked(object s, params object[] e)
        {
            Debugs.Get.SKHICN2.Info();

            _EdgePcProtocol?.Restart();
        }
        private void _StateView_BtnRescanBarcodeClicked(object s, params object[] e)
        {
            Debugs.Get.SKHICN2.Info();

            _EdgePcProtocol?.Rescan();
        }


    }
}
