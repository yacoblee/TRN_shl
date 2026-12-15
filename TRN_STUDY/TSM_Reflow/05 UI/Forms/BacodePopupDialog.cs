using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TSM_Reflow.Dialog
{
    public partial class BacodePopupDialog : Form
    {
        Label barcodeLabel = null;

        public string Barcode
        {
            get { return barcodeLabel.Text; }
            set
            {
                barcodeLabel.Text = value;
                Show();
            }
        }

        public BacodePopupDialog()
        {
            InitializeComponent();

            this.ControlBox = false;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point( 0, 0 );
            this.TopMost = true;

            uiLbl_Barcode_Init();
        }
        void uiLbl_Barcode_Init()
        {
            barcodeLabel = new Label()
            {
                Font = new System.Drawing.Font( "맑은 고딕", 30, FontStyle.Bold ),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.WhiteSmoke,
                BackColor = Color.SteelBlue,
                Dock = DockStyle.Fill,
                Text = string.Empty,
                Margin = new Padding( 3 ),
            };

            this.Controls.Add( barcodeLabel );
        }
    }
}
