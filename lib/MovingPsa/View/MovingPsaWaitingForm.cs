using System;
using System.Drawing;
using System.Windows.Forms;

namespace MovingPsa.View
{
    /// <summary>
    /// (M)PSA 작업 중 표시하는 대기 화면입니다.
    ///
    /// 주의:
    /// - Reflow 본체의 Running_message_420x420 리소스는 장비/고객사 문구가 이미지에 박혀 있을 수 있으므로 사용하지 않습니다.
    /// - 여기서는 (M)PSA 전용 대기 화면을 코드로 직접 그려 잘못된 문구가 표시되지 않도록 합니다.
    /// </summary>
    internal sealed class MovingPsaWaitingForm : Form
    {
        private readonly Panel _contentPanel;
        private readonly Label _titleLabel;
        private readonly Label _messageLabel;
        private readonly Label _subMessageLabel;
        private readonly ProgressBar _progressBar;
        private readonly Func<string, string> _textProvider;

        public MovingPsaWaitingForm(string message)
            : this(message, null)
        {
        }

        public MovingPsaWaitingForm(string message, Func<string, string> textProvider)
        {
            _textProvider = textProvider;
            ShowInTaskbar = false;
            ShowIcon = false;
            MinimizeBox = false;
            MaximizeBox = false;
            ControlBox = false;
            StartPosition = FormStartPosition.Manual;
            FormBorderStyle = FormBorderStyle.None;
            ClientSize = new Size(420, 420);
            BackColor = Color.FromArgb(235, 235, 235);
            Font = new Font("맑은 고딕", 9F, FontStyle.Regular, GraphicsUnit.Point, 129);
            Text = "(M)PSA";

            _contentPanel = new Panel();
            _titleLabel = new Label();
            _messageLabel = new Label();
            _subMessageLabel = new Label();
            _progressBar = new ProgressBar();

            InitializeWaitingUi(message);
        }

        private string T(string key, string fallback)
        {
            return MovingPsaText.Get(_textProvider, key, fallback);
        }

        private void InitializeWaitingUi(string message)
        {
            _contentPanel.BackColor = Color.WhiteSmoke;
            _contentPanel.BorderStyle = BorderStyle.FixedSingle;
            _contentPanel.Size = new Size(340, 160);
            _contentPanel.Location = new Point(
                (ClientSize.Width - _contentPanel.Width) / 2,
                (ClientSize.Height - _contentPanel.Height) / 2);
            Controls.Add(_contentPanel);

            _titleLabel.AutoSize = false;
            _titleLabel.Location = new Point(16, 18);
            _titleLabel.Size = new Size(_contentPanel.Width - 32, 28);
            _titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            _titleLabel.Font = new Font(Font.FontFamily, 12F, FontStyle.Bold);
            _titleLabel.ForeColor = Color.FromArgb(45, 45, 45);
            _titleLabel.Text = T("MPSA_RUNNING", "(M)PSA is running...");
            _contentPanel.Controls.Add(_titleLabel);

            _messageLabel.AutoSize = false;
            _messageLabel.Location = new Point(16, 55);
            _messageLabel.Size = new Size(_contentPanel.Width - 32, 26);
            _messageLabel.TextAlign = ContentAlignment.MiddleCenter;
            _messageLabel.Font = new Font(Font.FontFamily, 9F, FontStyle.Bold);
            _messageLabel.ForeColor = Color.FromArgb(35, 90, 150);
            _messageLabel.Text = NormalizeMessage(message);
            _contentPanel.Controls.Add(_messageLabel);

            _progressBar.Location = new Point(32, 92);
            _progressBar.Size = new Size(_contentPanel.Width - 64, 18);
            _progressBar.Style = ProgressBarStyle.Marquee;
            _progressBar.MarqueeAnimationSpeed = 35;
            _contentPanel.Controls.Add(_progressBar);

            _subMessageLabel.AutoSize = false;
            _subMessageLabel.Location = new Point(16, 120);
            _subMessageLabel.Size = new Size(_contentPanel.Width - 32, 22);
            _subMessageLabel.TextAlign = ContentAlignment.MiddleCenter;
            _subMessageLabel.Font = new Font(Font.FontFamily, 8F, FontStyle.Regular);
            _subMessageLabel.ForeColor = Color.FromArgb(100, 100, 100);
            _subMessageLabel.Text = T("MPSA_WAIT_COMPLETE", "Please wait while the operation is completed.");
            _contentPanel.Controls.Add(_subMessageLabel);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            using (Pen borderPen = new Pen(Color.FromArgb(150, 150, 150)))
            {
                e.Graphics.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);
            }
        }

        public void ShowFor(Form owner)
        {
            CenterToOwner(owner);

            if (!Visible)
            {
                if (owner != null && !owner.IsDisposed)
                {
                    Show(owner);
                }
                else
                {
                    Show();
                }
            }

            BringToFront();
            Refresh();
            Application.DoEvents();
        }

        public void UpdateMessage(string message)
        {
            _messageLabel.Text = NormalizeMessage(message);
            _messageLabel.Refresh();

            Refresh();
            Application.DoEvents();
        }

        private void CenterToOwner(Form owner)
        {
            Rectangle bounds;
            if (owner != null && !owner.IsDisposed)
            {
                bounds = owner.Bounds;
            }
            else
            {
                bounds = Screen.PrimaryScreen.WorkingArea;
            }

            Location = new Point(
                bounds.Left + (bounds.Width - Width) / 2,
                bounds.Top + (bounds.Height - Height) / 2);
        }

        private string NormalizeMessage(string message)
        {
            return string.IsNullOrWhiteSpace(message)
                ? T("MPSA_PROCESSING", "(M)PSA is processing...")
                : message.Trim();
        }
    }
}
