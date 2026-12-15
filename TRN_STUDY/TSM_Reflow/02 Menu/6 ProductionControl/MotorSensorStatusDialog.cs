using System;
using System.Drawing;
using System.Windows.Forms;
using TsmReference;

namespace TSM_Reflow.ProductionControl
{
    public partial class MotorSensorStatusViewer : Form
    {

        private const int WIDTH = 41;
        private Main main;

        private Microsoft.VisualBasic.PowerPacks.OvalShape[] uiTopMotors = new Microsoft.VisualBasic.PowerPacks.OvalShape[16];
        private Microsoft.VisualBasic.PowerPacks.OvalShape[] uiBotMotors = new Microsoft.VisualBasic.PowerPacks.OvalShape[16];
        private Microsoft.VisualBasic.PowerPacks.OvalShape[] uiCoolMotors = new Microsoft.VisualBasic.PowerPacks.OvalShape[16];
        private Microsoft.VisualBasic.PowerPacks.OvalShape[] uiFmsCirculatingMotors = new Microsoft.VisualBasic.PowerPacks.OvalShape[3];
        private Microsoft.VisualBasic.PowerPacks.OvalShape[] uiFmsCoolingMotors = new Microsoft.VisualBasic.PowerPacks.OvalShape[6];
        private Microsoft.VisualBasic.PowerPacks.OvalShape[] uiAutoCleaningMotors = new Microsoft.VisualBasic.PowerPacks.OvalShape[2];

        private Panel[] pnlTopMotors = new Panel[16];
        private Panel[] pnlBotMotors = new Panel[16];
        private Panel[] pnlCoolMotors = new Panel[16];
        private Panel[] pnlFmsCirculatingMotors = new Panel[3];
        private Panel[] pnlFmsCoolingMotors = new Panel[6];
        private Panel[] pnlAutoCleaningMotors = new Panel[2];

        public MotorSensorStatusViewer( Main main )
        {
            InitializeComponent();
            this.main = main;

            #region Initialize UI - Motor Motion State
            int x = lblTop.Location.X + lblTop.Width;
            int y = lblTop.Location.Y;
            for (int i = 0; i < uiTopMotors.Length; i++)
            {
                uiTopMotors[i] = GetOvalShapeAddContainer(x, lblTop.Location.Y, out pnlTopMotors[i]);
                uiBotMotors[i] = GetOvalShapeAddContainer(x, lblBot.Location.Y, out pnlBotMotors[i]);
                uiCoolMotors[i] = GetOvalShapeAddContainer(x, lblCool.Location.Y, out pnlCoolMotors[i]);
                x += WIDTH;
            }

            x = lblTop.Right;
            for (int i = 0; i < 3; i++)
            {
                uiFmsCirculatingMotors[i] = GetOvalShapeAddContainer(x, lblFmsCirculating.Top, out pnlFmsCirculatingMotors[i]);
                x += WIDTH;
            }

            x = lblTop.Right;
            for (int i = 0; i < 6; i++)
            {
                uiFmsCoolingMotors[i] = GetOvalShapeAddContainer(x, lblFmsCooling.Top, out pnlFmsCoolingMotors[i]);
                x += WIDTH;
            }

            x = lblTop.Right;
            for (int i = 0; i < 2; i++)
            {
                uiAutoCleaningMotors[i] = GetOvalShapeAddContainer(x, lblAutoCleaning.Top, out pnlAutoCleaningMotors[i]);
                x += WIDTH;
            } 
            #endregion
        }

        public void UpdateUi()
        {
            UpdateUiHeatTopOverheatStates();
            UpdateUiHeatBotOverheatStates();
            UpdateUiCoolOverheatStates();
            UpdateUiFmsCirculatingMotors();
            UpdateUiFmsCoolingMotors();
            UpdateUiAutoCleaningMotors();
        }

        public void UpdateUiHeatTopOverheatStates()
        {
            int hexvalue = 0;
            var used = false;
            var stop = false;

            for( int i = 0; i < uiTopMotors.Length; i++ )
            {
                hexvalue = hexvalue == 0 ? 1 : hexvalue * 2;

                used = REF.IsOn( PREF.Get().SetTopMotorSensors, hexvalue );
                stop = REF.IsOn( main.topSensorValue, hexvalue );

                pnlTopMotors[i].Visible = used;

                uiTopMotors[i].Visible = used;
                uiTopMotors[i].FillColor = used ? stop ? Color.Red : Color.Green : Color.DarkSlateGray;
            }
        }

        public void UpdateUiHeatBotOverheatStates()
        {
            int hexvalue = 0;
            var used = false;
            var stop = false;

            for( int i = 0; i < uiTopMotors.Length; i++ )
            {
                hexvalue = hexvalue == 0 ? 1 : hexvalue * 2;

                used = REF.IsOn( PREF.Get().SetBottomMotorSensors, hexvalue );
                stop = REF.IsOn( main.bottomSensorValue, hexvalue );

                pnlBotMotors[i].Visible = used;

                uiBotMotors[i].Visible = used;
                uiBotMotors[i].FillColor = used ? stop ? Color.Red : Color.Green : Color.DarkSlateGray;
            }
        }

        public void UpdateUiCoolOverheatStates()
        {
            int hexvalue = 0;
            var used = false;
            var stop = false;

            for( int i = 0; i < uiTopMotors.Length; i++ )
            {
                hexvalue = hexvalue == 0 ? 1 : hexvalue * 2;

                used = REF.IsOn( PREF.Get().SetCoolMotorSensors, hexvalue );
                stop = REF.IsOn( main._coolMotorsError, hexvalue );

                pnlCoolMotors[i].Visible = used;

                uiCoolMotors[i].Visible = used;
                uiCoolMotors[i].FillColor = used ? stop ? Color.Red : Color.Green : Color.DarkSlateGray;
            }
        }

        public void UpdateUiFmsCirculatingMotors()
        {
            var used = false;
            var stop = false;

            for( int i = 0; i < PREF2.Get.FMSOverheat_EnableMotors.Length; i++ )
            {
                used = PREF2.Get.FMSOverheat_EnableMotors[i];
                stop = PV.Get.FmsCirculatingMotorErrors[i];

                pnlFmsCirculatingMotors[i].Visible = used;

                uiFmsCirculatingMotors[i].Visible = used;
                uiFmsCirculatingMotors[i].FillColor = used ? stop ? Color.Red : Color.Green : Color.DarkSlateGray;
            }
        }

        public void UpdateUiFmsCoolingMotors()
        {
            var used = false;
            var stop = false;

            for( int i = 0; i < PREF2.Get.FMSMotion_EnableMotors.Length; i++ )
            {
                used = PREF2.Get.FMSMotion_EnableMotors[i];
                stop = PV.Get.FmsCoolingMotorErrors[i];

                pnlFmsCoolingMotors[i].Visible = used;

                uiFmsCoolingMotors[i].Visible = used;
                uiFmsCoolingMotors[i].FillColor = used ? stop ? Color.Red : Color.Green : Color.DarkSlateGray;
            }
        }

        public void UpdateUiAutoCleaningMotors()
        {
            var used = false;
            var stop = false;

            for (int i = 0; i < PREF2.Get.UseAutoCleaningMotors?.Length; i++)
            {
                used = PREF2.Get.UseAutoCleaningMotors[i];
                stop = PV.Get.AutoCleaningMotorErrors[i];

                pnlAutoCleaningMotors[i].Visible = used;

                uiAutoCleaningMotors[i].Visible = used;
                uiAutoCleaningMotors[i].FillColor = used ? stop ? Color.Red : Color.Green : Color.DarkSlateGray;
            }
        }

        private Microsoft.VisualBasic.PowerPacks.OvalShape GetOvalShapeAddContainer( int x, int y, out Panel p )
        {
            Microsoft.VisualBasic.PowerPacks.OvalShape shape = new Microsoft.VisualBasic.PowerPacks.OvalShape();

            shape.BackColor = System.Drawing.Color.Black;
            shape.FillColor = System.Drawing.Color.DarkSlateGray;
            shape.FillGradientColor = System.Drawing.Color.Wheat;
            shape.FillGradientStyle = Microsoft.VisualBasic.PowerPacks.FillGradientStyle.Central;
            shape.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid;
            shape.Location = new System.Drawing.Point( 10, 6 );
            shape.SelectionColor = System.Drawing.Color.Transparent;
            shape.Size = new System.Drawing.Size( 20, 20 );

            Microsoft.VisualBasic.PowerPacks.ShapeContainer shapeContainer = new Microsoft.VisualBasic.PowerPacks.ShapeContainer();

            shapeContainer.Location = new System.Drawing.Point( 0, 0 );
            shapeContainer.Margin = new System.Windows.Forms.Padding( 0 );
            shapeContainer.Shapes.AddRange( new Microsoft.VisualBasic.PowerPacks.Shape[] { shape } );
            shapeContainer.Size = new System.Drawing.Size( 39, 31 );
            shapeContainer.TabStop = false;

            p = new Panel();
            p.BorderStyle = BorderStyle.FixedSingle;
            p.Controls.Add( shapeContainer );
            p.Location = new Point( x, y );
            p.Size = new Size( WIDTH, 33 );

            customPanel6.Controls.Add( p );

            return shape;
        }

        private void btnCancel_Click( object sender, EventArgs e )
        {
            this.DialogResult = DialogResult.Cancel;
        }

        protected override bool ProcessCmdKey( ref Message msg, Keys keyData )
        {
            bool ret = base.ProcessCmdKey( ref msg, keyData );
            if( !ret )
            {
                if( keyData == (Keys.Escape) )
                {
                    this.DialogResult = DialogResult.Cancel;
                    return true;
                }
                else if( keyData == (Keys.F1) )
                {
                    Main.ShowDialog_Help( 6 );
                }
            }
            return ret;
        }

        private void MotorSensorStatusDialog_Shown( object sender, EventArgs e )
        {
            Text = Langs.BlowMotorStopInfo;
            lblTop.Text = Langs.TOP;
            lblBot.Text = Langs.BOTTOM;
            lblCool.Text = Langs.COOL;
            lblFmsCirculating.Text = Langs.FmsCirculating;
            lblFmsCooling.Text = Langs.FmsCooling;
            lblAutoCleaning.Text = Langs.AutoCleaning;
            btnCancel.Text = Langs.BUTTON_CLOSE;
        }

        private void MotorSensorStatusDialog_FormClosing( object sender, FormClosingEventArgs e )
        {
            main._shouldShowMotorsErrorViewer = false;
        }
    }
}
