using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Data.Linq.Mapping;
using System.Runtime.Remoting.Messaging;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace TsmReference
{
    /// <summary>
    /// var dlg = new MessageForm("TSM", Langs.Messag1, "OK", "NO");
    /// var res = await dlg.Show();
    /// 
    /// var dlg = new MessageForm("TSM", Langs.Message1, "OK", "NO");
    /// var res = dlg.ShowDialog();
    /// </summary>
    public partial class MsgBox2 : Form
    {
        public enum Result { B1 = 1, B2 = 2, B3 = 3, B4 = 4 }

        private int btnLength = 4;

        private Button[] btnList = new Button[4];

        private Result clickedButton;

        private string _clickedButtonString;

        private int _btnTextCount;

        private readonly Size _minTextSize = new Size(450, 50);

        private bool _isShow;

        private bool _isShowDialog;

        public event TEvent<Result> ButtonClicked;

        private Control _owner;

        public MsgBox2(string caption, string message, params string[] btnTexts)
        {
            InitializeComponent();

            Text = caption;

            _btnTextCount = btnTexts?.Length ?? 0;

            btnList[0] = btn1;
            btnList[1] = btn2;
            btnList[2] = btn3;
            btnList[3] = btn4;

            if (btnTexts != null)
            {
                btnLength = btnTexts.Length;
                btnTexts = btnTexts.Reverse().ToArray();
                for (int i = 0; i < btnLength; i++)
                {
                    if (!string.IsNullOrEmpty(btnTexts[i]))
                    {
                        btnList[i].Text = btnTexts[i];
                        btnList[i].Visible = true;
                    }
                }
            }

            ResizeDialogToFitMessageSize(message);
        }

        public MsgBox2(Control owner, string caption, string message, params string[] btnTexts)
        {
            InitializeComponent();

            _owner = owner;

            Text = caption;

            _btnTextCount = btnTexts?.Length ?? 0;

            btnList[0] = btn1;
            btnList[1] = btn2;
            btnList[2] = btn3;
            btnList[3] = btn4;

            if (btnTexts != null)
            {
                btnLength = btnTexts.Length;
                btnTexts = btnTexts.Reverse().ToArray();
                for (int i = 0; i < btnLength; i++)
                {
                    if (!string.IsNullOrEmpty(btnTexts[i]))
                    {
                        btnList[i].Text = btnTexts[i];
                        btnList[i].Visible = true;
                    }
                }
            }

            ResizeDialogToFitMessageSize(message);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            StartPosition = FormStartPosition.Manual;
            if (_owner != null)
            {
                var center = _owner.GetCenterLocation(this);
                Location = new Point(_owner.Location.X + center.X, _owner.Location.Y + center.Y);
            }
        }

        public static void Show(Control owner, string caption, string message, params string[] btnTexts)
        {
            if (owner.InvokeRequired)
            {
                owner.Invoke(new Action(() => Show(owner, caption, message, btnTexts)));
                return;
            }

            var dlg = new MsgBox2(caption, message, btnTexts);

            dlg.StartPosition = FormStartPosition.Manual;
            if (owner != null)
            {
                var center = owner.GetCenterLocation(dlg);
                dlg.Location = new Point(owner.Location.X + center.X, owner.Location.Y + center.Y);
            }

            dlg.FormClosed += (s, e) =>
            {
                dlg.Dispose();
            };
            dlg.Show2(owner);
        }

        public static string ShowDialog(Control owner, string caption, string message, params string[] btnTexts)
        {
            var dlg = new MsgBox2(caption, message, btnTexts);

            dlg.StartPosition = FormStartPosition.Manual;

            if (owner != null)
            {
                var center = owner.GetCenterLocation(dlg);
                dlg.Location = new Point(owner.Location.X + center.X, owner.Location.Y + center.Y);
            }

            var result = dlg.ShowDialog2(owner);

            dlg.Close();
            dlg.Dispose();

            return result;
        }

        public static async Task<string> ShowDialogAsync(Control owner, string caption, string message, params string[] btnTexts)
        {
            await Task.Yield();

            var dlg = new MsgBox2(owner, caption, message, btnTexts);

            var result = dlg.ShowDialog2(owner);

            dlg.Close();
            dlg.Dispose();

            return result;
        }

        private void Show2(Control owner)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => Show2(owner)));
                return;
            }

            StartPosition = FormStartPosition.Manual;
            if (owner != null)
            {
                var center = owner.GetCenterLocation(this);
                Location = new Point(owner.Location.X + center.X, owner.Location.Y + center.Y);
            }

            _isShow = true;

            if (owner != null)
                Show(owner);
            else
                Show();
        }

        public string ShowDialog2(Control owner)
        {
            StartPosition = FormStartPosition.Manual;
            if (owner != null)
            {
                var center = owner.GetCenterLocation(this);

                Location = new Point(owner.Location.X + center.X, owner.Location.Y + center.Y);
            }

            _isShowDialog = true;

            if (owner != null)
                ShowDialog(owner);
            else
                ShowDialog();

            return _clickedButtonString;
        }

        private void ResizeDialogToFitMessageSize(string message)
        {
            lblMessage.Text = message;

            // 글자 크기에 맞춰서 창 크기 조정.
            var splited = message.Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            var height = 0;
            for (int i = 0; i < splited.Length; i++)
            {
                var size = TextRenderer.MeasureText(splited[i], lblMessage.Font);

                if (size.Width > _minTextSize.Width)
                {
                    var devider = Math.Ceiling(size.Width / (decimal) _minTextSize.Width);
                    height += (int)devider * size.Height;
                }
                else
                {
                    height += size.Height;
                }
            }
            Size = new Size(Size.Width, height + 120);
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            clickedButton = (Result)_btnTextCount;
            _clickedButtonString = btn1.Text;

            if (_isShow)
            {
                OnButtonClicked(clickedButton);
                _isShow = false;
                Close();
            }

            if (_isShowDialog)
            {
                Close();
                _isShowDialog = false;
            }
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            if (_btnTextCount > 1)
            {
                clickedButton = (Result)(_btnTextCount - 1);
            }
            else
            {
                clickedButton = (Result)_btnTextCount;
            }
            _clickedButtonString = btn2.Text;

            if (_isShow)
            {
                OnButtonClicked(clickedButton);
                _isShow = false;
                Close();
            }

            if (_isShowDialog)
            {
                Close();
                _isShowDialog = false;
            }
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            if (_btnTextCount > 2)
            {
                clickedButton = (Result)(_btnTextCount - 2);
            }
            else
            {
                clickedButton = (Result)_btnTextCount;
            }
            _clickedButtonString = btn3.Text;

            if (_isShow)
            {
                OnButtonClicked(clickedButton);
                _isShow = false;
                Close();
            }

            if (_isShowDialog)
            {
                Close();
                _isShowDialog = false;
            }
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            if (_btnTextCount > 3)
            {
                clickedButton = (Result)(_btnTextCount - 3);
            }
            else
            {
                clickedButton = (Result)_btnTextCount;
            }
            _clickedButtonString = btn4.Text;

            if (_isShow)
            {
                OnButtonClicked(clickedButton);
                _isShow = false;
                Close();
            }

            if (_isShowDialog)
            {
                Close();
                _isShowDialog = false;
            }
        }

        private void OnButtonClicked(Result clickedButton)
        {
            ButtonClicked?.BeginInvoke(this, clickedButton, new AsyncCallback(ButtonClickedCallback), null);
        }

        private void ButtonClickedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<Result>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
