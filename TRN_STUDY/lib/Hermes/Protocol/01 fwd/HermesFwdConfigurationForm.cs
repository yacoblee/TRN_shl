using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace HermesLib.Forms
{
    public partial class HermesFwdConfigurationForm : Form
    {
        private FwdConfiguration _cfg;

        public HermesFwdConfigurationForm(FwdConfiguration cfg)
        {
            InitializeComponent();

            _cfg = cfg;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            txtIp.Text = _cfg.IP;
            numPort.Value = _cfg.Port;
            numCheckAliveInterval.Value = _cfg.CheckAliveInterval;
            numCheckAliveTimeout.Value = _cfg.CheckAliveTimeout;
            numLaneId.Value = _cfg.LaneId;
            txtMachineId.Text = _cfg.MachineId;
            txtVersion.Text = _cfg.Version;

            chkActivateBoardForecast.Checked = _cfg.FeatureBoardForecast;
            chkActivateCheckAliveResponse.Checked = _cfg.FeatureCheckAliveResponse;
            chkActivateSendBoardInfo.Checked = _cfg.FeatureSendBoardInfo;
            chkUseQueryBoardInfo.Checked = _cfg.FeatureQueryBoardInfo;
            chkActivateCommand.Checked = _cfg.FeatureCommand;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Would you like to configure this?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
                return;

            _cfg.IP = txtIp.Text;
            _cfg.Port = (int)numPort.Value;
            _cfg.CheckAliveInterval = (int)numCheckAliveInterval.Value;
            _cfg.CheckAliveTimeout = (int)numCheckAliveTimeout.Value;
            _cfg.LaneId = (int)numLaneId.Value;
            _cfg.MachineId = txtMachineId.Text;
            _cfg.Version = txtVersion.Text;

            _cfg.FeatureBoardForecast = chkActivateBoardForecast.Checked;
            _cfg.FeatureCheckAliveResponse = chkActivateCheckAliveResponse.Checked;
            _cfg.FeatureSendBoardInfo = chkActivateSendBoardInfo.Checked;
            _cfg.FeatureQueryBoardInfo = chkUseQueryBoardInfo.Checked;
            _cfg.FeatureCommand= chkActivateCommand.Checked;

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
