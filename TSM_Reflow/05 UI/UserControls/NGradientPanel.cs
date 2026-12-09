using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace TSM_Reflow.Controls
{
    public partial class NGradientPanel : Panel
    {
        public NGradientPanel()
        {
            InitializeComponent();
            InitializeUi();
        }

        protected override void OnPaintBackground(PaintEventArgs pe)
        {
            Graphics g = pe.Graphics;

            Rectangle rBackground = new Rectangle(0, 0, this.Width, this.Height);
            if (this.UseGradient)
            {
                LinearGradientBrush lbrush = new LinearGradientBrush(rBackground, this.StartColor, this.EndColor, this.GradientMode);
                g.FillRectangle(lbrush, rBackground);
                lbrush.Dispose();
            }
            else
            {
                SolidBrush sbrush = new SolidBrush(this.StartColor);
                g.FillRectangle(sbrush, rBackground);
                sbrush.Dispose();
            }
            base.OnPaint(pe);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            this.BackColor = Color.FromArgb(0, 0, 0, 0);
            base.OnPaint(e);
        }

        void InitializeUi()
        {
            //this.ResizeRedraw = true;
            //this.DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            this.TabStop = false;
        }

        [Flags]
        public enum StartPositionType
        {
            Left,
            Top,
            Right,
            Bottom
        }

        public StartPositionType StartPosition
        {
            get
            {
                return m_StartPosition;
            }
            set
            {
                m_StartPosition = value;
                this.Invalidate();
            }
        }

        public LinearGradientMode GradientMode
        {
            get
            {
                return m_GradientMode;
            }
            set
            {
                m_GradientMode = value;
                this.Invalidate();
            }
        }

        public bool UseGradient
        {
            get
            {
                return m_UseGradient;
            }
            set
            {
                m_UseGradient = value;
                this.Invalidate();
            }
        }

        public bool Opacity
        {
            get
            {
                return m_Opacity;
            }
            set
            {
                m_Opacity = value;
                this.Invalidate();
            }
        }

        public Color StartColor
        {
            get
            {
                return m_StartColor;
            }
            set
            {
                m_StartColor = value;
                this.Invalidate();
            }
        }

        public Color EndColor
        {
            get
            {
                return m_EndColor;
            }
            set
            {
                m_EndColor = value;
                this.Invalidate();
            }
        }

        private bool m_UseGradient = false;

        private bool m_Opacity = false;

        private Color m_StartColor = Color.Blue;

        private Color m_EndColor = Color.White;

        private StartPositionType m_StartPosition = StartPositionType.Left;

        private LinearGradientMode m_GradientMode = LinearGradientMode.Horizontal;
    }
}
