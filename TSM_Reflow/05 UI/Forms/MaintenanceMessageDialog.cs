using System;
using System.Drawing;
using System.Windows.Forms;

namespace TSM_Reflow
{
    /// <summary>
    /// 적색 글자의 유지 보수 메시지 팝업창.
    /// </summary>
    public partial class UiMaintenanceMessageDialog : Form
    {
        private int _FontSize = 15;

        private Main _Main;

        private string _MaintenanceMsg = "";

        public UiMaintenanceMessageDialog(Main main)
        {
            InitializeComponent();
            this._Main = main;
            this.ForeColor = Color.DarkRed;
            this.Text = PREF.Get().Language == Main.LANGUAGE_TYPE_KOREAN ? "유지 보수 메시지" : "Maintenance Message";
        }

        public void SetText(string msg)
        {
            _MaintenanceMsg = msg.Trim();
            textError.Text = _MaintenanceMsg;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool ret = base.ProcessCmdKey(ref msg, keyData);
            if (!ret)
            {
                if (keyData == (Keys.Enter) || keyData == (Keys.Escape))
                {
                    this.DialogResult = DialogResult.Cancel;

                    return true;
                }
                else if (keyData == (Keys.F1))
                {
                    Main.ShowDialog_Help(7);
                }
            }
            return ret;
        }

        public void SetFontSize(int size)
        {
            if (size >= 10)
            {
                _FontSize = size;
            }
            this.textError.Font = new System.Drawing.Font("맑은 고딕", _FontSize, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
        }

        private void uiBtnIncFontSize_Click(object sender, EventArgs e)
        {
            if (_FontSize <= 150)
            {
                _FontSize += 4;
                this.textError.Font = new System.Drawing.Font("맑은 고딕", _FontSize, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));

            }
        }

        private void uiBtnDecFontSize_Click(object sender, EventArgs e)
        {
            if (_FontSize >= 10)
            {
                _FontSize -= 4;
                this.textError.Font = new System.Drawing.Font("맑은 고딕", _FontSize, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            }
        }

        private void uiMaintenanceMessageDialog_FormClosing(object sender, FormClosingEventArgs e)
        {
            PREF.Get().SetErrorDialogFontSize = _FontSize;
            PREF.Get().SetErrorDialogSize = this.Size;
            PREF.Get().SetErrorDialogLoction = this.Location;
        }

        private void uiMaintenanceMessageDialog_Shown(object sender, EventArgs e)
        {
            SetFontSize(PREF.Get().SetErrorDialogFontSize);
            Size = PREF.Get().SetErrorDialogSize;

            Point location = PREF.Get().SetErrorDialogLoction;

            if (Screen.PrimaryScreen.WorkingArea.Size.Width < location.X || location.X < 0)
            {
                location.X = Screen.PrimaryScreen.WorkingArea.Size.Width / 2;
            }
            if (Screen.PrimaryScreen.WorkingArea.Size.Height < location.Y || location.Y < 0)
            {
                location.Y = Screen.PrimaryScreen.WorkingArea.Size.Height / 2;
            }
            Location = location;

            labelFont.Text = Langs.FONT_SIZE;
            buttonClose.Text = Langs.BUTTON_CLOSE;
            buttonClose.Focus();
        }

        private void uiBtnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

    }
}
