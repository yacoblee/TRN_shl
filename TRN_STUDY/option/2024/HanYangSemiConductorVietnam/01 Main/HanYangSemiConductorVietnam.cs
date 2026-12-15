using HanYangSemiConductorVietnam._02_Dialog;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;

namespace HanYangSemiConductorVietnam
{
    public class HanYangSemiConductorVietnam
    {
        private IRF _rf;
        private ToolStripMenuItem MnuMain;
        private ToolStripMenuItem MnuShowSetting;
        // 261002 jdh
        private ToolStripMenuItem MnuDigitSetting;
        private ToolStripMenuItem MnuShowLog;
        private ToolStripButton BtnScanBarcode;

        public HanYangSemiConductorVietnam(IRF rf)
        {
            Logs.Get.HanYangSC.Info("[Begin]");

            _rf = rf;
            Langs.Culture = _rf.Culture;

            _rf.GlobalLanguageChanged += _rf_GlobalLanguageChanged;
            _rf.LoginStateChanged += _rf_LoginStateChanged;
            _rf.RunModeChanged += _rf_RunModeChanged;

            #region ToolStripMenuItem
            if (MnuMain == null)
            {
                MnuShowSetting = new ToolStripMenuItem("Show Setting");
                MnuShowSetting.Click += MnuShowSetting_Click;

                // 261002 jdh
                MnuDigitSetting = new ToolStripMenuItem("Digit Setting");
                MnuDigitSetting.Click += MnuDigitSetting_Click;

                MnuShowLog = new ToolStripMenuItem("Show Log");
                MnuShowLog.Click += MnuShowLog_Click;

                MnuMain = new ToolStripMenuItem("[HanYang]")
                {
                    Enabled = _rf.Pv.Login && _rf.Pv.ReflowMode == REFLOW_MODE.MANUAL,
                };
                MnuMain.DropDownItems.Add(MnuShowSetting);
                // 261002 jdh
                MnuMain.DropDownItems.Add(MnuDigitSetting);
                MnuMain.DropDownItems.Add(MnuShowLog);

                _rf.AddMenu(MnuMain);
            }
            #endregion

            #region ToolStripButton
            if (BtnScanBarcode == null)
            {
                BtnScanBarcode = new ToolStripButton()
                {
                    Enabled = _rf.Pv.Login && _rf.Pv.ReflowMode == REFLOW_MODE.MANUAL,

                    //BackColor = Color.Goldenrod,
                    ForeColor = Color.DarkRed,

                    Text = "[SCAN BARCODE]",
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("맑은 고딕", 13, FontStyle.Bold),

                    BackgroundImage = Properties.Resources.ButtonBackImage,
                    BackgroundImageLayout = ImageLayout.Stretch,

                    Alignment = ToolStripItemAlignment.Left,
                    Margin = new Padding(1),
                };
                BtnScanBarcode.Click += BtnScanBarcode_Click;
                _rf.AddToolStripButton(BtnScanBarcode);
            }
            #endregion
        }

        // 261002 jdh
        private void MnuDigitSetting_Click(object sender, EventArgs e)
        {
            Logs.Get.HanYangSC.Info("Show Digit Setting dialog.");
            var dlg = new BacodeDigitDialog();
            var result = dlg.ShowDialog();
            if (result == DialogResult.OK)
            {
                Logs.Get.HanYangSC.Info("Digit changed.");
            }
        }

        public void Dispose()
        {
            Logs.Get.HanYangSC.Info($"[End]");

            _rf.GlobalLanguageChanged -= _rf_GlobalLanguageChanged;
            _rf.LoginStateChanged -= _rf_LoginStateChanged;
            _rf.RunModeChanged -= _rf_RunModeChanged;

            #region ToolStripButton
            if (BtnScanBarcode != null)
            {
                _rf.RemoveToolStripButton(BtnScanBarcode);

                BtnScanBarcode.Click -= BtnScanBarcode_Click;
                BtnScanBarcode.Dispose();
                BtnScanBarcode = null;
            }
            #endregion

            #region ToolStripMenuItem
            if (MnuMain != null)
            {
                MnuMain.DropDownItems.Remove(MnuShowLog);
                MnuShowLog.Click -= MnuShowLog_Click;
                MnuShowLog.Dispose();
                MnuShowLog = null;

                MnuMain.DropDownItems.Remove(MnuDigitSetting);
                MnuDigitSetting.Click -= MnuDigitSetting_Click;
                MnuDigitSetting.Dispose();
                MnuDigitSetting = null;

                MnuMain.DropDownItems.Remove(MnuShowSetting);
                MnuShowSetting.Click -= MnuShowSetting_Click;
                MnuShowSetting.Dispose();
                MnuShowSetting = null;

                _rf.RemoveMenu(MnuMain);
                MnuMain.Dispose();
                MnuMain = null;
            }
            #endregion
        }

        private void _rf_RunModeChanged(object s, REFLOW_MODE mode)
        {
            Logs.Get.HanYangSC.Info($"Run mode changed : {mode}");
            if (MnuMain != null)
                MnuMain.Enabled = _rf.Pv.Login && mode == REFLOW_MODE.MANUAL;
            if (BtnScanBarcode != null)
                BtnScanBarcode.Enabled = _rf.Pv.Login && mode == REFLOW_MODE.MANUAL;
        }

        private void _rf_GlobalLanguageChanged(object s, System.Globalization.CultureInfo culture)
        {
            Logs.Get.HanYangSC.Info($"Global language changed : {culture}");
            Langs.Culture = culture;
        }

        private void _rf_LoginStateChanged(object s, bool isLogin, string loginId, LOGIN_LV loginType)
        {
            Logs.Get.HanYangSC.Info($"Login state changed : {isLogin}, {loginId}, {loginType}");
            if (MnuMain != null)
                MnuMain.Enabled = isLogin && _rf.Pv.ReflowMode == REFLOW_MODE.MANUAL;
            if (BtnScanBarcode != null)
                BtnScanBarcode.Enabled = isLogin && _rf.Pv.ReflowMode == REFLOW_MODE.MANUAL;
        }

        private void BtnScanBarcode_Click(object sender, EventArgs e)
        {
            Logs.Get.HanYangSC.Info("Scan Barcode button clicked. show the dialog of the scan barcode.");
            var dialog = new ScanBacodeDialog();
            var result = dialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                Logs.Get.HanYangSC.Info("Scan barcode completed.");

                if (dialog?.Barcode.IsNullOrEmpty() ?? true)
                {
                    Logs.Get.HanYangSC.Info("barcode is empty.");
                    return;
                }

                // 261002 jdh
                string recipe = "";
                if (HanYangConfig.Get.UseDigit)
                {
                    int digit = HanYangConfig.Get.Digit;
                    if(dialog.Barcode.Length < digit)
                    {
                        MsgBox2.Show(_rf.MainForm, "ERROR", Langs.msg5, TsmLangs.OK);
                        Logs.Get.HanYangSC.Info(Langs.msg5);
                        return;
                    }

                    string barcodeSub = dialog.Barcode.Substring(0, digit);
                    if (!SV.Get.MatchingData.ContainsKey(barcodeSub))
                    {
                        MsgBox2.Show(_rf.MainForm, "ERROR", Langs.msg4, TsmLangs.OK);
                        Logs.Get.HanYangSC.Info(Langs.msg4);
                        return;
                    }
                    recipe = SV.Get.MatchingData[barcodeSub];
                }
                else
                {
                    if (!SV.Get.MatchingData.ContainsKey(dialog.Barcode))
                    {
                        MsgBox2.Show(_rf.MainForm, "ERROR", Langs.msg4, TsmLangs.OK);
                        Logs.Get.HanYangSC.Info(Langs.msg4);
                        return;
                    }
                    recipe = SV.Get.MatchingData[dialog.Barcode];
                }

                Logs.Get.HanYangSC.Info($"begin to change the job : {recipe}");
                _rf.ChangeJob(recipe);
                Logs.Get.HanYangSC.Info($"end to change to the job : {recipe}");
            }
        }

        private void MnuShowSetting_Click(object sender, EventArgs e)
        {
            Logs.Get.HanYangSC.Info("Show Setting dialog.");
            var dlg = new MatchingDataRegisterForm(_rf.Pv.JobNamesNoExt);
            var result = dlg.ShowDialog();
            if (result == DialogResult.OK)
            {
                Logs.Get.HanYangSC.Info("Matching data are changed.");
            }
        }

        private void MnuShowLog_Click(object sender, EventArgs e)
        {
            Logs.Get.HanYangSC.Info("Show Log dialog.");
            Process.Start("baretail.exe", Logs.Get.HanYangSC.GetLogFilePath());
        }
    }
}
