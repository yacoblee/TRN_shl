using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;
using System.Runtime.Remoting.Messaging;

namespace SEMThailand
{
    public partial class UiCtrl_ProductionType : UserControl
    {
        public event TEvent MassProductionChecked;
        public event TEvent TestProductionChecked;

        private readonly Color ON = Color.Green;
        private readonly Color OFF = Color.Transparent;

        public UiCtrl_ProductionType()
        {
            InitializeComponent();
            uiRdo_MassProduction.Checked = true;
        }

        public void SetType( SV.PRODTYPE type )
        {
            try
            {
                BeginInvoke( new Action( () =>
                {
                    switch( type )
                    {
                        case SV.PRODTYPE.MASS:
                            uiRdo_MassProduction.Checked = true;
                            break;
                        case SV.PRODTYPE.TEST:
                            uiRdo_TestProduction.Checked = true;
                            break;
                    }
                } ) );
            }
            catch(Exception ex )
            {
                //MES.//SemtMesLogger.Error( ex );
            }
        }

        private void uiRdo_MassProduction_CheckedChanged( object sender, EventArgs e )
        {
            uiRdo_MassProduction.BackColor = uiRdo_MassProduction.Checked ? ON : OFF;
            if( uiRdo_MassProduction.Checked )
            {
                MassProductionChecked?.BeginInvoke( this, null, new AsyncCallback((ar) =>
                {
                    try
                    {
                        var result = ar as AsyncResult;
                        var caller = result.AsyncDelegate as TEvent;
                        caller.EndInvoke(ar);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }), null);
            }
        }

        private void uiRdo_TestProduction_CheckedChanged( object sender, EventArgs e )
        {
            uiRdo_TestProduction.BackColor = uiRdo_TestProduction.Checked ? ON : OFF;
            if( uiRdo_TestProduction.Checked )
            {
                TestProductionChecked?.BeginInvoke( this, null, new AsyncCallback((ar) =>
                {
                    try
                    {
                        var result = ar as AsyncResult;
                        var caller = result.AsyncDelegate as TEvent;
                        caller.EndInvoke(ar);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }), null);
            }
        }
    }
}
