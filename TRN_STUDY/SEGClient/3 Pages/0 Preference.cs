using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Windows.Forms;

using TsmReference;

namespace TSMClientForSEG
{
    public partial class Preference : UserControl
    {
        public event TEvent<object> SettingsSaved;

        private void OnSettingsSaved(bool changed)
        {
            SettingsSaved?.BeginInvoke(this, changed, new AsyncCallback(SettingsSavedCallback), null);
        }
        private void SettingsSavedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<object>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public Preference()
        {
            InitializeComponent();

            Dock = DockStyle.Fill;

            InitializeUI();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            groupBox1.Location = GetGroupBox1Location();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            groupBox1.Location = GetGroupBox1Location();
        }

        private Point GetGroupBox1Location()
        {
            var left = (int)Math.Round((panel1.Width - groupBox1.Width) * 0.5m);
            var top = (int)Math.Round((panel1.Height - groupBox1.Height) * 0.5m);

            return new Point(left, top);
        }

        private async void tButton1_Click(object sender, EventArgs e)
        {
            var res = await MsgBox2.ShowDialogAsync(this, "TSM", "저장하시겠습니까?", "YES", "NO");
            if (res == "YES")
            {
                SaveSettings();
            }
        }

        private void InitializeUI()
        {
            txtPort.Value = SV.Get.Port;
            txtEquipmentName.Text = SV.Get.EquipmentName;
            nbxRetryNumber.Value = SV.Get.RetryNumber;
            nbxRetryInterval.Value = SV.Get.RetryInterval;
            nbxSameJobDelayTime.Value = SV.Get.SameJobDelayTime;
        }

        public void SaveSettings()
        {
            var changed = false;

            if (SV.Get.Port != (int)txtPort.Value)
            {
                SV.Get.Port = (int)txtPort.Value;
                changed = true;
            }
            if (SV.Get.EquipmentName != txtEquipmentName.Text)
            {
                SV.Get.EquipmentName = txtEquipmentName.Text;
                changed = true;
            }
            if (SV.Get.RetryNumber != (int)nbxRetryNumber.Value)
            {
                SV.Get.RetryNumber = (int)nbxRetryNumber.Value;
                changed = true;
            }
            if (SV.Get.RetryInterval != (int)nbxRetryInterval.Value)
            {
                SV.Get.RetryInterval = (int)nbxRetryInterval.Value;
                changed = true;
            }
            if(SV.Get.SameJobDelayTime != (int)nbxSameJobDelayTime.Value)
            {
                SV.Get.SameJobDelayTime = (int)nbxSameJobDelayTime.Value;
                changed = true;
            }
            SV.Set();

            OnSettingsSaved(changed);
        }
    }
}
