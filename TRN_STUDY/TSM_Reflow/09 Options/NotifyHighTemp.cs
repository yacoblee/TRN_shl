using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace TSM_Reflow
{
    public class NotifyHighTemp
    {
        private PLCSerialPort m_serial;
        private int m_alarmState;

        public NotifyHighTemp(PLCSerialPort serial, int alarmState) {
            m_serial = serial;
            m_alarmState = alarmState;

            NotifyAlarm();
        }

        private void NotifyAlarm() {
            if (m_serial == null)
                return;

            //Utils.SetOn( m_alarmState, Utils.A10 );
            m_alarmState |= REF.B10;

            m_serial.Write( (int)DM.D43_PV_ALARM_OUTPUT, m_alarmState.ToString( "X4" ) );
        }
    }
}
