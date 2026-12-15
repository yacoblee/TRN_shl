using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;

namespace RegulatorPressureMonitor
{
    public partial class RegulatorPressureView : UserControl
    {
        #region Event
        public event TEvent<int, bool> LimitExceededChanged;

        protected virtual void OnLimitExceededChanged(bool isLimitExceeded)
        {
            if (IsLimitExceeded != isLimitExceeded)
            {
                IsLimitExceeded = isLimitExceeded;
                LimitExceededChanged?.Invoke(this, ID, isLimitExceeded);
            }
        }
        #endregion

        #region Field
        public int ID { get; set; }
        public bool? IsLimitExceeded { get; set; }
        public bool IsReady { get; set; }
        public bool? IsConnected { get; set; }

        private IRegulatorMonitor _main;
        public decimal Pv { get; set; } = -1;
        public decimal Ucl { get; set; } = -1;
        public decimal Lcl { get; set; } = -1;

        private System.Timers.Timer _ReadyTimer;

        private System.Timers.Timer _LogWritingTimer;
        #endregion

        public RegulatorPressureView(int id, IRegulatorMonitor main)
        {
            InitializeComponent();

            _main = main;
            ID = id;

            if (_ReadyTimer == null)
            {
                _ReadyTimer = new System.Timers.Timer(5000) { AutoReset = false };
                _ReadyTimer.Elapsed += _ReadyTimer_Elapsed;
            }

            lblName.Text = CFG.Get.Names[ID];
            lblPv.Text = $"{0.ToString($"F{(ID == 2 || ID == 3 ? 1 : 0)}")} [kpa]";
            lblUcl.Text = $"{CFG.Get.Ucls[ID].ToString($"F{(ID == 2 || ID == 3 ? 1 : 0)}")} [kpa]";
            lblLcl.Text = $"{CFG.Get.Lcls[ID].ToString($"F{(ID == 2 || ID == 3 ? 1 : 0)}")} [kpa]";

            ChangeLogWritingInterval(CFG.Get.LogInterval);

            Debugs.Get.Regulator[ID].Info($"[BEGIN] {CFG.Get.Names[ID]}");
        }

        public new void Dispose()
        {
            base.Dispose();

            if (_ReadyTimer != null)
            {
                _ReadyTimer.Stop();
                _ReadyTimer.Elapsed -= _ReadyTimer_Elapsed;
                _ReadyTimer.Dispose();
                _ReadyTimer = null;
            }
            DisposeLogWritingTimer();
        }

        private void _ReadyTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            IsReady = true;
        }

        #region log writing timer
        private void InitLogWritingTimer(decimal interval)
        {
            if (interval <= 0)
            {
                return;
            }
            if (_LogWritingTimer == null)
            {
                _LogWritingTimer = new System.Timers.Timer((double) interval * 1000);
                _LogWritingTimer.Elapsed += LogWritingTimer_Elapsed;
                _LogWritingTimer.Start();
            }
        }

        private void DisposeLogWritingTimer()
        {
            if (_LogWritingTimer != null)
            {
                _LogWritingTimer.Stop();
                _LogWritingTimer.Elapsed -= LogWritingTimer_Elapsed;
                _LogWritingTimer.Dispose();
                _LogWritingTimer = null;
            }
        }

        private void LogWritingTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (IsConnected == true && 0 <= Pv)
            {
                Logs.Get.RegulatorPvs[ID].Info($"PV = {Pv}");
            }
        }

        private void ChangeLogWritingInterval(decimal interval)
        {
            DisposeLogWritingTimer();
            InitLogWritingTimer(interval);
        } 
        #endregion

        #region Event Handler
        private void lblName_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            var dlg = new ValueChangeDialog(ID);

            dlg.Location = lblName.PointToScreen(e.Location);
            dlg.Title = "Name";
            dlg.Value = lblName.Text;

            var res = dlg.ShowDialog();

            if (res == DialogResult.OK)
            {
                CFG.Get.Names[ID] = dlg.Value;
                CFG.Set();

                lblName.Text = CFG.Get.Names[ID];
            }

            dlg.Dispose();
            dlg = null;
        }

        private void lblUcl_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            var dlg = ID == 2 || ID == 3 ? new ValueChangeDialog(ID, true, 1, 0, 1000) : new ValueChangeDialog(ID, true, 0, 0, 1000);

            dlg.Location = lblUcl.PointToScreen(e.Location);
            dlg.Title = lblUclName.Text;
            dlg.Unit = "kpa";
            dlg.Value = lblUcl.Text.Remove("[kpa]").Trim();

            var res = dlg.ShowDialog();

            if (res == DialogResult.OK)
            {
                CFG.Get.Ucls[ID] = dlg.Value.ToDecimal();
                CFG.Set();

                _main?.WriteUcl(ID, CFG.Get.Ucls[ID]);
            }

            dlg.Dispose();
        }

        private void lblLcl_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            var dlg = ID == 2 || ID == 3 ? new ValueChangeDialog(ID, true, 1, 0, 1000) : new ValueChangeDialog(ID, true, 0, 0, 1000);

            dlg.Location = lblLcl.PointToScreen(e.Location);
            dlg.Title = lblLclName.Text;
            dlg.Unit = "kpa";
            dlg.Value = lblLcl.Text.Remove("[kpa]").Trim();

            var res = dlg.ShowDialog();

            if (res == DialogResult.OK)
            {
                CFG.Get.Lcls[ID] = dlg.Value.ToDecimal();
                CFG.Set();

                _main?.WriteLcl(ID, CFG.Get.Lcls[ID]);
            }

            dlg.Dispose();
        }

        private void btnShowLog_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("baretail.exe", Logs.Get.RegulatorPvs[ID].GetLogFilePath());
            }
            catch (Exception ex)
            {
                Debugs.Get.Regulator[ID].Error(ex);
                MsgBox2.Show(null, "ERROR", ex.ToJson(), "OK");
            }
        }
        #endregion

        private void CheckPvError(decimal value)
        {
            var ucl = CFG.Get.Ucls[ID];
            var lcl = CFG.Get.Lcls[ID];

            if (lcl <= value && value <= ucl)
            {
                if (!IsReady) _ReadyTimer.Start();

                lblPv.BackColor = Color.White;

                OnLimitExceededChanged(false);
            }
            else
            {
                if (!IsReady) _ReadyTimer.Stop();

                if (IsReady)
                {
                    lblPv.BackColor = Color.Pink;

                    OnLimitExceededChanged(true);
                }
            }
        }

        public void UpdatePv(decimal value)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdatePv(value)));
                return;
            }

            if (Pv != value)
            {
                Pv = value;

                lblPv.Text = $"{value.ToString($"F{(ID == 2 || ID == 3 ? 1 : 0)}")} [kpa]";

                CheckPvError(value);

                Debugs.Get.Regulator[ID].Info($"PV = {value}");
            }

        }

        public void UpdateUcl(decimal value)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateUcl(value)));
                return;
            }
            if (Ucl != value)
            {
                Ucl = value;
                IsReady = false;

                lblUcl.Text = $"{value.ToString($"F{(ID == 2 || ID == 3 ? 1 : 0)}")} [kpa]";
                CFG.Get.Ucls[ID] = value;

                CheckPvError(Pv);

                Debugs.Get.Regulator[ID].Info($"UCL = {value}");
            }
        }

        public void UpdateLcl(decimal value)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateLcl(value)));
                return;
            }
            if (Lcl != value)
            {
                Lcl = value;
                IsReady = false;

                lblLcl.Text = $"{value.ToString($"F{(ID == 2 || ID == 3 ? 1 : 0)}")} [kpa]";
                CFG.Get.Lcls[ID] = value;

                CheckPvError(Pv);

                Debugs.Get.Regulator[ID].Info($"LCL = {value}");
            }
        }

    }
}
