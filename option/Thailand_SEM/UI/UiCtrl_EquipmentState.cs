using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SEMThailand
{
    public partial class UiCtrl_EquipmentState : UserControl
    {
        public enum STA { IDLE, RUN, STOP, SSTOP }
        private readonly Color idle = Color.Yellow;
        private readonly Color run = Color.Green;
        private readonly Color stop = Color.Orange;
        private readonly Color sstop = Color.Red;

        public UiCtrl_EquipmentState()
        {
            InitializeComponent();
        }

        public void SetMode( STA state )
        {
            try
            {
                BeginInvoke( new Action( () =>
                {
                    switch( state )
                    {
                        case STA.IDLE:
                            uiLbl_EquipState.Text = "IDLE";
                            uiLbl_EquipState.BackColor = idle;
                            break;

                        case STA.RUN:
                            uiLbl_EquipState.Text = "RUN";
                            uiLbl_EquipState.BackColor = run;
                            break;

                        case STA.STOP:
                            uiLbl_EquipState.Text = "STOP";
                            uiLbl_EquipState.BackColor = stop;
                            break;

                        case STA.SSTOP:
                            uiLbl_EquipState.Text = "SUDDEN STOP";
                            uiLbl_EquipState.BackColor = sstop;
                            break;
                    }
                } ) );
            }
            catch(Exception ex )
            {
                //MES.//SemtMesLogger.Error( ex );
            }
        }
    }
}
