using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;
using System.Runtime.Remoting.Messaging;

namespace TSM_Reflow
{
    public partial class Alarm
    {
        #region Private
        int _level;
        string _title;
        int _lamp;
        bool _smema;
        bool _pop;
        bool _error;
        bool _isNewAlarm = false;
        #endregion

        #region Public Properties

        public int ID { get; set; }

        public string Title
        {
            get { return _title; }
            set
            {
                if (_title != value)
                {
                    _title = value;
                    Title_SettingChanged?.BeginInvoke(this, null, new AsyncCallback(Title_SettingChangedCallback), null);
                }
            }
        }

        public int Level
        {
            get { return _level; }
            set
            {
                if (_level != value)
                {
                    _level = value;
                    OnLevel_SettingChanged();
                }
            }
        }

        public int Lamp
        {
            get { return _lamp; }
            set
            {
                if (_lamp != value)
                {
                    _lamp = value;

                    OnLamp_SettingChanged();
                }
            }
        }

        public bool Error
        {
            get { return _error; }
            set
            {
                if (_error != value)
                {
                    _error = value;
                    OnError_StateChanged();
                }
            }
        }

        public bool Disable
        {
            get
            {
                return REF.IsOn(Level, REF.B00);
            }
        }

        public bool SMEMA
        {
            get { return _smema; }
            set
            {
                if (_smema != value)
                {
                    _smema = value;
                    OnSmemaSettingChanged();
                }
            }
        }

        public bool POP
        {
            get { return _pop; }
            set
            {
                if (_pop != value)
                {
                    _pop = value;
                    OnPopSettingChanged();
                }
            }
        }

        public bool Use
        {
            get
            {
                return (this.Level & 1) == 1;
            }
        }

        public TOWER_LAMP LampState
        {
            get
            {
                var lamp = TOWER_LAMP.NONE;

                if (_lamp.IsBitOn(8))
                {
                    lamp |= TOWER_LAMP.Y;
                }
                else if (_lamp.IsBitOn(9))
                {
                    lamp |= TOWER_LAMP.G;
                }
                else if (_lamp.IsBitOn(10))
                {
                    lamp |= TOWER_LAMP.R;
                }

                return lamp;
            }
        }

        public ALARM_LEVEL LevelType
        {
            get
            {
                if (_isNewAlarm)
                {
                    if (_level.IsBitOn(11))
                        return ALARM_LEVEL.LV1;
                    else if (_level.IsBitOn(12))
                        return ALARM_LEVEL.LV2;
                    else if (_level.IsBitOn(13))
                        return ALARM_LEVEL.LV3;
                    else if (_level.IsBitOn(14))
                        return ALARM_LEVEL.LV4;
                    else
                        return ALARM_LEVEL.DISABLE;

                }
                else
                {
                    if (_level.IsBitOn(0))
                        return ALARM_LEVEL.DISABLE;
                    else if (_level.IsBitOn(1))
                        return ALARM_LEVEL.LV1;
                    else if (_level.IsBitOn(2))
                        return ALARM_LEVEL.LV2;
                    else if (_level.IsBitOn(3))
                        return ALARM_LEVEL.LV3;
                    else if (_level.IsBitOn(5))
                        return ALARM_LEVEL.LV4;
                    else
                        return ALARM_LEVEL.DISABLE;
                }
            }
        }

        public bool Enabled
        {
            get { return (Level & (_isNewAlarm ? 0xF800 : 0xFF)) > 1; }
        }

        public bool IsNewAlarm
        {
            get { return _isNewAlarm; }
            set { _isNewAlarm = value; }
        }

        #endregion

        public Alarm(int id, string title, bool isNewAlarm = false)
        {
            ID = id;
            Title = title;
            Level = 1 << 2; // LV
            Lamp = Lamp.SetBit(10);
            _isNewAlarm = isNewAlarm;
        }

        public override string ToString()
        {
            return Title + " : " + Level + " : " + SMEMA + " : " + POP;
        }

    }

    public partial class Alarm
    {
        public event TEvent Level_SettingChanged;
        
        private void OnLevel_SettingChanged()
        {
            Level_SettingChanged?.BeginInvoke(this, null, new AsyncCallback(Level_SettingChangedCallback), null);
        }
        
        private void Level_SettingChangedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        
        public event TEvent Lamp_SettingChanged;
        
        private void OnLamp_SettingChanged()
        {
            Lamp_SettingChanged?.BeginInvoke(this, null, new AsyncCallback(Lamp_SettingChangedCallback), null);
        }
        
        private void Lamp_SettingChangedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        
        public event TEvent Title_SettingChanged;
        
        private void Title_SettingChangedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        
        public event TEvent SMEMA_SettingChanged;
        
        private void OnSmemaSettingChanged()
        {
            SMEMA_SettingChanged?.BeginInvoke(this, new object[] { ID, _smema }, new AsyncCallback(SmemaSettingChangedCallback), null);
        }
        
        private void SmemaSettingChangedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        
        public event TEvent POP_SettingChanged;

        private void OnPopSettingChanged()
        {
            POP_SettingChanged?.BeginInvoke(this, new object[] { ID, _pop }, new AsyncCallback(PopSettingChangedCallback), null);
        }
        
        private void PopSettingChangedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
        
        public event TEvent Error_StateChanged;
        
        private void OnError_StateChanged()
        {
            Error_StateChanged?.BeginInvoke(this, null, new AsyncCallback(Error_StateChangedCallback), null);
        }
        
        private void Error_StateChangedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
    }
}
