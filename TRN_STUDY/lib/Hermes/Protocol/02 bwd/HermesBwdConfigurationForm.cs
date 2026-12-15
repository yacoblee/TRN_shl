using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using TsmReference;

namespace HermesLib.Forms
{
    public partial class HermesBwdConfigurationForm : Form
    {
        private BwdConfiguration _cfg;

        public HermesBwdConfigurationForm(BwdConfiguration cfg)
        {
            InitializeComponent();

            _cfg = cfg;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            numPort.Value = _cfg.Port;
            numCheckAliveInterval.Value = _cfg.CheckAliveInterval;
            numCheckAliveTimeout.Value = _cfg.CheckAliveTimeout;
            numLaneId.Value = _cfg.LaneId;
            txtMachineId.Text = _cfg.MachineId;
            txtVersion.Text = _cfg.Version;

            chkUseCheckAliveResponse.Checked = _cfg.FeatureCheckAliveResponse;
            chkUseBoardForecast.Checked = _cfg.FeatureBoardForecast;
            chkUseQueryBoardInfo.Checked = _cfg.FeatureQueryBoardInfo;
            chkUseSendBoardInfo.Checked = _cfg.FeatureSendBoardInfo;
            chkUseCommand.Checked = _cfg.FeatureCommand;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Would you like to configure this?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
                return;

            _cfg.Port = numPort.Value.ToInt();
            _cfg.CheckAliveInterval = numCheckAliveInterval.Value.ToInt();
            _cfg.CheckAliveTimeout = numCheckAliveTimeout.Value.ToInt();
            _cfg.LaneId = numLaneId.Value.ToInt();
            _cfg.MachineId = txtMachineId.Text;
            _cfg.Version = txtVersion.Text;

            _cfg.FeatureCheckAliveResponse = chkUseCheckAliveResponse.Checked;
            _cfg.FeatureBoardForecast = chkUseBoardForecast.Checked;
            _cfg.FeatureQueryBoardInfo = chkUseQueryBoardInfo.Checked;
            _cfg.FeatureSendBoardInfo = chkUseSendBoardInfo.Checked;
            _cfg.FeatureCommand = chkUseCommand.Checked;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
