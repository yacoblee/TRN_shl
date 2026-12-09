using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using TsmReference;


namespace TsmControls
{
    [Designer( typeof( UserControlDesigner ) )]
    public partial class TGroupBox : UserControl
    {
        [Browsable( true )]
        public event TEvent<bool> _CheckedChanged;

        [Browsable( true )]
        public string _Title { get => uiLblTitle.Text; set => uiLblTitle.Text = value; }

        [Browsable( true )]
        public string _UseText { get => uiChkEnabled.Text; set => uiChkEnabled.Text = value; }

        [Browsable( true )]
        public bool _UseShow
        {
            get => uiChkEnabled.Visible;
            set
            {
                if( uiChkEnabled.Visible != value )
                {
                    uiChkEnabled.Visible = value;
                    _CheckedChanged?.Invoke( this, value );
                }
            }
        }

        [Browsable( true )]
        public bool _UseChecked
        {
            get => uiChkEnabled.Checked;
            set
            {
                if( uiChkEnabled.Checked != value )
                {
                    uiChkEnabled.Checked = value;
                    _CheckedChanged?.Invoke( this, value );
                }
            }
        }

        [DesignerSerializationVisibility( DesignerSerializationVisibility.Content )]
        public Panel Contents => ContentsPanel;

        public TGroupBox()
        {
            InitializeComponent();

            if( _UseShow )
            {
                ContentsPanel.Visible = uiChkEnabled.Checked;
            }
            else
            {
                ContentsPanel.Visible = true;
            }
        }

        private void uiChkEnabled_CheckedChanged( object sender, EventArgs e )
        {
            if( _UseShow )
            {
                ContentsPanel.Visible = uiChkEnabled.Checked;
            }
            else
            {
                ContentsPanel.Visible = true;
            }
        }
    }

    public class UserControlDesigner : ControlDesigner
    {
        public override void Initialize( System.ComponentModel.IComponent component )
        {
            base.Initialize( component );

            this.EnableDesignMode( ( (TGroupBox)this.Control ).Contents, "Contents" );
        }
    }
}
