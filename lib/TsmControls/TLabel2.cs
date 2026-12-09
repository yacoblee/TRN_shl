using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.ComponentModel;
using System.Drawing;

namespace TsmControls
{
    public class TLabel2 : Label
    {
        [DefaultValue(typeof(bool), "true")]
        protected override bool DoubleBuffered
        {
            get
            {
                return base.DoubleBuffered;
            }
            set
            {
                base.DoubleBuffered = value;
            }
        }

        [DefaultValue(typeof(bool), "false")]
        public override bool AutoSize
        {
            get
            {
                return base.AutoSize;
            }
            set
            {
                base.AutoSize = value;
            }
        }

        [DefaultValue( ImageLayout.Stretch )]
        public override ImageLayout BackgroundImageLayout
        {
            get
            {
                return base.BackgroundImageLayout;
            }
            set
            {
                base.BackgroundImageLayout = value;
            }
        }

        [DefaultValue( typeof( Font ), "Arial, 10pt, style=Bold" )]
        public override System.Drawing.Font Font
        {
            get
            {
                return base.Font;
            }
            set
            {
                base.Font = value;
            }
        }

        [DefaultValue( ContentAlignment.MiddleCenter )]
        public override ContentAlignment TextAlign
        {
            get
            {
                return base.TextAlign;
            }
            set
            {
                base.TextAlign = value;
            }
        }

        [DefaultValue( typeof( Color ), "ControlDarkDark" )]
        public override Color BackColor
        {
            get
            {
                return base.BackColor;
            }
            set
            {
                base.BackColor = value;
            }
        }

        [DefaultValue( typeof( Color ), "ControlLightLight" )]
        public override Color ForeColor
        {
            get
            {
                return base.ForeColor;
            }
            set
            {
                base.ForeColor = value;
            }
        }

        public TLabel2()
        {
            DoubleBuffered = true;
            AutoSize = false;
            BackgroundImageLayout = ImageLayout.Stretch;
            Font = new Font( "Arial", 10, FontStyle.Bold );
            TextAlign = ContentAlignment.MiddleCenter;
            BackColor = SystemColors.ControlDarkDark;
            ForeColor = SystemColors.ControlLightLight;
        }

        protected override void OnCreateControl()
        {
            base.OnCreateControl();

            //DoubleBuffered = true;
            //AutoSize = false;
            //BackgroundImageLayout = ImageLayout.Stretch;
            //Font = new Font( "Arial", 10, FontStyle.Bold );
            //TextAlign = ContentAlignment.MiddleCenter;
            //BackColor = SystemColors.ControlDarkDark;
            //ForeColor = SystemColors.ControlLightLight;
        }
    }
}
