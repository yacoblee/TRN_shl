using System;
using System.Collections.Generic;

using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

using TsmReference;

using static SkHynixIcheon.SecsGemProtocol;
using GEM2;

namespace SkHynixIcheon
{
    public partial class Main
    {
        private IRF RF;

        private ToolStripMenuItem MenuMain;
        private ToolStripMenuItem MenuShowSettings;
        private ToolStripMenuItem MenuShowBarcodeLogs;
        private ToolStripMenuItem MenuShowSecsGemLogs;


        private EdgePcProtocol _EdgePcProtocol;
        private SecsGemProtocol _Gem;
        private StateView _StateView;

        public Main(IRF rf)
        {
            Logs.Get.SKHIC.Info();

            RF = rf;
            RF.WriteD1206_04_SmemaBlock(Lane.All, true);

            InitializeMenu();
            InitializeStateView();
            InitializeEdgePcProtocol();
            InitializeSecsGemProtocol();


        }

        public void Dispose()
        {
            Logs.Get.SKHIC.Info();

            DisposeMenu();
            DisposeStateView();
            DisposeEdgePcProtocol();
            DisposeSecsGemProtocol();

            RF.WriteD1206_04_SmemaBlock(Lane.All, false);
        }

        #region menu

        private void InitializeMenu()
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

        private void DisposeMenu()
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

        private void MenuShowSecsGemLogs_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("baretail.exe", $@"Logs\GemLog\{DateTime.Now:yyyyMMdd}\GEM_{DateTime.Now:yyyyMMdd}_[0001].LOG");
            }
            catch (Exception ex)
            {
                Logs.Get.SKHIC.Error(ex);
            }
        }

        private void MenuShowSettings_Click(object sender, EventArgs e)
        {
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
                Logs.Get.SKHIC.Error(ex);
            }
        }

        private void MenuShowLogs_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("baretail.exe", Logs.Get.SKHIC.GetLogFilePath());
            }
            catch (Exception ex)
            {
                Logs.Get.SKHIC.Error(ex);
            }
        }

        #endregion

        #region Edge Pc protocol

        private void InitializeEdgePcProtocol()
        {
            if (_EdgePcProtocol == null)
            {
                _EdgePcProtocol = new EdgePcProtocol(RF);
                _EdgePcProtocol.ConnectedChanged += _EdgePcProtocol_ConnectedChanged;
                _EdgePcProtocol.BarcodeInfoChanged += _EdgePcProtocol_BarcodeInfoChanged;
                _EdgePcProtocol.Start();
            }
        }

        private void DisposeEdgePcProtocol()
        {
            if (_EdgePcProtocol != null)
            {
                _EdgePcProtocol.Stop();
                _EdgePcProtocol.ConnectedChanged -= _EdgePcProtocol_ConnectedChanged;
                _EdgePcProtocol.BarcodeInfoChanged -= _EdgePcProtocol_BarcodeInfoChanged;
                _EdgePcProtocol.Dispose();
                _EdgePcProtocol = null;
            }
        }

        private void _EdgePcProtocol_ConnectedChanged(object s, bool connected)
        {
            // 연결 상태를 표시한다.
            _StateView?.SetEdgePcConnected(connected);
        }

        private void _EdgePcProtocol_BarcodeInfoChanged(object s, BarcodeInfo info)
        {
            // 바뀐 바코드 정보를 표시한다.
            _StateView?.SetEdgePcBarcode(info);

            if (info.LaneNo == 1)
            {
                _Gem.StartPcbLoadSequence(info);
            }
            else if (info.LaneNo == 2)
            {
                _Gem.StartPcbLoadSequence2(info);
            }
        }

        #endregion

        #region Secs Gem Protocol

        private void InitializeSecsGemProtocol()
        {
            if (_Gem == null)
            {
                _Gem = new SecsGemProtocol(RF);
                _Gem.ConnectedChanged += _Gem_ConnectedChanged;
                _Gem.CommunicatedChanged += _Gem_CommunicatedChanged;
                _Gem.ControlStateChanged += _Gem_ControlStateChanged;
                _Gem.MessageReceived += _Gem_MessageReceived;
                _Gem.RescanBarcode += _Gem_RescanBarcode;
                _Gem.Start();
            }

            _StateView?.SetEdgePcIpPort(CFG.Get.EdgePcAddress.IP, CFG.Get.EdgePcAddress.Port);
        }

        private void DisposeSecsGemProtocol()
        {
            if (_Gem != null)
            {
                _Gem.Dispose();
                _Gem = null;
            }
        }

        private void _Gem_RescanBarcode(object s, Lane lane)
        {
            _EdgePcProtocol?.RescanBarcode(lane);
        }

        private void _Gem_MessageReceived(object s, int[] e1)
        {
        }

        private void _Gem_ControlStateChanged(object s, GEM2.ControlState controlState)
        {
            _StateView?.SetSecsGemControlState(controlState);
        }

        private void _Gem_CommunicatedChanged(object s, bool established)
        {
            _StateView?.SetSecsGemEstablished(established);
        }

        private void _Gem_ConnectedChanged(object s, bool connected)
        {
            _StateView?.SetSecsGemConnected(connected);
        }

        #endregion

        #region State View

        private void InitializeStateView()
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

        private void DisposeStateView()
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

        private void _StateView_BtnRestartSecsGemClicked(object s, params object[] e)
        {
            _Gem.Stop();
            _Gem.Start();
        }

        private void _StateView_BtnRemoteClicked(object s, params object[] e)
        {
            _Gem?.ChangeControlState(GEM2.ControlState.Remote);
        }

        private void _StateView_BtnLocalClicked(object s, params object[] e)
        {
            _Gem?.ChangeControlState(GEM2.ControlState.Local);
        }

        private void _StateView_BtnOfflineClicked(object s, params object[] e)
        {
            _Gem?.ChangeControlState(GEM2.ControlState.Offline);
        }

        private void _StateView_BtnRestartEdgePcClicked(object s, params object[] e)
        {
            _EdgePcProtocol?.Restart();
        }

        private void _StateView_BtnRescanBarcodeClicked(object s, params object[] e)
        {
            _EdgePcProtocol?.Rescan();
        }

        #endregion

    }
}
