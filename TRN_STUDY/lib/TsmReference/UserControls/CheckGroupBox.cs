using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TsmReference
{
    public class CheckGroupBox : GroupBox
    {
        private CheckBox uiCheck;

        public override string Text
        {
            get
            {
                return uiCheck.Text;
            }
            set
            {
                uiCheck.Text = value;
            }
        }

        [DefaultValue(true)]
        [Browsable(true)]
        public bool Checked { get => uiCheck.Checked; set => uiCheck.Checked = value; }

        public CheckGroupBox()
        {
            base.Text = " ";

            uiCheck = new CheckBox();
            uiCheck.AutoSize = true;
            uiCheck.Parent = this;
            uiCheck.Location = new System.Drawing.Point(10, 0);
            uiCheck.CheckedChanged += UiCheck_CheckedChanged;
        }

        private void UiCheck_CheckedChanged(object sender, EventArgs e)
        {
            Enabled = uiCheck.Checked;
        }
    }
}
