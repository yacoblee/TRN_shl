using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace TSM_Reflow
{
    public partial class UiSamsungMobileSettingsDialog : Form
    {
        public event TEvent<int, string> Applied;

        public UiSamsungMobileSettingsDialog(int saveIntervalSecond, string savePath)
        {
            InitializeComponent();

            uiSaveIntervalText.Text = saveIntervalSecond.ToString();
            uiSavePathText.Text = savePath;
        }

        private void uiApplyButton_Click(object sender, EventArgs e)
        {
            Applied?.Invoke(this, uiSaveIntervalText.Text.ToInt(), uiSavePathText.Text);
            DialogResult = DialogResult.OK;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var dialog = new FolderBrowserDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                uiSavePathText.Text = dialog.SelectedPath;
            }
        }
    }
}
