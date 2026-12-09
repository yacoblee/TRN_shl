using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SEMThailand
{
    public class UiLbl_CommState : ToolStripLabel
    {
        protected readonly string OK = "CONNECTED";
        protected readonly string NG = "DISCONNECTED";

        public UiLbl_CommState() : base()
        {
            Font = new System.Drawing.Font( "Arial", 12, System.Drawing.FontStyle.Bold );
            BackColor = System.Drawing.Color.Red;
            ForeColor = System.Drawing.Color.Black;
            Text = "DISCONNECTED";
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            ToolTipText = "Connection State";
        }

        public void SetCommState( bool connected )
        {
            if( connected )
            {
                Text = OK;
                BackColor = System.Drawing.Color.DeepSkyBlue;
            }
            else
            {
                Text = NG;
                BackColor = System.Drawing.Color.Red;
            }
        }
    }
}
