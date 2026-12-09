using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace RegulatorPressureMonitor
{
    public class RegulatorMonitorMain : IRegulatorMonitor
    {
        private IRF _rf;
        private RegulatorPressureView[] _RegulatorPressureViews;

        public RegulatorMonitorMain(IRF rf)
        {
            _rf = rf;

            if (_RegulatorPressureViews == null)
            {
                _RegulatorPressureViews = new RegulatorPressureView[5];

                for (int i = 0; i < _RegulatorPressureViews?.Length; i++)
                {
                    _RegulatorPressureViews[i] = new RegulatorPressureView(i, this);
                    _RegulatorPressureViews[i].LimitExceededChanged += RegulatorPressureViews_LimitExceededChanged;
                    if (CFG.Get.Enableds[i])
                        _rf.AddRegulatorPressureMonitor(_RegulatorPressureViews[i]);
                }
            }
        }

        public void Dispose()
        {
            CFG.Set();

            if (_RegulatorPressureViews != null)
            {
                for (int i = 0; i < _RegulatorPressureViews?.Length; i++)
                {
                    _rf.RemoveRegulatorPressureMonitor(_RegulatorPressureViews[i]);

                    _RegulatorPressureViews[i].Dispose();
                    _RegulatorPressureViews[i] = null;
                }
            }
        }

        public void SetConnected(bool connected)
        {
            for (int i = 0; i < _RegulatorPressureViews?.Length; i++)
            {
                if (_RegulatorPressureViews[i] != null)
                {
                    _RegulatorPressureViews[i].IsConnected = connected; 
                }
            }
        }

        private void RegulatorPressureViews_LimitExceededChanged(object s, int id, bool isExceeded)
        {
            if (_rf.Pv.ReflowMode == REFLOW_MODE.AUTO && isExceeded)
            {
                _rf.WriteAlarm4(14);
            }
        }

        #region update
        public void UpdatePv(int id, decimal value)
        {
            _RegulatorPressureViews?[id]?.UpdatePv(value);
        }

        public void UpdateUcl(int id, decimal value)
        {
            _RegulatorPressureViews?[id]?.UpdateUcl(value);
        }

        public void UpdateLcl(int id, decimal value)
        {
            _RegulatorPressureViews?[id]?.UpdateLcl(value);
        } 
        #endregion

        #region write
        public void WriteUcl(int id, decimal value)
        {
            switch (id)
            {
                case 0: _rf?.WriteCommandToPlc2(DM2.D155_RegulatorUcl1, value); break;
                case 1: _rf?.WriteCommandToPlc2(DM2.D156_RegulatorUcl2, value); break;
                case 2: _rf?.WriteCommandToPlc2(DM2.D157_RegulatorUcl3, value * 10); break;
                case 3: _rf?.WriteCommandToPlc2(DM2.D158_RegulatorUcl4, value * 10); break;
                case 4: _rf?.WriteCommandToPlc2(DM2.D159_RegulatorUcl5, value); break;
            }

        }

        public void WriteLcl(int id, decimal value)
        {
            switch (id)
            {
                case 0: _rf?.WriteCommandToPlc2(DM2.D150_RegulatorLcl1, value); break;
                case 1: _rf?.WriteCommandToPlc2(DM2.D151_RegulatorLcl2, value); break;
                case 2: _rf?.WriteCommandToPlc2(DM2.D152_RegulatorLcl3, value * 10); break;
                case 3: _rf?.WriteCommandToPlc2(DM2.D153_RegulatorLcl4, value * 10); break;
                case 4: _rf?.WriteCommandToPlc2(DM2.D154_RegulatorLcl5, value); break;
            }
        } 
        #endregion
    }
}
