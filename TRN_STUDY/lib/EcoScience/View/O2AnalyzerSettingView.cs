using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using EcoScience.Languages;
using EcoScience.Model;
using TsmReference;

namespace EcoScience.View
{
    public partial class O2AnalyzerSettingView : Form
    {
        private O2Analyzer _o2Analyzer;

        public O2AnalyzerSettingView(O2Analyzer o2Analyzer)
        {
            InitializeComponent();

            _o2Analyzer = o2Analyzer;

            InitializeLanguages();
            InitializeUi();
        }

        private void InitializeLanguages()
        {
            if (Langs.Culture != _o2Analyzer.Culture) { Langs.Culture = _o2Analyzer.Culture; }

            this.Text = Langs.Settings;
            btnOk.Text = Langs.OK;
            btnCancel.Text = Langs.Cancel;

            lblPortName.Text = Langs.PortName;
            LblPassword.Text = Langs.Password;

            lblLogInterval.Text = Langs.LogSaveInterval;
            lblAtmosphereIntervalUnit.Text = Langs.Seconds;
        }

        private void InitializeUi()
        {
            cmbPortName.Text = _o2Analyzer.PortName;
            TxtPassword.Text = _o2Analyzer.Password;
            numAtmosphereLogInterval.Value = _o2Analyzer.LogSaveInterval;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (DialogResult.OK == MessageBox.Show(Langs.WouldYouLikeToApplySettings, "TSM", MessageBoxButtons.OKCancel, MessageBoxIcon.Question))
            {
                _o2Analyzer.PortName = cmbPortName.Text;
                _o2Analyzer.Password = TxtPassword.Text;
                _o2Analyzer.LogSaveInterval = (int)numAtmosphereLogInterval.Value;
                _o2Analyzer.Save();
                Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cmbPortName_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void cmbPortName_DropDown(object sender, EventArgs e)
        {
            cmbPortName.Items.Clear();
            cmbPortName.Items.AddRange(SerialPort.GetPortNames());
        }
    }
}
