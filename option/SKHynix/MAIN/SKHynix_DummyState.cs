using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;
using HSMS;
using System.Threading.Tasks;

namespace SKHynix
{
    public partial class SKHynix_MES
    {
        public void SetDummyMode( bool on, int count = 0 )
        {
            //if( PV.Get().CtrlMode == PV.CTRL_MODE.Offline )
            //{
            //    logger.Info( $"SetDummyMode({on}, {count}) | Offline이므로 보고 X." );
            //    return;
            //}

            if( on )
            {
                if( PV.Get().DummyMode != PV.DUMMY_MODE.ON )
                {
                    PV.Get().DummyMode = PV.DUMMY_MODE.ON;
                    PV.Get().DummyCountSV = count;
                    PV.Get().DummyCountPV = 0;
                    SVID_SetValue( 1024, (int)PV.Get().DummyMode );
                    SendEvent(CEID.RecipeSelect );
                    DummyQuantityChanged?.Invoke( this, PV.Get().DummyCountSV, PV.Get().DummyCountPV );
                }
            }
            else
            {
                if( PV.Get().DummyMode != PV.DUMMY_MODE.OFF )
                {
                    PV.Get().DummyMode = PV.DUMMY_MODE.OFF;
                    PV.Get().DummyCountSV = 0;
                    PV.Get().DummyCountPV = 0;
                    SVID_SetValue( 1024, (int)PV.Get().DummyMode );
                    SendEvent(CEID.RecipeSelect );
                    DummyQuantityChanged?.Invoke( this, PV.Get().DummyCountSV, PV.Get().DummyCountPV );
                }
            }
        }

        private void CheckDummyMode()
        {
            if( PV.Get().DummyMode == PV.DUMMY_MODE.ON )
            {
                PV.Get().DummyCountPV++;
                DummyQuantityChanged?.Invoke( this, PV.Get().DummyCountSV, PV.Get().DummyCountPV );

                if( PV.Get().DummyCountSV != 0 && PV.Get().DummyCountPV == PV.Get().DummyCountSV )
                {
                    SetDummyMode( false );
                }
            }
        }
    }
}
