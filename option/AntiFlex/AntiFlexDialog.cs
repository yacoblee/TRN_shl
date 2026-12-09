using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TsmReference;

namespace Option.AntiFlex
{
    public partial class AntiFlexDialog : Form
    {
        public enum PLC_MAP {
            AntiFlexF1 = 6018,
            AntiFlexF2 = 6012,
            AntiFlexF3 = 6016,
            AntiFlexR1 = 6180,
            AntiFlexR2 = 6188,
            AntiFlexR3 = 6196,
            AntiFlexC1 = 6010,
            AntiFlexC2 = 6014,
        }

        public event TEvent Apply;

        public AntiFlexDialog()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        public void Initialize(params int[] values)
        {
            if (values.Length != 8)
            {
                //NLogger<AntiFlexDialog>.GetLogger( "Error" ).Error( "The number of the parameters aren't 8." );
                MessageBox.Show( "The number of the parameters aren't 8." );
            }

            // Front
            uiTbxPcbLengthF.Text = values[0].ToString();
            uiTbxPinPointF.Text = values[1].ToString();
            uiTbxLimitF.Text = values[2].ToString();

            // Rear
            uiTbxPcbLengthR.Text = values[3].ToString();
            uiTbxPinPointR.Text = values[4].ToString();
            uiTbxLimitR.Text = values[5].ToString();

            //Common
            uiTbxSetPoint.Text = values[6].ToString();
            uiTbxOffset.Text = values[7].ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Apply.IsNull())
                return;

            Apply( this,
                //Front
                uiTbxPcbLengthF.Text.ToInt(),
                uiTbxPinPointF.Text.ToInt(),
                uiTbxLimitF.Text.ToInt(),
                //Rear
                uiTbxPcbLengthR.Text.ToInt(),
                uiTbxPinPointR.Text.ToInt(),
                uiTbxLimitR.Text.ToInt(),
                //Common
                uiTbxSetPoint.Text.ToInt(),
                uiTbxOffset.Text.ToInt()
                );

            this.Close();
        }
    }
}
