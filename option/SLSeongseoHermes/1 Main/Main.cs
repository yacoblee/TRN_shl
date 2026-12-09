using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HermesLib;
using TsmReference;
using System.Windows.Forms;
using HermesLib.Forms;
using System.Diagnostics;
using System.Threading.Tasks;

namespace SLSeongseoHermes
{
    public partial class HermesMain
    {
        private IRF _rf;

        private HermesFwdSL _fwd1;
        private HermesFwdSL _fwd2;

        private HermesBwdSL _bwd1;
        private HermesBwdSL _bwd2;

        private ToolStripMenuItem uiMenuHermes;
        private ToolStripMenuItem uiMenuFwdSetting1;
        private ToolStripMenuItem uiMenuFwdSetting2;
        private ToolStripMenuItem uiMenuBwdSetting1;
        private ToolStripMenuItem uiMenuBwdSetting2;
        private ToolStripMenuItem uiMenuFwdLog1;
        private ToolStripMenuItem uiMenuFwdLog2;
        private ToolStripMenuItem uiMenuBwdLog1;
        private ToolStripMenuItem uiMenuBwdLog2;

        private HermesStatusForm uiFormHermesStatus;

        public HermesMain(IRF rf)
        {
            _rf = rf;

            InitializeUI();

            _rf.AlarmStateChanged += _rf_AlarmStateChanged;

            InitializeFwd1();
            InitializeFwd2();
            
            InitializeBwd1();
            InitializeBwd2();
        }
        public void Dispose()
        {
            DisposeFwd1();
            DisposeFwd2();
            DisposeBwd1();
            DisposeBwd2();

            _rf.AlarmStateChanged -= _rf_AlarmStateChanged;

            DisposeUI();
        }

        public void Start()
        {
            _fwd1.Start();
            _fwd2.Start();
            _bwd1.Start();
            _bwd2.Start();
        }
        public void Stop()
        {
            _fwd1.Stop();
            _fwd2.Stop();
            _bwd1.Stop();
            _bwd2.Stop();
        }

        private void InitializeUI()
        {
            uiMenuFwdSetting1 = new ToolStripMenuItem("Upstream Configuration 1L");
            uiMenuFwdSetting1.Click += UiMenuFwdSetting1_Click;

            uiMenuFwdSetting2 = new ToolStripMenuItem("Upstream Configuration 2L");
            uiMenuFwdSetting2.Click += UiMenuFwdSetting2_Click;

            uiMenuBwdSetting1 = new ToolStripMenuItem("Downstream Configuration 1L");
            uiMenuBwdSetting1.Click += UiMenuBwdSetting1_Click;

            uiMenuBwdSetting2 = new ToolStripMenuItem("Downstream Configuration 2L");
            uiMenuBwdSetting2.Click += UiMenuBwdSetting2_Click;

            uiMenuFwdLog1 = new ToolStripMenuItem("Upstream Log 1L");
            uiMenuFwdLog1.Click += UiMenuFwdLog1_Click;

            uiMenuFwdLog2 = new ToolStripMenuItem("Upstream Log 2L");
            uiMenuFwdLog2.Click += UiMenuFwdLog2_Click;

            uiMenuBwdLog1 = new ToolStripMenuItem("Downstream Log 1L");
            uiMenuBwdLog1.Click += UiMenuBwdLog1_Click;

            uiMenuBwdLog2 = new ToolStripMenuItem("Downstream Log 2L");
            uiMenuBwdLog2.Click += UiMenuBwdLog2_Click;

            uiMenuHermes = new ToolStripMenuItem("[HERMES]");
            uiMenuHermes.DropDownItems.Add(uiMenuFwdSetting1);
            uiMenuHermes.DropDownItems.Add(uiMenuFwdSetting2);
            uiMenuHermes.DropDownItems.Add(new ToolStripSeparator());
            uiMenuHermes.DropDownItems.Add(uiMenuFwdLog1);
            uiMenuHermes.DropDownItems.Add(uiMenuFwdLog2);
            uiMenuHermes.DropDownItems.Add(new ToolStripSeparator());
            uiMenuHermes.DropDownItems.Add(new ToolStripSeparator());
            uiMenuHermes.DropDownItems.Add(uiMenuBwdSetting1);
            uiMenuHermes.DropDownItems.Add(uiMenuBwdSetting2);
            uiMenuHermes.DropDownItems.Add(new ToolStripSeparator());
            uiMenuHermes.DropDownItems.Add(uiMenuBwdLog1);
            uiMenuHermes.DropDownItems.Add(uiMenuBwdLog2);

            _rf.AddMenu(uiMenuHermes);

            uiFormHermesStatus = new HermesStatusForm();
            
            uiFormHermesStatus.UpdateConnection(true, true, _fwd1?.IsConnected ?? false);
            uiFormHermesStatus.UpdateConnection(true, false, _bwd1?.IsConnected ?? false);
            uiFormHermesStatus.UpdateConnection(false, true, _fwd2?.IsConnected ?? false);
            uiFormHermesStatus.UpdateConnection(false, false, _bwd2?.IsConnected ?? false);

            uiFormHermesStatus.UpdateMachineReady(true, true, _fwd1?.IsMachineReady ?? false);
            uiFormHermesStatus.UpdateMachineReady(true, false, _bwd1?.IsBwdMachineReady ?? false);
            uiFormHermesStatus.UpdateMachineReady(false, true, _fwd2?.IsMachineReady ?? false);
            uiFormHermesStatus.UpdateMachineReady(false, false, _bwd2?.IsBwdMachineReady ?? false);

            uiFormHermesStatus.Show(_rf.MainForm);
        }
        private void DisposeUI()
        {
            if (uiMenuHermes != null)
            {
                _rf.RemoveMenu(uiMenuHermes);

                uiMenuHermes.DropDownItems.Remove(uiMenuFwdSetting1);
                uiMenuHermes.DropDownItems.Remove(uiMenuBwdSetting1);
                uiMenuHermes.DropDownItems.Remove(uiMenuFwdSetting2);
                uiMenuHermes.DropDownItems.Remove(uiMenuBwdSetting2);
                uiMenuHermes.DropDownItems.Remove(uiMenuFwdLog1);
                uiMenuHermes.DropDownItems.Remove(uiMenuBwdLog1);
                uiMenuHermes.DropDownItems.Remove(uiMenuFwdLog2);
                uiMenuHermes.DropDownItems.Remove(uiMenuBwdLog2);
                uiMenuHermes.Dispose();
                uiMenuHermes = null;

                uiMenuFwdSetting1.Dispose();
                uiMenuBwdSetting1.Dispose();
                uiMenuFwdLog1.Dispose();
                uiMenuBwdLog1.Dispose();
            }
        }

        private void UiMenuFwdSetting1_Click(object sender, EventArgs e)
        {
            _fwd1.ShowConfigurationDialog();
        }
        private void UiMenuBwdSetting1_Click(object sender, EventArgs e)
        {
            _bwd1.ShowConfigurationDialog();
        }
        private void UiMenuFwdSetting2_Click(object sender, EventArgs e)
        {
            _fwd2.ShowConfigurationDialog();
        }
        private void UiMenuBwdSetting2_Click(object sender, EventArgs e)
        {
            _bwd2.ShowConfigurationDialog();
        }

        private void UiMenuFwdLog1_Click(object sender, EventArgs e)
        {
            if (_fwd1 == null)
                return;
            if (_fwd1.LogFilePath.IsNullOrEmpty())
                return;
            if (!System.IO.File.Exists(_fwd1.LogFilePath))
            {
                MessageBox.Show("There is no the file.", "TSM", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Process.Start(_fwd1.LogFilePath);
        }
        private void UiMenuBwdLog1_Click(object sender, EventArgs e)
        {
            if (_bwd1 == null)
                return;
            if (_bwd1.LogFilePath.IsNullOrEmpty())
                return;
            if (!System.IO.File.Exists(_bwd1.LogFilePath))
            {
                MessageBox.Show("There is no the file.", "TSM", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Process.Start(_bwd1.LogFilePath);
        }
        private void UiMenuFwdLog2_Click(object sender, EventArgs e)
        {
            if (_fwd2 == null)
                return;
            if (_fwd2.LogFilePath.IsNullOrEmpty())
                return;
            if (!System.IO.File.Exists(_fwd2.LogFilePath))
            {
                MessageBox.Show("There is no the file.", "TSM", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Process.Start(_fwd2.LogFilePath);
        }
        private void UiMenuBwdLog2_Click(object sender, EventArgs e)
        {
            if (_bwd2 == null)
                return;
            if (_bwd2.LogFilePath.IsNullOrEmpty())
                return;
            if (!System.IO.File.Exists(_bwd2.LogFilePath))
            {
                MessageBox.Show("There is no the file.", "TSM", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Process.Start(_bwd2.LogFilePath);
        }

        // 문 열었을 때 앞 뒤로 명령을 보내야 한다.
        private void _rf_AlarmStateChanged(object s, int alarmIndex, bool alarmed, string alarmMessage)
        {
            if (alarmIndex == 12) // 도어 오픈 알람
            {
                if (alarmed)
                {
                    _fwd1.SendCommand((int)CMD.RequestPause);
                    _bwd1.SendCommand((int)CMD.RequestPause);
                    _fwd2.SendCommand((int)CMD.RequestPause);
                    _bwd2.SendCommand((int)CMD.RequestPause);
                }
                else
                {
                    _fwd1.SendCommand((int)CMD.ResumeOperation);
                    _bwd1.SendCommand((int)CMD.ResumeOperation);
                    _fwd2.SendCommand((int)CMD.ResumeOperation);
                    _bwd2.SendCommand((int)CMD.ResumeOperation);
                }
            }
        }

    }
}
