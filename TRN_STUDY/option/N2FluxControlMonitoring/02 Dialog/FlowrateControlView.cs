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

namespace N2FlowrateControl
{
    public partial class FlowrateControlView : UserControl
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

        private IFlowrateControl _main;

        public decimal Pv { get; set; } = -1;

        public decimal Sv { get; set; } = -1;

        public decimal Ucl { get; set; } = -1;

        public decimal Lcl { get; set; } = -1;

        private System.Timers.Timer _ReadyTimer;
        private System.Timers.Timer _LogWritingTimer;
        #endregion

        public FlowrateControlView(int id, IFlowrateControl main)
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

            lblPv.Text = $"{0.ToString($"F0")} [L/min]";
            lblSv.Text = $"{CFG.Get.Svs[ID].ToString($"F0")} [L/min]";
            lblUcl.Text = $"(+) {CFG.Get.Ucls[ID].ToString($"F0")} [L/min]";
            lblLcl.Text = $"(-) {CFG.Get.Lcls[ID].ToString($"F0")} [L/min]";

            ChangeLogWritingInterval(CFG.Get.LogInterval);

            Debugs.Get.Flowrate[ID].Info($"[BEGIN] {CFG.Get.Names[ID]}");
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
                Logs.Get.FlowratePvs[ID].Info($"PV = {Pv}");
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

        private void lblSv_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            var dlg = new ValueChangeDialog(ID, true, 0, 0, 200);

            dlg.Location = lblSv.PointToScreen(e.Location);
            dlg.Title = lblSvName.Text;
            dlg.Unit = "L/min";
            dlg.Value = lblSv.Text.Remove("[L/min]").Trim();

            var res = dlg.ShowDialog();

            if (res == DialogResult.OK)
            {
                CFG.Get.Svs[ID] = dlg.Value.ToDecimal();
                CFG.Set();

                _main?.WriteSv(ID, CFG.Get.Svs[ID]);
            }

            dlg.Dispose();
            dlg = null;
        }

        private void lblUcl_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            var dlg = new ValueChangeDialog(ID, true, 0, 1, 10);

            dlg.Location = lblUcl.PointToScreen(e.Location);
            dlg.Title = lblUclName.Text;
            dlg.Unit = "L/min";
            dlg.Value = lblUcl.Text.Remove("(+)").Remove("[L/min]").Trim();

            var res = dlg.ShowDialog();

            if (res == DialogResult.OK)
            {
                CFG.Get.Ucls[ID] = dlg.Value.ToDecimal();
                CFG.Set();

                _main?.WriteUcl(ID, CFG.Get.Ucls[ID]);
            }


            dlg.Dispose();
            dlg = null;
        }

        private void lblLcl_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            var dlg = new ValueChangeDialog(ID, true, 0, 1, 10);

            dlg.Location = lblLcl.PointToScreen(e.Location);
            dlg.Title = lblLclName.Text;
            dlg.Unit = "L/min";
            dlg.Value = lblLcl.Text.Remove("(-)").Remove("[L/min]").Trim();

            var res = dlg.ShowDialog();

            if (res == DialogResult.OK)
            {
                CFG.Get.Lcls[ID] = dlg.Value.ToDecimal();
                CFG.Set();

                _main?.WriteLcl(ID, CFG.Get.Lcls[ID]);
            }


            dlg.Dispose();
            dlg = null;
        }

        private void btnShowLog_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("baretail.exe", Logs.Get.FlowratePvs[ID].GetLogFilePath());
            }
            catch (Exception ex)
            {
                Debugs.Get.Flowrate[ID].Error(ex);
                MsgBox2.Show(null, "ERROR", ex.ToJson(), "OK");
            }
        }
        #endregion

        private void CheckPvError(decimal pv)
        {
            var ucl = CFG.Get.Svs[ID] + CFG.Get.Ucls[ID];
            var lcl = CFG.Get.Svs[ID] - CFG.Get.Lcls[ID];

            if (lcl <= pv && pv <= ucl)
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

        public void UpdatePv(decimal pv)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdatePv(pv)));
                return;
            }
            if (Pv != pv)
            {
                Pv = pv;

                lblPv.Text = $"{pv.ToString($"F0")} [L/min]";

                CheckPvError(pv);

                Debugs.Get.Flowrate[ID].Info($"PV = {pv}");
            }
        }

        public void UpdateSv(decimal sv)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateSv(sv)));
                return;
            }
            if (Sv != sv)
            {
                Sv = sv;
                IsReady = false;


                lblSv.Text = $"{sv.ToString($"F0")} [L/min]";

                CFG.Get.Svs[ID] = sv;

                CheckPvError(Pv);

                Debugs.Get.Flowrate[ID].Info($"SV = {sv}");
            }
        }

        public void UpdateUcl(decimal ucl)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateUcl(ucl)));
                return;
            }

            if (Ucl != ucl)
            {
                Ucl = ucl;
                IsReady = false;


                lblUcl.Text = $"(+) {ucl.ToString($"F0")} [L/min]";

                CFG.Get.Ucls[ID] = ucl;

                CheckPvError(Pv);

                Debugs.Get.Flowrate[ID].Info($"UCL = {ucl}");
            }
        }

        public void UpdateLcl(decimal lcl)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateLcl(lcl)));
                return;
            }

            if (Lcl != lcl)
            {
                Lcl = lcl;
                IsReady = false;

                lblLcl.Text = $"(-) {lcl.ToString($"F0")} [L/min]";

                CFG.Get.Lcls[ID] = lcl;

                CheckPvError(Pv);

                Debugs.Get.Flowrate[ID].Info($"LCL = {lcl}");
            }
        }

    }
}
