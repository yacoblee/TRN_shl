using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace HSMS
{
    public partial class TerminalMSG : Form
    {
        private int fontSize = 15;

        public TerminalMSG()
        {
            InitializeComponent();
        }

        public void SetText(string strMessage) {
            textError.Text = strMessage;
            this.ShowDialog();
        }

        public void SetFontSize(int size) {
            if (size >= 10) {
                fontSize = size;
            }
            this.textError.Font = new System.Drawing.Font( "맑은 고딕", fontSize, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)) );
        }

        private void button2_Click(object sender, EventArgs e) {
            if (fontSize >= 10) {
                fontSize -= 4;
                this.textError.Font = new System.Drawing.Font( "맑은 고딕", fontSize, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)) );
            }
        }

        private void button1_Click(object sender, EventArgs e) {
            if (fontSize <= 150) {
                fontSize += 4;
                this.textError.Font = new System.Drawing.Font( "맑은 고딕", fontSize, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)) );

            }
        }

        private void TerminalMSG_Shown(object sender, EventArgs e) {
            buttonClose.Text = "Close";

            buttonClose.Focus();
        }

        private void buttonClose_Click( object sender, EventArgs e )
        {
            this.Close();
        }
    }
}
