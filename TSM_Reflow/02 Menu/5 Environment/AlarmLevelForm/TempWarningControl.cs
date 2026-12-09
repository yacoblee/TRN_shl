using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TSM_Reflow.Environment
{
    public partial class TempWarningControl : UserControl
    {
        private readonly int MAX_INFO = 4;
        private readonly int FONT_SIZE = 9;
        private readonly string FONT = "나눔바른고딕";

        private List<Label> uiNames;
        private List<TextBox> uiValues;
        private List<Label> uiUnits;

        public bool ShowEnt { set {
                this.Invoke( new Action( () => {
                    uiNames[1].Visible = value;
                    uiValues[1].Visible = value;
                    uiUnits[1].Visible = value;
                } ) );
            }
        }
        public bool ShowCool {
            set {
                this.Invoke( new Action( () => {
                    uiNames[2].Visible = value;
                    uiValues[2].Visible = value;
                    uiUnits[2].Visible = value;
                } ) );
            }
        }

        public bool ShowExit
        {
            set
            {
               this?.Invoke(new Action(() =>
                {
                    uiNames[3].Visible = value;
                    uiValues[3].Visible = value;
                    uiUnits[3].Visible = value;
                }));
            }
        }

        public string this[int idx] {
            get { return uiValues[idx].Text; }
            set { uiValues[idx].Text = value; }
        }

        public TempWarningControl()
        {
            InitializeComponent();

            this.AutoSize = false;
            this.Margin = new Padding( 0 );
            this.Padding = new Padding( 0 );
            this.Size = new Size( 240, 23 );

            RedeployControls();
        }

        public void SetNames( string heat, string ent, string cool, string exit )
        {
            if( uiNames != null && uiNames.Count == 4 ) {
                uiNames[0].Text = heat;
                uiNames[1].Text = ent;
                uiNames[2].Text = cool;
                uiNames[3].Text = exit;
            }
        }

        private void RedeployControls()
        {
            uiPnlBase.AutoSize = false;
            uiPnlBase.Margin = new Padding( 0 );
            uiPnlBase.Padding = new Padding( 0 );
            uiPnlBase.Location = new Point( 0, 0 );
            //uiPnlBase.Size = new Size( 240, 23 );

            uiPnlBase.Dock = DockStyle.Fill;
            uiPnlBase.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            uiPnlBase.GrowStyle = TableLayoutPanelGrowStyle.AddColumns;

            uiPnlBase.ColumnStyles[0].SizeType = SizeType.Absolute;
            uiPnlBase.ColumnStyles[0].Width = 30;
            uiPnlBase.ColumnStyles[1].SizeType = SizeType.Absolute;
            uiPnlBase.ColumnStyles[1].Width = 30;
            uiPnlBase.ColumnStyles[2].SizeType = SizeType.Absolute;
            uiPnlBase.ColumnStyles[2].Width = 10;

            uiPnlBase.ColumnStyles[3].SizeType = SizeType.Absolute;
            uiPnlBase.ColumnStyles[3].Width = 30;
            uiPnlBase.ColumnStyles[4].SizeType = SizeType.Absolute;
            uiPnlBase.ColumnStyles[4].Width = 30;
            uiPnlBase.ColumnStyles[5].SizeType = SizeType.Absolute;
            uiPnlBase.ColumnStyles[5].Width = 10;

            uiPnlBase.ColumnStyles[6].SizeType = SizeType.Absolute;
            uiPnlBase.ColumnStyles[6].Width = 30;
            uiPnlBase.ColumnStyles[7].SizeType = SizeType.Absolute;
            uiPnlBase.ColumnStyles[7].Width = 30;
            uiPnlBase.ColumnStyles[8].SizeType = SizeType.Absolute;
            uiPnlBase.ColumnStyles[8].Width = 10;

            uiPnlBase.ColumnStyles[9].SizeType = SizeType.Absolute;
            uiPnlBase.ColumnStyles[9].Width = 30;
            uiPnlBase.ColumnStyles[10].SizeType = SizeType.Absolute;
            uiPnlBase.ColumnStyles[10].Width = 30;
            uiPnlBase.ColumnStyles[11].SizeType = SizeType.Absolute;
            uiPnlBase.ColumnStyles[11].Width = 12;

            uiNames = new List<Label>();
            uiValues = new List<TextBox>();
            uiUnits = new List<Label>();

            for( int idx = 0; idx < MAX_INFO; idx++ ) {
                uiNames.Add( new Label() );
                uiValues.Add( new TextBox() );
                uiUnits.Add( new Label() );

                int idx2 = 3 * idx;
                uiPnlBase.Controls.Add( uiNames[idx], idx2, 0 );
                uiPnlBase.Controls.Add( uiValues[idx], idx2 + 1, 0 );
                uiPnlBase.Controls.Add( uiUnits[idx], idx2 + 2, 0 );
            }

            for( int idx = 0; idx < MAX_INFO; idx++ ) {
                uiNames[idx].Margin = new System.Windows.Forms.Padding( 0 );
                uiNames[idx].Padding = new System.Windows.Forms.Padding( 0 );
                uiNames[idx].Dock = DockStyle.Fill;
                uiNames[idx].Font = new System.Drawing.Font( FONT, FONT_SIZE );
                uiNames[idx].TextAlign = ContentAlignment.MiddleLeft;
                uiNames[idx].AutoSize = false;

                uiValues[idx].Margin = new System.Windows.Forms.Padding( 0 );
                uiValues[idx].Padding = new System.Windows.Forms.Padding( 0 );
                uiValues[idx].Dock = DockStyle.Fill;
                uiValues[idx].Font = new System.Drawing.Font( FONT, FONT_SIZE );

                uiUnits[idx].Margin = new System.Windows.Forms.Padding( 0 );
                uiUnits[idx].Padding = new System.Windows.Forms.Padding( 0 );
                uiUnits[idx].Dock = DockStyle.Fill;
                uiUnits[idx].Font = new System.Drawing.Font( FONT, FONT_SIZE );
                uiUnits[idx].TextAlign = ContentAlignment.MiddleLeft;
                uiUnits[idx].AutoSize = false;
            }

            uiNames[0].Text = "히팅";
            uiNames[1].Text = "입구";
            uiNames[2].Text = "쿨링";
            uiNames[3].Text = "출구";

            uiUnits[0].Text = "℃";
            uiUnits[1].Text = "℃";
            uiUnits[2].Text = "℃";
            uiUnits[3].Text = "℃";
        }
    }
}
