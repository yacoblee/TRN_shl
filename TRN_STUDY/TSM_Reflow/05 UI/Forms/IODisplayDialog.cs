using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace TSM_Reflow.UI_Forms
{
    using UI_Controls;

    public partial class IODisplay : Form
    {
        public enum ID
        {
            D1205 = 0,
            D1206,
            D1207,
        }

        private List<IOControl> iOControls = new List<IOControl>();

        public IODisplay()
        {
            InitializeComponent();

            for( int i = 0; i < 3; i++ )
            {
                iOControls.Add( new IOControl() { Title = ((ID)i).ToString() } );
                //iOControls.Add( new IOControl() { Title = "D1206" } );
                //iOControls.Add( new IOControl() { Title = "D1207" } );
            }

            for( int i = 0; i < iOControls.Count; i++ )
            {
                panel.Controls.Add( iOControls[i] );
            }
        }

        public void SetValue( ID id, int value )
        {
            iOControls[(int)id].Data = (ushort)value;
        }
    }
}
