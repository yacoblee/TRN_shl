using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TSM_Reflow._05_UI.Forms;

using TsmReference;

namespace TSM_Reflow
{
    public partial class AlarmMessageDialog : Form
    {
        public AlarmMessageDialog(Main main)
        {
            this._main = main;
            InitializeComponent();

            // PREF2 옵션에 따라 원인 및 조치 버튼 표시 여부를 결정한다.
            buttonAlarmGuide.Visible = PREF2.Get.UseAlarmGuide;
        }

        //public bool NeedShow(string errorMessage)
        //{
        //        bool show = IsChangeErrors(errorMessage);
        //        _errorMessages = errorMessage;.Replace("\r\n", ",").Trim();
        //        txtErrorMessage.Text = _errorMessages;
        //        return show;
        //}
        public bool NeedShow(string errorMessage)
        {
            if (_errorMessages != errorMessage)
            {
                _errorMessages = errorMessage;

                if (string.IsNullOrEmpty(errorMessage))
                    return false;

                var splited = _errorMessages.SplitLine();
                
                txtErrorMessage.Text = splited.Join(", ");

                return true;
            }

            return false;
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
                _fontSize = size;
            }
            this.txtErrorMessage.Font = new System.Drawing.Font("맑은 고딕", _fontSize, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
        }

        private bool IsChangeErrors(string currentErrorMessages)
        {
            if (_errorMessages.Length == 0 && currentErrorMessages.Length > 0)
            {
                return true;
            }
            if (_errorMessages.Length > 0 && currentErrorMessages.Length > 0)
            {
                //string[] token = _lastErrorMessages.Split(',');
                //string[] token1 = currentErrorMessages.Split('\n');
                //if (token.Length < token1.Length)
                //{
                //    return true;
                //}
                //for (int i = 0; i < token1.Length; i++)
                //{
                //    if (!token.Contains(token1[i].Trim()))
                //    {
                //        return true;
                //    }
                //}
                if (_errorMessages == currentErrorMessages)
                    return true;
            }
            return false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (_fontSize <= 150)
            {
                _fontSize += 4;
                this.txtErrorMessage.Font = new System.Drawing.Font("맑은 고딕", _fontSize, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (_fontSize >= 10)
            {
                _fontSize -= 4;
                this.txtErrorMessage.Font = new System.Drawing.Font("맑은 고딕", _fontSize, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            }
        }

        private void ErrorDialog_FormClosing(object sender, FormClosingEventArgs e)
        {
            PREF.Get().SetErrorDialogFontSize = _fontSize;
            PREF.Get().SetErrorDialogSize = this.Size;
            PREF.Get().SetErrorDialogLoction = this.Location;
        }

        /// <summary>
        /// 기본 포지션 사용.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        //private void ErrorDialog_Shown(object sender, EventArgs e)
        //{
        //    SetFontSize(PREF.Get().SetErrorDialogFontSize);
        //    Size = PREF.Get().SetErrorDialogSize;

        //    Point location = PREF.Get().SetErrorDialogLoction;

        //    //? 원래 가운데로 띄우려고 했음...?
        //    if (Screen.PrimaryScreen.WorkingArea.Size.Width < location.X || location.X < 0)
        //    {
        //        location.X = Screen.PrimaryScreen.WorkingArea.Size.Width / 2;
        //    }
        //    if (Screen.PrimaryScreen.WorkingArea.Size.Height < location.Y || location.Y < 0)
        //    {
        //        location.Y = Screen.PrimaryScreen.WorkingArea.Size.Height / 2;
        //    }
        //    Location = location;

        //    labelFont.Text = Langs.FONT_SIZE;
        //    buttonClose.Text = Langs.BUTTON_CLOSE;
        //    buttonClose.Focus();
        //}

        /// <summary>
        /// 에러창 중앙이동
        /// </summary>
        private void MoveCenterToOwner()
        {
            // Owner가 있으면 Owner 기준, 없으면 _main 기준, 그것도 없으면 화면 기준
            Form owner = this.Owner ?? (_main as Form);

            Rectangle wa = Screen.FromControl(owner ?? this).WorkingArea;

            int x, y;

            if (owner != null && owner.Visible && !owner.IsDisposed)
            {
                x = owner.Left + (owner.Width - this.Width) / 2;
                y = owner.Top + (owner.Height - this.Height) / 2;
            }
            else
            {
                x = wa.Left + (wa.Width - this.Width) / 2;
                y = wa.Top + (wa.Height - this.Height) / 2;
            }

            // 화면 밖으로 안 나가게 클램프
            x = Math.Min(Math.Max(x, wa.Left), wa.Right - this.Width);
            y = Math.Min(Math.Max(y, wa.Top), wa.Bottom - this.Height);

            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(x, y);
        }

        /// <summary>
        /// 에러창 중앙 이동 시 사용.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ErrorDialog_Shown(object sender, EventArgs e)
        {
            SetFontSize(PREF.Get().SetErrorDialogFontSize);
            Size = PREF.Get().SetErrorDialogSize;

            // ✅ 여기서 항상 중앙으로
            MoveCenterToOwner();

            labelFont.Text = Langs.FONT_SIZE;
            buttonClose.Text = Langs.BUTTON_CLOSE;
            // 원인 및 조치 버튼의 언어를 현재 설정 언어로 적용한다.
            buttonAlarmGuide.Text = Langs.ALARM_GUIDE_BUTTON;
            buttonClose.Focus();
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private int _fontSize = 15;
        private Main _main;
        private string _errorMessages = "";

        /// <summary>
        /// 현재 발생 중인 알람을 조회하여
        /// 알람 원인 및 조치 화면을 표시한다.
        /// </summary>
        private void buttonAlarmGuide_Click(object sender, EventArgs e)
        {
            List<Alarm> activeAlarms = new List<Alarm>();

            // 전체 알람 목록에서 현재 발생 중인 알람만 조회한다.
            for (int i = 0; i < Alarms.Get().Count; i++)
            {
                Alarm alarm = Alarms.Get()[i];

                if (alarm == null)
                {
                    continue;
                }

                if (!alarm.Error)
                {
                    continue;
                }

                // 비활성화된 알람은 원인 및 조치 목록에서 제외한다.
                if (!alarm.Enabled)
                {
                    continue;
                }

                // 표시할 알람 메시지가 없는 알람은 목록에서 제외한다.
                if (string.IsNullOrEmpty(alarm.Title))
                {
                    continue;
                }

                activeAlarms.Add(alarm);
            }

            // 현재 발생 중인 알람이 없으면 안내 메시지를 표시한다.
            if (activeAlarms.Count == 0)
            {
                MessageBox.Show(
                    Langs.ALARM_GUIDE_NO_ACTIVE_ALARM,
                    Langs.ALARM_GUIDE_TITLE,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            // 현재 발생 알람 목록을 원인 및 조치 조회 화면에 전달한다.
            using (AlarmGuideDialog dialog = new AlarmGuideDialog(activeAlarms))
            {
                dialog.ShowDialog(this);
            }
        }
    }
}
