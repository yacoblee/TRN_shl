using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using TsmReference;

namespace TSM_Reflow
{
    public enum ImageType
    {
        TYPE1 = 0,
        TYPE2 = 1,
        TYPE3 = 2,
        TYPE4 = 3,
        TYPE5 = 4,
        TYPE6 = 5,
        TYPE7 = 6,
        TYPE8 = 7
    }

    public partial class Thermometer : Control
    {
        #region constants
        const string NON = "";
        const string UP = "↑";
        const string DOWN = "↓";
        const int NA_MODE = 0;
        const int AUTO_MODE = 1;
        const int MANUAL_MODE = 4;
        const int CLEAN_MODE = 16; 
        #endregion

        #region events
        public event Action SmsSvPvChanged;
        public event TEvent<int, int> ChangedPV;
        public event TEvent<int, int> ChangedSV;
        public event TEvent<int, bool> Above430Celsius;

        protected virtual int OnChangedPV(int value)
        {
            if (value < 0)
                value = 0;

            var redraw = _pv != value;
            var tempupdown = TempUpDown;

            if (_pv != value)
            {
                TempUpDown = _pv < value ? UP : DOWN;
                _upDownChangeTimer?.Start();

                _pv = value;

                SmsSvPvChanged?.Invoke();
                ChangedPV?.Invoke(this, ID, value);
            }
            else
            {
                TempUpDown = NON;
            }


            if (redraw || !tempupdown.Equals(TempUpDown))
            {
                CheckWithInErrorLimit();
                this.Invalidate();
            }

            // Check high temperature.
            Above430Celsius?.Invoke(this, ID, _pv >= 430);

            return value;
        }

        protected virtual void OnChangedSV(int value)
        {
            if (_sv != value)
            {
                _sv = value;

                CheckWithInErrorLimit();
                this.Invalidate();

                SmsSvPvChanged?.Invoke();
                ChangedSV?.Invoke(this, ID, value);
            }
        } 
        #endregion

        #region public properties
        public override string Text
        {
            get
            {
                return base.Text;
            }
            set
            {
                base.Text = value;
                this.Invalidate();
            }
        }
        public override Color ForeColor
        {
            get
            {
                return base.ForeColor;
            }
            set
            {
                base.ForeColor = value;
                this.Invalidate();
            }
        }

        public int ID { get; set; }

        public Color SvBackColor
        {
            get
            {
                return currentSettingValueColor;
            }
            set
            {
                currentSettingValueColor = value;
            }
        }
        public Color FrameColor
        {
            get
            {
                return m_FrameColor;
            }
            set
            {
                m_FrameColor = value;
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

        public LinearGradientMode GradientMode
        {
            get
            {
                return gradientMode;
            }
            set
            {
                gradientMode = value;
                this.Invalidate();
            }
        }
        public ContentAlignment TextAlignment
        {
            get
            {
                return textAlignment;
            }
            set
            {
                textAlignment = value;
                this.Invalidate();
            }
        }
        public ImageType ImageType
        {
            get
            {
                return imageType;
            }
            set
            {
                if (imageType != value)
                {
                    SetImage(value);
                }
                imageType = value;
            }
        }

        public bool SetDrawImage
        {
            get
            {
                return IsDrawImage;
            }
            set
            {
                IsDrawImage = value;
            }
        }
        public bool SetLegend
        {
            get
            {
                return IsLegend;
            }
            set
            {
                IsLegend = value;
            }
        }
        public bool IsTempOk()
        {
            return _isOk;
        }
        public bool SetTempOK
        {
            get
            {
                return TempOK;
            }
            set
            {
                TempOK = value;
                this.Invalidate();
            }
        }
        public bool SetHeating
        {
            get
            {
                return IsHeating;
            }
            set
            {
                bool redraw = IsHeating != value;
                IsHeating = value;
                if (redraw)
                {
                    if (IsHeating)
                    {
                        m_StatusColorStart = Color.Lime;
                        m_StatusColorEnd = Color.FromArgb(255, 200, 255, 200);
                    }
                    else
                    {
                        m_StatusColorStart = Color.DarkGreen;
                        m_StatusColorEnd = Color.FromArgb(255, 55, 150, 45);

                    }
                    this.Invalidate();
                }
            }
        }
        public bool SensorExists { get; set; } = true;
        public bool HidePresentValue { get; set; } = false;
        public bool HideSettingValue { get; set; } = false;

        public int SV { get => _sv; set => OnChangedSV(value); }
        public int PV { get => _pv; set => OnChangedPV(value); }
        public int Maximum
        {
            get
            {
                return _maximum;
            }
            set
            {
                _maximum = value;
                this.Invalidate();
            }
        }
        public int SetErrorUpperLimit
        {
            get
            {
                return ErrorUpperLimit;
            }
            set
            {
                bool redraw = ErrorUpperLimit != value;
                ErrorUpperLimit = value;
                if (redraw)
                {
                    CheckWithInErrorLimit();
                    this.Invalidate();
                }
            }
        }
        public int SetErrorLowerLimit
        {
            get
            {
                return ErrorLowerLimit;
            }
            set
            {
                bool redraw = ErrorLowerLimit != value;
                ErrorLowerLimit = value;
                if (redraw)
                {
                    CheckWithInErrorLimit();
                    this.Invalidate();
                }
            }
        }
        /// <summary>
        /// 온도 범위 상한
        /// </summary>
        public int SetAlarmUpperLimit
        {
            get
            {
                return AlarmUpperLimit;
            }
            set
            {
                bool redraw = AlarmUpperLimit != value;
                AlarmUpperLimit = value;
                if (redraw)
                {
                    CheckWithInErrorLimit();
                    this.Invalidate();
                }
            }
        }

        /// <summary>
        /// 온도 범위 하한
        /// </summary>
        public int SetAlarmLowerLimit
        {
            get
            {
                return AlarmLowerLimit;
            }
            set
            {
                bool redraw = AlarmLowerLimit != value;
                AlarmLowerLimit = value;
                if (redraw)
                {
                    CheckWithInErrorLimit();
                    this.Invalidate();
                }
            }
        }
        public int SetRunMode
        {
            get
            {
                return RunMode;
            }
            set
            {
                bool redraw = RunMode != value;
                RunMode = value;
                if (redraw)
                {
                    if (RunMode == AUTO_MODE || RunMode == CLEAN_MODE)
                    {
                        wVColor = (IsHeating || TempOK) ? GetColor() : triggerColor;
                    }
                    else
                    {
                        wVColor = RunMode == MANUAL_MODE ? GetColor() : triggerColor;
                    }
                    SvBackColor = (RunMode == AUTO_MODE || RunMode == MANUAL_MODE || RunMode == CLEAN_MODE) && IsHeating ? GetColor() : Color.FromArgb(255, 80, 80, 80);
                    this.Invalidate();
                }
            }
        }

        #endregion

        #region private members

        ImageType imageType = ImageType.TYPE1;
        LinearGradientMode gradientMode = LinearGradientMode.Horizontal;
        ContentAlignment textAlignment = ContentAlignment.MiddleLeft;

        Image[] images = { Properties.Resources._1_top, Properties.Resources._1_middle, Properties.Resources._1_bottom };
        Rectangle rectangle;
        Font font;
        SolidBrush brush;
        StringFormat sf = new StringFormat();
        Timer _upDownChangeTimer;

        Color currentSettingValueColor;
        Color m_FrameColor = Color.FromArgb(24, 63, 102);
        Color m_StartColor = Color.LimeGreen;
        Color m_EndColor = Color.OrangeRed;
        Color triggerColor = Color.FromArgb(255, 200, 200, 200);
        Color wVColor = SystemColors.Control;
        Color m_StatusColorStart = Color.DarkGreen;
        Color m_StatusColorEnd = Color.FromArgb(255, 55, 150, 45);

        bool IsDrawImage = false;
        bool IsLegend = false;
        bool _isOk;
        bool TempOK;
        bool changeColor;
        bool IsHeating;

        private int _maximum = 100;
        private int _sv = 0;
        private int _pv = 0;
        int RunMode;
        int ErrorUpperLimit;
        int ErrorLowerLimit;
        int AlarmUpperLimit;
        int AlarmLowerLimit;

        float[] DashPattern = { 3f, 2f, 2f, 1f };
        string TempUpDown = NON; // 0==non, 1==up, 2==down

        private string _name;

        #endregion

        public Thermometer()
        {
            InitializeComponent();

            InitializeUi();

            this.ForeColor = Color.FromArgb( 50, 50, 50 );
            if( brush == null )
            {
                brush = new SolidBrush( this.ForeColor );
            }
            rectangle = new Rectangle( 0, 1, this.Width, 27 );

            this.SizeChanged += new EventHandler( this.Temp_SizeChanged );
            this.Disposed += new EventHandler( this.Temp_Disposed );

            InitializeUpDownChangeTimer();
        }

        public Thermometer( int id )
        {
            InitializeComponent();

            InitializeUi();

            this.ForeColor = Color.FromArgb( 50, 50, 50 );

            if( brush == null )
            {
                brush = new SolidBrush( this.ForeColor );
            }

            rectangle = new Rectangle( 0, 1, this.Width, 27 );

            this.SizeChanged += new EventHandler( this.Temp_SizeChanged );
            this.Disposed += new EventHandler( this.Temp_Disposed );

            ID = id;

            InitializeUpDownChangeTimer();
        }

        protected override void OnPaint( PaintEventArgs pe )
        {
            var graphisc = pe.Graphics;

            if( !changeColor )
            {
                DrawProgressBar( graphisc );
            }

            DrawSettingValue( graphisc );

            if( !changeColor )
            {
                DrawFrame( graphisc );
            }

            base.OnPaint( pe );
        }

        public void ChangeColor( bool b )
        {
            if( (RunMode == AUTO_MODE || RunMode == CLEAN_MODE) && IsHeating )
            {
                Color c = GetColor();
                SvBackColor = c;
                wVColor = b ? c : triggerColor;

                changeColor = true;
                Invalidate();
                changeColor = false;
            }
            else
            {
                SvBackColor = Color.FromArgb( 255, 80, 80, 80 );
            }
        }

        void InitializeUpDownChangeTimer()
        {
            _upDownChangeTimer = new Timer();
            _upDownChangeTimer.Interval = 500;
            _upDownChangeTimer.Tick += ( s, e ) =>
            {
                var timer = s as System.Windows.Forms.Timer;
                timer?.Stop();
                TempUpDown = NON;
            };
        }

        void Temp_Disposed( object sender, EventArgs e )
        {
            if( images != null && images.Length >= 0 )
            {
                images = null;
            }
            if( font != null )
            {
                font.Dispose();
                font = null;
            }
            if( brush != null )
            {
                brush.Dispose();
                brush = null;
            }
        }

        void Temp_SizeChanged( object sender, EventArgs e )
        {
            font = new System.Drawing.Font( "맑은 고딕", GetFontSize( this.Width ), System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)) );
            rectangle = new Rectangle( 0, 1, this.Width, 27 );
        }

        void InitializeUi()
        {
            this.SetStyle( ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint, true );
            this.SetStyle( ControlStyles.Selectable | ControlStyles.FixedHeight, false );
            this.SetStyle( ControlStyles.ResizeRedraw, true );
            this.BackColor = Color.Transparent;
            this.TabStop = false;
            this.UpdateStyles();

            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;
        }

        void DrawProgressBar( Graphics g )
        {
            if( this.PV > this.Maximum )
            {
                this.PV = this.Maximum;
                return;
            }

            int maxValue = this.Maximum;

            if( maxValue <= 0 )
                return;

            Rectangle rt = this.ClientRectangle;
            LinearGradientBrush br = new LinearGradientBrush( rt, this.StartColor, this.EndColor, 0f );
            ColorBlend colorBlend = new ColorBlend();
            colorBlend.Colors = new Color[]
                {
                    this.StartColor,
                    Color.White,
                    Color.White,
                    this.StartColor
                };
            colorBlend.Positions = new float[]
                {
                    0f, 1/6f, 1/6f, 1f
                };

            ((LinearGradientBrush)br).InterpolationColors = colorBlend;


            float offset = 27;// this.Width / 3;// (this.Height * 0.1f);
            int bottonsize = 17;
            float left = 0.0f;

            float width = this.Width;
            float height = 0f;
            float top = 0f;

            RectangleF imgbounds = new RectangleF( left, offset, width, this.Height - 2 * offset - bottonsize + 1 + 5f );
            Image img = images[1];

            float scaleHeight = imgbounds.Height / (img.Height);
            float imgGap = 10f;

            float middleFrameHeight = this.Height - 2 * offset - bottonsize - ((imgGap * 2) * scaleHeight) + 5f;

            height = middleFrameHeight * PV / maxValue;
            top = this.Height - offset - height;

            float maxMiddleFrame = middleFrameHeight * maxValue / maxValue;
            float topmax = this.Height - offset - maxMiddleFrame;

            Rectangle rect = new Rectangle( (int)left + 1, (int)(topmax - bottonsize + 5f - ((imgGap * scaleHeight))), (int)width - 2, (int)maxMiddleFrame + 2 );
            g.DrawRectangle( new Pen( this.FrameColor, 2 ), rect );

            RectangleF bounds = new RectangleF( left + (IsDrawImage ? 0f : 7.5f), top - bottonsize + 5f - ((imgGap) * scaleHeight), width - (IsDrawImage ? 0f : 15f), height );
            float height1 = height < 30 ? 30 : height;
            float top1 = this.Height - offset - height1;
            RectangleF bounds22 = new RectangleF( left - 5, top1 - bottonsize - (imgGap * scaleHeight), width + 10, height1 );

            g.FillRectangle( br, bounds );

            if( !IsDrawImage && PV > 1f )
            {
                g.DrawRectangle( new Pen( this.FrameColor, 1 ), new Rectangle( (int)bounds.X, (int)bounds.Y, (int)bounds.Width - 1, (int)bounds.Height + 1 ) );
            }

            if( IsDrawImage )
            {
                g.DrawImage( img, imgbounds );
            }

            if( SensorExists && !HidePresentValue )
            {
                //Draw Error Limit Upper
                height = (this.Height - 2 * offset - bottonsize + 5f - ((imgGap * 2) * scaleHeight)) * (SV + ErrorUpperLimit) / maxValue;
                top = this.Height - offset - height;
                Pen pen = new Pen( Color.HotPink, 1 );
                g.DrawLine( pen, new Point( (int)left, (int)top - bottonsize + 5 - (int)(imgGap * scaleHeight) ),
                           new Point( (int)(left + width), (int)top - bottonsize + 5 - (int)(imgGap * scaleHeight) ) );

                //Draw Error Limit Lower
                height = (this.Height - 2 * offset - bottonsize + 5f - ((imgGap * 2) * scaleHeight)) * (SV - ErrorLowerLimit) / maxValue;
                top = this.Height - offset - height;
                g.DrawLine( pen, new Point( (int)left, (int)top - bottonsize + 5 - (int)(imgGap * scaleHeight) ),
                           new Point( (int)(left + width), (int)top - bottonsize + 5 - (int)(imgGap * scaleHeight) ) );

                //Draw Alarm Limit Upper
                height = (this.Height - 2 * offset - bottonsize + 5f - ((imgGap * 2) * scaleHeight)) * (SV + AlarmUpperLimit) / maxValue;
                top = this.Height - offset - height;
                Pen dashUpper = new Pen( Color.Yellow, 1 );
                dashUpper.DashPattern = DashPattern;
                Point point = new Point( (int)left, (int)top - bottonsize + 5 - (int)(imgGap * scaleHeight) );
                if( !IsLegend )
                {
                    g.DrawLine( dashUpper, point, new Point( (int)(left + width), (int)top - bottonsize + 5 - (int)(imgGap * scaleHeight) ) );
                }
                //g.DrawString(IsLegend ? "↑Upper warning" : "", new Font("맑은 고딕", 8f, FontStyle.Italic | FontStyle.Bold), new SolidBrush(Color.Yellow), new Rectangle(point.X, point.Y, this.Width, 30), sf);

                //Draw Alarm Limit Lower
                height = (this.Height - 2 * offset - bottonsize + 5f - ((imgGap * 2) * scaleHeight)) * (SV - AlarmLowerLimit) / maxValue;
                top = this.Height - offset - height;
                Pen dashLow = new Pen( Color.Yellow, 1 );
                dashLow.DashPattern = DashPattern;
                point = new Point( (int)left, (int)top - bottonsize + 5 - (int)(imgGap * scaleHeight) );
                if( !IsLegend )
                {
                    g.DrawLine( dashLow, point, new Point( (int)(left + width), (int)top - bottonsize + 5 - (int)(imgGap * scaleHeight) ) );
                }
                //g.DrawString(IsLegend ? "↑Lower warning" : "", new Font("맑은 고딕", 8f, FontStyle.Italic | FontStyle.Bold), new SolidBrush(Color.Yellow), new Rectangle(point.X, point.Y, this.Width, 30), sf);

                //Draw Want Value
                height = (this.Height - 2 * offset - bottonsize + 5f - ((imgGap * 2) * scaleHeight)) * SV / maxValue;
                top = this.Height - offset - height;
                point = new Point( (int)left, (int)top - bottonsize + 5 - (int)(imgGap * scaleHeight) );
                Pen pen2 = new Pen( TempOK ? Color.Green : Color.Red, 1.5f );
                g.DrawLine( pen2, point, new Point( (int)(left + width), (int)top - bottonsize + 5 - (int)(imgGap * scaleHeight) ) );
                //g.DrawString(IsLegend ? "↑SV" : "", new Font("맑은 고딕", 9f, FontStyle.Italic | FontStyle.Bold), new SolidBrush(Color.Red), new Rectangle(point.X, point.Y, this.Width, 20), sf);

                dashLow.Dispose();
                dashLow = null;

                pen2.Dispose();
                pen2 = null;
            }

            Rectangle bounds1 = new Rectangle( 1, (int)(top + height + 1 - bottonsize - 2 + 7f), (int)width - 2, 29 );
            LinearGradientBrush lgBrush1 = new LinearGradientBrush( bounds1, Color.AliceBlue, Color.FromArgb( 157, 185, 235 ), LinearGradientMode.Vertical );
            if( IsDrawImage )
            {
                g.FillRectangle( lgBrush1, bounds1 );
            }
            else
            {
                g.DrawRectangle( new Pen( this.FrameColor, 2 ), bounds1 );
            }

            Image img2 = images[2];
            if( IsDrawImage )
            {
                g.DrawImage( img2, bounds1 );
            }

            //bounds1.Location = new Point(0, ((int)(top + height + 1 - bottonsize - 2)));
            Font font = new System.Drawing.Font( "맑은 고딕", GetFontSize( width ), System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)) );

            Color c = Color.Black;
            if( IsHeating )
            {
                c = _isOk ? Color.Blue : Color.Red;
            }
            SolidBrush br1 = new SolidBrush( c );
            sf.LineAlignment = StringAlignment.Center;
            sf.Alignment = StringAlignment.Center;
            // Version 6.4.5.7, LG이노텍, string.empty 추가.
            var svString = !(SensorExists && !HidePresentValue) ? "---" : IsLegend ? "SV" : HideSettingValue ? "" : (TempUpDown + SV.ToString() + "  ");
            g.DrawString( svString, font, br1, new Rectangle( 0, (int)(top + height + 1 - bottonsize - 2 + 7f), (int)width, 20 ), sf );

            bounds1 = new Rectangle( 1, (int)(top + height + 1 + bottonsize), (int)width - 1, (int)bottonsize - 1 );
            LinearGradientBrush lgBrush2 = new LinearGradientBrush( bounds1, m_StatusColorEnd, m_StatusColorStart, LinearGradientMode.Vertical );

            g.FillRectangle( lgBrush2, bounds1 );
            if( !IsDrawImage )
            {
                g.DrawRectangle( new Pen( this.FrameColor, 2 ), bounds1.X, bounds1.Y, bounds1.Width - 1, bounds1.Height - 8 );
            }

            font.Dispose();
            font = null;

            if( SensorExists && !HidePresentValue )
            {
                font = new System.Drawing.Font( "맑은 고딕", GetFontSize( width ), ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)) );
                SolidBrush br2 = new SolidBrush( Color.FromArgb( 128, Color.Black ) );
                g.DrawString( IsLegend ? "PV(℃)" : PV.ToString() + "℃", font, br2, bounds22, sf ); //Bar 중간에 Current 온도 표시
                br2.Dispose();
                br2 = null;

                font.Dispose();
                font = null;
            }


            br.Dispose();
            br = null;

            colorBlend = null;

            lgBrush2.Dispose();
            lgBrush2 = null;


            lgBrush1.Dispose();
            lgBrush1 = null;

            br1.Dispose();
            br1 = null;
        }

        void DrawSettingValue( Graphics g )
        {
            Color wColor = Color.FromArgb( 255, 80, 80, 80 );
            if( IsHeating )
            {
                wColor = (RunMode == MANUAL_MODE || TempOK) ? GetColor() : wVColor;
            }

            LinearGradientBrush lgBrush = new LinearGradientBrush( rectangle, Color.White, wColor, LinearGradientMode.Vertical );

            if( IsDrawImage )
            {
                g.FillRectangle( lgBrush, rectangle );
            }
            else
            {
                Pen p2 = new Pen( this.FrameColor, 2 );
                g.DrawRectangle( p2, rectangle.X + 1, rectangle.Y, rectangle.Width - 2, rectangle.Height );
                p2.Dispose();
                p2 = null;
            }

            lgBrush.Dispose();
            lgBrush = null;

            Image img = images[0];
            if( IsDrawImage )
            {
                g.DrawImage( img, new Rectangle( 0, -3, this.Width, 31 ) );
            }
            int length = rectangle.Width > rectangle.Height ? rectangle.Height : rectangle.Width;

            if( font == null )
            {
                font = new System.Drawing.Font( "맑은 고딕", GetFontSize( this.Width ), System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)) );
            }

            if( brush == null )
            {
                brush = new SolidBrush( this.ForeColor );
            }
            var b = new Rectangle( rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height );
            b.Location = new Point( 1, 3 );
            g.DrawString( !(SensorExists && !HidePresentValue) ? "---" : IsLegend ? "PV" : PV.ToString(), font, brush, b, sf );
        }

        void DrawFrame( Graphics g )
        {
            if( IsDrawImage )
            {
                var rectangle = new Rectangle( 1, 1, Width - 2, Height - 2 );

                using( var pen = new Pen( !IsLegend ? FrameColor : Color.DarkRed, 2 ) )
                {
                    g.DrawRectangle( pen, rectangle );
                }
            }
        }

        void DrawText( Graphics g )
        {
            var font = new Font( "맑은 고딕", this.Height / 4, FontStyle.Bold, GraphicsUnit.Pixel );
            var br = new SolidBrush( this.ForeColor );
            var bounds = new Rectangle( 2, 2, this.Width - 4, this.Height - 3 );
            var sf = new StringFormat();

            sf.LineAlignment = StringAlignment.Far;
            sf.Alignment = StringAlignment.Center;

            g.DrawString( this.Text, font, br, bounds, sf );

            sf.LineAlignment = StringAlignment.Near;

            br.Color = Color.Red;
            g.DrawString( PV.ToString(), font, br, bounds, sf );

            font.Dispose();
            font = null;

            br.Dispose();
            br = null;

            sf.Dispose();
            sf = null;
        }

        void SetImage( ImageType type )
        {
            if( type == ImageType.TYPE1 )
            {
                images[0] = Properties.Resources._1_top;
                images[1] = Properties.Resources._1_middle;
                images[2] = Properties.Resources._1_bottom;
            }
            else if( type == ImageType.TYPE2 )
            {
                images[0] = Properties.Resources._2_top;
                images[1] = Properties.Resources._2_middle;
                images[2] = Properties.Resources._2_bottom;
            }
            else if( type == ImageType.TYPE3 )
            {
                images[0] = Properties.Resources._3_top;
                images[1] = Properties.Resources._3_middle;
                images[2] = Properties.Resources._3_bottom;
            }
            else if( type == ImageType.TYPE4 )
            {
                images[0] = Properties.Resources._4_top;
                images[1] = Properties.Resources._4_middle;
                images[2] = Properties.Resources._4_bottom;
            }
            else if( type == ImageType.TYPE5 )
            {
                images[0] = Properties.Resources._5_top;
                images[1] = Properties.Resources._5_middle;
                images[2] = Properties.Resources._5_bottom;
            }
            else if( type == ImageType.TYPE6 )
            {
                images[0] = Properties.Resources._6_top;
                images[1] = Properties.Resources._6_middle;
                images[2] = Properties.Resources._6_bottom;
            }
            else if( type == ImageType.TYPE7 )
            {
                images[0] = Properties.Resources._7_top;
                images[1] = Properties.Resources._7_middle;
                images[2] = Properties.Resources._7_bottom;
            }
        }

        float GetFontSize( float width )
        {
            float maxSize = 12f;
            float minsize = 11f;

            int maxWidth = 80;
            if( width > maxWidth )
            {
                return maxSize;
            }
            else
            {
                return minsize;
            }
        }

        void CheckWithInErrorLimit()
        {
            if( _pv > 0 )
            {
                if( _pv <= SV + AlarmUpperLimit && _pv >= SV - AlarmLowerLimit && _pv <= SV + ErrorUpperLimit && _pv >= SV - ErrorLowerLimit )
                {
                    _isOk = true;
                    return;
                }
            }
            _isOk = false;
        }

        Color GetColor()
        {
            if( TempOK )
            {
                if( _pv >= SV + ErrorUpperLimit || _pv <= SV - ErrorLowerLimit )
                {
                    return Color.Red;
                }
                if( _pv >= SV + AlarmUpperLimit || _pv <= SV - AlarmLowerLimit )
                {
                    return Color.Yellow;
                }
            }

            if( _pv <= SV + AlarmUpperLimit && _pv >= SV - AlarmLowerLimit )
            {
                return Color.Lime;
            }

            return Color.Pink;
        }

    }
}
