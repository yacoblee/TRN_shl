using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace TSM_Reflow
{
    /// <summary>
    /// PLC 통신에러를 포함한 알람
    /// </summary>
    public partial class Alarms
    {
        private static readonly object _Lock = new object();
        private static Alarms _Alarms;

        public static Alarms Get()
        {
            if (_Alarms == null)
            {
                lock (_Lock)
                {
                    _Alarms = new Alarms();
                }
            }
            return _Alarms;
        }

        public event TEvent<Alarm> Level_SettingChanged;
        public event TEvent<Alarm> Lamp_SettingChanged;
        public event TEvent<Alarm> Title_SettingChanged;
        public event TEvent<Alarm> SMEMA_SettingChanged;
        public event TEvent<Alarm> POP_SettingChanged;
        public event TEvent<Alarm> Error_StateChanged;

        private List<Alarm> _AlarmList = new List<Alarm>();
        private int AL_RPPM_ERROR = 21;
        private int AL_MOTOR_STOP = 32;
        private int AL_SCANNER_ERROR = 33;

        public int Count
        {
            get { return _AlarmList.Count; }
        }

        public Alarms()
        {
            for( int i = 0; i < 50; i++ )
            {
                // Warning Grade.
                if( i == 3 || i == 15 || i == 17 || i == 20 || i == 22 || i == 23 || ( 34 <= i && i <= 49 ) )
                {
                    Add( new Alarm( i, PREF.Get().AlarmMsgs[i], (i == AL_MOTOR_STOP || i == AL_SCANNER_ERROR || i == AL_RPPM_ERROR) ? true : false ) { Level = 4 } );
                }
                // Critical Warning Grade.
                else if( i == 10 || i == 13 || i == 14 || i == 19 || i == 30 )
                {
                    Add( new Alarm( i, PREF.Get().AlarmMsgs[i], (i == AL_MOTOR_STOP || i == AL_SCANNER_ERROR || i == AL_RPPM_ERROR) ? true : false ) { Level = 8 } );
                }
                else
                {
                    Add( new Alarm( i, PREF.Get().AlarmMsgs[i], (i == AL_MOTOR_STOP || i == AL_SCANNER_ERROR || i == AL_RPPM_ERROR) ? true : false ) );
                }
            }
            
            Add( new Alarm( 50, Langs.MESSAGE_COMMUNICATION_ERROR ) { Level = 2 } );

            for (int i = 0; i < 16; i++)
            {
                Add(new Alarm(51 + i, PREF.Get().AlarmMsgs[50 + i]));
            }

            // 261107 jdh 알람5 추가
            for (int i = 0; i < 16; i++)
            {
                Add(new Alarm(67 + i, PREF.Get().AlarmMsgs[66 + i]));
            }

            // Subscribe Events.
            for ( int i = 0; i < _AlarmList.Count; i++ )
            {
                _AlarmList[i].Level_SettingChanged += Alarm_Level_SettingChanged;
                _AlarmList[i].Lamp_SettingChanged += Alarm_Lamp_SettingChanged;
                _AlarmList[i].Title_SettingChanged += Alarm_Title_SettingChanged;
                _AlarmList[i].SMEMA_SettingChanged += Alarm_SMEMA_SettingChanged;
                _AlarmList[i].POP_SettingChanged += Alarm_POP_SettingChanged;
                _AlarmList[i].Error_StateChanged += Alarm_Error_StateChanged;
            }
        }

        public Alarm this[int i]
        {
            get { return _AlarmList[i]; }
            set { _AlarmList[i] = value; }
        }

        public void Add( Alarm alarm )
        {
            _AlarmList.Add( alarm );
        }

        protected void Alarm_Error_StateChanged( object s, params object[] e )
        {
            var alarm = s as Alarm;
            Error_StateChanged?.Invoke( this, alarm );
        }

        protected void Alarm_POP_SettingChanged( object s, params object[] e )
        {
            var alarm = s as Alarm;
            POP_SettingChanged?.Invoke( this, alarm );
        }

        protected void Alarm_SMEMA_SettingChanged( object s, params object[] e )
        {
            var alarm = s as Alarm;
            SMEMA_SettingChanged?.Invoke( this, alarm );
        }

        protected void Alarm_Title_SettingChanged( object s, params object[] e )
        {
            var alarm = s as Alarm;
            Title_SettingChanged?.Invoke( this, alarm );
        }

        protected void Alarm_Lamp_SettingChanged( object s, params object[] e )
        {
            if( s is Alarm alarm )
            {
                Lamp_SettingChanged?.Invoke( this, alarm );
            }
        }

        protected void Alarm_Level_SettingChanged( object s, params object[] e )
        {
            if( s is Alarm alarm )
            {
                Level_SettingChanged?.Invoke( this, alarm );
            }
        }
    }
}
