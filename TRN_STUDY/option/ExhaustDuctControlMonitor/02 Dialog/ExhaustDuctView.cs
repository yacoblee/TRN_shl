using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;

namespace ExhaustDuctControl
{
    public partial class ExhaustDuctView : UserControl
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

        #region field
        public int ID { get; set; }
        public bool? IsLimitExceeded { get; set; }
        public bool IsReady { get; set; }
        public bool? IsConnected { get; set; }

        public string Password { get; set; } = "0000";

        private IExhaustDuctControlMain _main;
        public decimal Pv { get; set; } = -1;
        public decimal Ucl { get; set; } = -1;
        public decimal Lcl { get; set; } = -1;
        public decimal OpeningDegreePv { get; set; } = -1;
        public decimal OpeningDegreeSv { get; set; } = -1;
        public decimal StartSpeed { get; set; } = -1;
        public decimal MaxSpeed { get; set; } = -1;
        public decimal AccelerationTime { get; set; } = -1;
        public decimal DecelerationTime { get; set; } = -1;

        private System.Timers.Timer _ReadyTimer;
        private System.Timers.Timer _LogWritingTimer;

        #endregion

        public ExhaustDuctView(int id, IExhaustDuctControlMain main)
        {
            InitializeComponent();

            _main = main;
            ID = id;

            if (_ReadyTimer == null)
            {
                _ReadyTimer = new System.Timers.Timer(5000) { AutoReset = false };
                _ReadyTimer.Elapsed += _ReadyTimer_Elapsed;
            }

            lblTitle.Text = $"{CFG.Get.Titles[ID]}";
            lblValue1.Text = $"0 [pa]";
            lblValue2.Text = $"{CFG.Get.DuctPressureUcls[ID]:F0} [pa]";
            lblValue3.Text = $"{CFG.Get.DuctPressureLcls[ID]:F0} [pa]";

            lblValue4.Text = $"0 [%]";
            lblValue5.Text = $"{CFG.Get.DuctOpeningDegreeSvs[ID]:F0} [%]";
            lblValue6.Text = $"{CFG.Get.DuctStartSpeeds[ID]:F0}";
            lblValue7.Text = $"{CFG.Get.DuctMaxSpeeds[ID]:F0}";
            lblValue8.Text = $"{CFG.Get.DuctAccelerationTimes[ID]:F0} [ms]";
            lblValue9.Text = $"{CFG.Get.DuctDecelerationTimes[ID]:F0} [ms]";

            ChangeLogWritingInterval(CFG.Get.LogInterval);

            Debugs.Get.Duct[ID].Info($"[BEGIN] {CFG.Get.Titles[ID]}");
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
                Logs.Get.DuctPvs[ID].Info($"PV = {Pv}");
            }
        }

        private void ChangeLogWritingInterval(decimal interval)
        {
            DisposeLogWritingTimer();
            InitLogWritingTimer(interval);
        }
        #endregion

        #region event handler
        private void lblTitle_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            using (var dlg = new ValueChangeDialog(ID))
            {
                dlg.Title = "Title";
                dlg.Value = lblTitle.Text;
                dlg.Location = lblTitle.PointToScreen(e.Location);

                var res = dlg.ShowDialog();

                if (res == DialogResult.OK)
                {
                    CFG.Get.Titles[ID] = dlg.Value;
                    CFG.Set();

                    lblTitle.Text = $"{CFG.Get.Titles[ID]}";
                }
            }
        }

        private void lblValue2_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            using (var dlg = new ValueChangeDialog(ID, true, 0, 0, 100))
            {
                dlg.Title = lblName2.Text;
                dlg.Value = lblValue2.Text.Remove("[pa]").Trim();
                dlg.Unit = "pa";
                dlg.Location = lblValue2.PointToScreen(e.Location);

                var res = dlg.ShowDialog();

                if (res == DialogResult.OK)
                {
                    CFG.Get.DuctPressureUcls[ID] = dlg.Value.ToDecimal();
                    CFG.Set();

                    _main?.WritePressureUcl(ID, CFG.Get.DuctPressureUcls[ID]);
                }
            }
        }

        private void lblValue3_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            using (var dlg = new ValueChangeDialog(ID, true, 0, 0, 100))
            {
                dlg.Title = lblName3.Text;
                dlg.Value = lblValue3.Text.Remove("[pa]").Trim();
                dlg.Unit = "pa";
                dlg.Location = lblValue3.PointToScreen(e.Location);

                var res = dlg.ShowDialog();

                if (res == DialogResult.OK)
                {
                    CFG.Get.DuctPressureLcls[ID] = dlg.Value.ToDecimal();
                    CFG.Set();

                    _main?.WritePressureLcl(ID, CFG.Get.DuctPressureLcls[ID]);
                }
            }
        }

        private void lblValue5_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            using (var dlg = new ValueChangeDialog(ID, true, 0, 0, 100))
            {
                dlg.Title = lblName5.Text;
                dlg.Value = lblValue5.Text.Remove("[%]").Trim();
                dlg.Unit = "%";
                dlg.Location = lblValue5.PointToScreen(e.Location);

                var res = dlg.ShowDialog();

                if (res == DialogResult.OK)
                {
                    CFG.Get.DuctOpeningDegreeSvs[ID] = dlg.Value.ToDecimal();
                    CFG.Set();

                    _main?.WriteDuctOpeningDegreeSv(ID, CFG.Get.DuctOpeningDegreeSvs[ID]);
                }
            }
        }

        private void lblValue6_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            var pwd = new PasswordDialog(Password);
            pwd.Location = lblValue6.PointToScreen(e.Location);

            if (pwd.ShowDialog(this) == DialogResult.Cancel)
                return;

            using (var dlg = new ValueChangeDialog(ID, true, 0, 0, 500))
            {
                dlg.Title = lblName6.Text;
                dlg.Value = lblValue6.Text.Trim();

                dlg.Location = lblValue6.PointToScreen(e.Location);

                var res = dlg.ShowDialog();

                if (res == DialogResult.OK)
                {
                    CFG.Get.DuctStartSpeeds[ID] = dlg.Value.ToDecimal();
                    CFG.Set();

                    _main?.WriteDuctStartSpeed(ID, CFG.Get.DuctStartSpeeds[ID]);
                }
            }
        }

        private void lblValue7_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            using (var pwd = new PasswordDialog(Password))
            {
                pwd.Location = lblValue7.PointToScreen(e.Location);

                if (pwd.ShowDialog() == DialogResult.Cancel)
                    return;
            }

            using (var dlg = new ValueChangeDialog(ID, true, 0, 0, 500))
            {
                dlg.Title = lblName7.Text;
                dlg.Value = lblValue7.Text.Trim();
                dlg.Location = lblValue7.PointToScreen(e.Location);

                var res = dlg.ShowDialog();

                if (res == DialogResult.OK)
                {
                    CFG.Get.DuctMaxSpeeds[ID] = dlg.Value.ToDecimal();
                    CFG.Set();

                    _main?.WriteDuctMaxSpeed(ID, CFG.Get.DuctMaxSpeeds[ID]);
                }
            }
        }

        private void lblValue8_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            var pwd = new PasswordDialog(Password);
            pwd.Location = lblValue8.PointToScreen(e.Location);

            if (pwd.ShowDialog(this) == DialogResult.Cancel)
                return;

            using (var dlg = new ValueChangeDialog(ID, true, 0, 0, 500))
            {
                dlg.Title = lblName8.Text;
                dlg.Value = lblValue8.Text.Remove("[ms]").Trim();
                dlg.Unit = "ms";
                dlg.Location = lblValue8.PointToScreen(e.Location);

                var res = dlg.ShowDialog();

                if (res == DialogResult.OK)
                {
                    CFG.Get.DuctAccelerationTimes[ID] = dlg.Value.ToDecimal();
                    CFG.Set();

                    _main?.WriteDuctAccelerationTime(ID, CFG.Get.DuctAccelerationTimes[ID]);
                }
            }
        }

        private void lblValue9_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            var pwd = new PasswordDialog(Password);
            pwd.Location = lblValue9.PointToScreen(e.Location);

            if (pwd.ShowDialog(this) == DialogResult.Cancel)
                return;

            using (var dlg = new ValueChangeDialog(ID, true, 0, 0, 500))
            {
                dlg.Title = lblName9.Text;
                dlg.Value = lblValue9.Text.Remove("[ms]").Trim();
                dlg.Unit = "ms";
                dlg.Location = lblValue9.PointToScreen(e.Location);

                var res = dlg.ShowDialog();

                if (res == DialogResult.OK)
                {
                    CFG.Get.DuctDecelerationTimes[ID] = dlg.Value.ToDecimal();
                    CFG.Set();

                    _main?.WriteDuctDecelerationTime(ID, CFG.Get.DuctDecelerationTimes[ID]);
                }
            }
        }

        private void btnReturnOrigin_Click(object sender, EventArgs e)
        {
            _main?.WriteReturnOrigin(ID);
        }

        private void btnResetAlarm_Click(object sender, EventArgs e)
        {
            _main?.WriteResetAlarm(ID);
        }

        private void btnShowLog_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("baretail.exe", Logs.Get.DuctPvs[ID].GetLogFilePath());
            }
            catch (Exception ex)
            {
                Debugs.Get.Duct[ID].Error(ex);
                MsgBox2.Show(null, "ERROR", ex.ToJson(), "OK");
            }
        }
        #endregion

        private void CheckLimitError(decimal pv)
        {
            // spec in
            if (CFG.Get.DuctPressureLcls[ID] <= pv && pv <= CFG.Get.DuctPressureUcls[ID])
            {
                if (!IsReady) _ReadyTimer.Start();

                lblValue1.BackColor = Color.White;

                OnLimitExceededChanged(false);
            }
            // spec out
            else
            {
                if (!IsReady) _ReadyTimer.Stop();

                if (IsReady)
                {
                    lblValue1.BackColor = Color.Pink;

                    OnLimitExceededChanged(true);
                }
            }
        }

        public void UpdatePressurePv(decimal pv)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdatePressurePv(pv)));
                return;
            }
            if (Pv != pv)
            {
                Pv = pv;

                //if (pv > 2000)
                //{
                //    lblValue1.Text = "0 [pa]";
                //}
                //else
                //{
                lblValue1.Text = $"{pv:F0} [pa]";
                //}

                CheckLimitError(pv);

                Debugs.Get.Duct[ID].Info($"PV = {pv}");
            }
        }

        public void UpdatePressureUcl(decimal value)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdatePressureUcl(value)));
                return;
            }
            if (Ucl == value)
            {
                return;
            }
            Ucl = value;
            IsReady = false;

            lblValue2.Text = $"{value:F0} [pa]";
            CFG.Get.DuctPressureUcls[ID] = value;

            CheckLimitError(Pv);

            Debugs.Get.Duct[ID].Info($"UCL = {Ucl}");
        }

        public void UpdatePressureLcl(decimal value)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdatePressureLcl(value)));
                return;
            }
            if (Lcl == value)
            {
                return;
            }
            Lcl = value;
            IsReady = false;

            lblValue3.Text = $"{value:F0} [pa]";
            CFG.Get.DuctPressureLcls[ID] = value;

            CheckLimitError(Pv);

            Debugs.Get.Duct[ID].Info($"LCL = {Lcl}");
        }

        public void UpdateOpeningDegreePv(decimal pv)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateOpeningDegreePv(pv)));
                return;
            }
            if (OpeningDegreePv == pv)
            {
                return;
            }
            OpeningDegreePv = pv;

            lblValue4.Text = $"{pv:F0} [%]";

            if (pv != CFG.Get.DuctOpeningDegreeSvs[ID])
            {
                lblValue4.BackColor = Color.Pink;
            }
            else
            {
                lblValue4.BackColor = Color.White;
            }

            Debugs.Get.Duct[ID].Info($"Duct Degree PV = {pv}");
        }

        public void UpdateOpeningDegreeSv(decimal value)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateOpeningDegreeSv(value)));
                return;
            }
            if (OpeningDegreeSv == value)
            {
                return;
            }
            OpeningDegreeSv = value;

            lblValue5.Text = $"{value:F0} [%]";
            CFG.Get.DuctOpeningDegreeSvs[ID] = value;

            Debugs.Get.Duct[ID].Info($"Duct Degree SV = {value}");
        }

        public void UpdateStartSpeed(decimal value)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateStartSpeed(value)));
                return;
            }
            if (StartSpeed == value)
            {
                return;
            }
            StartSpeed = value;

            lblValue6.Text = $"{value:F0}";
            CFG.Get.DuctStartSpeeds[ID] = value;

            Debugs.Get.Duct[ID].Info($"Start Speed = {value}");
        }

        public void UpdateMaxSpeed(decimal value)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateMaxSpeed(value)));
                return;
            }
            if (MaxSpeed == value)
            {
                return;
            }
            MaxSpeed = value;

            lblValue7.Text = $"{value:F0}";
            CFG.Get.DuctMaxSpeeds[ID] = value;

            Debugs.Get.Duct[ID].Info($"Max Speed = {value}");
        }

        public void UpdateAccelerationTime(decimal value)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateAccelerationTime(value)));
                return;
            }
            if (AccelerationTime == value)
            {
                return;
            }
            AccelerationTime = value;

            lblValue8.Text = $"{value:F0} [ms]";
            CFG.Get.DuctAccelerationTimes[ID] = value;

            Debugs.Get.Duct[ID].Info($"Acceleration Time = {value}");
        }

        public void UpdateDecelerationTime(decimal value)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateDecelerationTime(value)));
                return;
            }
            if (DecelerationTime == value)
            {
                return;
            }
            DecelerationTime = value;

            lblValue9.Text = $"{value:F0} [ms]";
            CFG.Get.DuctDecelerationTimes[ID] = value;

            Debugs.Get.Duct[ID].Info($"Deceleration Time = {value}");
        }

    }
}
