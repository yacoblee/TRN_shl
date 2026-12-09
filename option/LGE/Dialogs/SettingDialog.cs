using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LGE
{
    public partial class SettingDialog : Form
    {
        public SettingDialog()
        {
            InitializeComponent();
        }

        protected override void OnLoad( EventArgs e )
        {
            base.OnLoad( e );

            Init();
        }

        private void Init()
        {
            ip.Text = SVAL.Get().IP;
            port.Int = SVAL.Get().PORT;

            aliveInterval.Int = SVAL.Get().AliveInterval / 1000;
            txtTimeoutInterval.Int = SVAL.Get().TimeoutInterval / 1000;
            dirPath.Text = SVAL.Get().RecipeDirPath;

            line.Text = SVAL.Get().Line;
            lane.Text = SVAL.Get().Lane;
            workface.Text = SVAL.Get().Workface;
        }

        private void Apply()
        {
            SVAL.Get().IP = ip.Text;
            SVAL.Get().PORT = port.Int;

            SVAL.Get().AliveInterval = aliveInterval.Int * 1000;
            SVAL.Get().TimeoutInterval = txtTimeoutInterval.Int * 1000;
            SVAL.Get().RecipeDirPath = dirPath.Text;

            SVAL.Get().Line = line.Text;
            SVAL.Get().Lane = lane.Text;
            SVAL.Get().Workface = workface.Text;

            SVAL.Set();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void Cancel()
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnApply_Click( object sender, EventArgs e )
        {
            Apply();
        }

        private void btnCancel_Click( object sender, EventArgs e )
        {
            Cancel();
        }
    }
}
