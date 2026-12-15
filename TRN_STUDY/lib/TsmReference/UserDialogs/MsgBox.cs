using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace TsmReference
{
    /// <summary>
    /// var dlg = new MsgBox("TSM", Langs.Messag1, "OK", "NO");
    /// dlg.FormClosing += (s, e) => {};
    /// dlg.Show();
    /// </summary>
    public enum MsgBoxResult { None = 0, B1 = 1, B2 = 2, B3 = 3, B4 = 4 }

    public partial class MsgBox : Form
    {
        private int btnLength = 4;

        private Button[] btnList = new Button[4];

        private int _btnTextCount;

        private readonly Size _minTextSize = new Size(450, 50);

        public MsgBoxResult Result { get; set; } = MsgBoxResult.None;

        public MsgBox(string caption, string message, params string[] btnTexts)
        {
            InitializeComponent();
            TopMost = true;
            StartPosition = FormStartPosition.CenterScreen;

            Text = caption;

            _btnTextCount = btnTexts?.Length ?? 0;

            btnList[0] = btn1;
            btnList[1] = btn2;
            btnList[2] = btn3;
            btnList[3] = btn4;

            if(btnTexts != null)
            {
                btnLength = btnTexts.Length;
                btnTexts = btnTexts.Reverse().ToArray();
                for(int i = 0; i < btnLength; i++)
                {
                    if(!string.IsNullOrEmpty(btnTexts[i]))
                    {
                        btnList[i].Text = btnTexts[i];
                        btnList[i].Visible = true;
                    }
                }
            }

            //focusTimer = new Timer();
            //focusTimer.Interval = 1000;
            //focusTimer.Tick += FocusTimer_Tick;


            ChangeMessage(message);

        }

        public void ChangeMessage(string message)
        {
            lblMessage.Text = message;

            // 글자 크기에 맞춰서 창 크기 조정.
            var splited = message.Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            var height = 0;
            for(int i = 0; i < splited.Length; i++)
            {
                var size = TextRenderer.MeasureText(splited[i], lblMessage.Font);

                if(size.Width > _minTextSize.Width)
                {
                    var devider = Math.Ceiling(size.Width / (decimal)_minTextSize.Width);
                    height += (int)devider * size.Height;
                }
                else
                {
                    height += size.Height;
                }
            }
            Size = new Size(Size.Width, height + 120);
        }

        public new MsgBoxResult ShowDialog()
        {
            base.ShowDialog();

            return Result;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            //TopMost = true;

            CenterToParent();

            //focusTimer?.Start();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            Result = (MsgBoxResult)_btnTextCount;
            Close();
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            if(_btnTextCount > 1)
            {
                Result = (MsgBoxResult)(_btnTextCount - 1);
            }
            else
            {
                Result = (MsgBoxResult)_btnTextCount;
            }
            Close();
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            if(_btnTextCount > 2)
            {
                Result = (MsgBoxResult)(_btnTextCount - 2);
            }
            else
            {
                Result = (MsgBoxResult)_btnTextCount;
            }
            Close();
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            if(_btnTextCount > 3)
            {
                Result = (MsgBoxResult)(_btnTextCount - 3);
            }
            else
            {
                Result = (MsgBoxResult)_btnTextCount;
            }
            Close();
        }
    }
}
