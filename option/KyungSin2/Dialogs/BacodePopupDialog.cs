using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace KyungSin2
{
    public partial class BacodePopupDialog : Form
    {
        public bool Showed { get; set; } = false;

        public BacodePopupDialog()
        {
            InitializeComponent();
        }

        public void SetBarcode( string barcode )
        {
            uiLbl_Barcode.Text = barcode;
        }

        protected override void OnShown( EventArgs e )
        {
            Showed = true;
            base.OnShown( e );
        }

        protected override void OnClosed( EventArgs e )
        {
            Showed = false;
            base.OnClosed( e );
        }
    }
}
