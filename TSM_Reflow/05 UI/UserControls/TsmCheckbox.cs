using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TSM_Reflow.Controls
{
    public partial class TsmCheckbox : UserControl
    {
        Font mainFont = new Font("맑은 고딕", 9, FontStyle.Bold);
        Font subFont = new Font("맑은 고딕", 9);

        public string Title { set { uiLbl_Name.Text = value; } }
        public string SubTitle { set { uiCbx_Val.Text = value; } }
        public bool Checked { get { return uiCbx_Val.Checked; } set { uiCbx_Val.Checked = value; } }

        public TsmCheckbox()
        {
            InitializeComponent();
            this.MinimumSize = new Size(0, 22);
            uiLbl_Name_Init();
            uiCbx_Val_Init();
        }

        void uiLbl_Name_Init()
        {
            uiLbl_Name.Dock = DockStyle.Fill;
            uiLbl_Name.Text = "Name";
            uiLbl_Name.TextAlign = ContentAlignment.MiddleLeft;
            uiLbl_Name.Font = mainFont;
            uiLbl_Name.ForeColor = Color.White;
            uiLbl_Name.BackColor = Color.DarkGray;
            uiLbl_Name.AutoSize = false;
            uiLbl_Name.Margin = new Padding(1);
        }

        void uiCbx_Val_Init()
        {
            uiCbx_Val.Dock = DockStyle.Fill;
            uiCbx_Val.Text = "Use";
            uiCbx_Val.TextAlign = ContentAlignment.MiddleLeft;
            uiCbx_Val.Font = subFont;
            uiCbx_Val.ForeColor = Color.Black;
            uiCbx_Val.BackColor = Color.Transparent;
            uiCbx_Val.AutoSize = false;
            uiCbx_Val.Margin = new Padding(1);
        }
    }
}
