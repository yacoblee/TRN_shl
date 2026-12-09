using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference.UserControls;
using TsmReference;

namespace DaumoEcMonitorMotors.Dialog
{
    public partial class ViewStatus : UserControl
    {
        private TNameValueView[] _nameValueViews;

        public ViewStatus()
        {
            InitializeComponent();

            if (CFG.Get.NameMotors == null || CFG.Get.NameMotors.Length != 32)
            {
                CFG.Get.NameMotors = new string[32];
            }

            _nameValueViews = new TNameValueView[32];
            for (int i = 0; i < 32; i++)
            {
                _nameValueViews[i] = new TNameValueView();
                _nameValueViews[i].ID = i;
                _nameValueViews[i].Visible = i < CFG.Get.CountMotor;
                _nameValueViews[i].ItemName = CFG.Get.NameMotors[i] ?? $"Motor {i + 1}";
                _nameValueViews[i].ItemValue = "0 A";
                _nameValueViews[i].Margin = new Padding(0);
                _nameValueViews[i].Dock = DockStyle.Fill;

                _nameValueViews[i].NameEditCompleted += ViewStatus_NameEditCompleted;
                
                _nameValueViews[i].EditName(false);

                tableLayoutPanel1.Controls.Add(_nameValueViews[i], 0, i);
            }
        }

        private void ViewStatus_NameEditCompleted(object s, int id)
        {
            var nextId = id + 1;
            if (nextId < _nameValueViews.Length)
            {
                _nameValueViews[nextId].FocusName();
            }
        }

        public void SaveItemNames()
        {
            for (int i = 0; i < 32; i++)
            {
                CFG.Get.NameMotors[i] = _nameValueViews[i].ItemName;
            }
        }

        public void SetDataCount(int count)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetDataCount(count)));
                return;
            }
            for (int i = 0; i < 32; i++)
            {
                _nameValueViews[i].Visible = i < count;
            }
        }

        public void SetValue(int i, double value)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetValue(i, value)));
                return;
            }
            _nameValueViews[i].ItemValue = $"{value:0.0} A";
        }

        private void chkEditNames_CheckedChanged(object sender, EventArgs e)
        {
            if (chkEditNames.Checked)
            {
                foreach (var item in _nameValueViews)
                {
                    item.EditName(true);
                }
            }
            else
            {
                foreach (var item in _nameValueViews)
                {
                    item.EditName(false);
                    
                }
                CFG.Get.NameMotors = _nameValueViews.Select(x => x.ItemName).ToArray();
                CFG.Set();
            }
        }
    }
}
