using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace ExhaustDuctControl
{
    public class DuctControlMain : IExhaustDuctControlMain
    {
        private IRF _rf;
        private ExhaustDuctView[] _DuctControlViews;

        public DuctControlMain(IRF rf)
        {
            _rf = rf;

            if (_DuctControlViews == null)
            {
                _DuctControlViews = new ExhaustDuctView[4];

                for (int i = 0; i < _DuctControlViews?.Length; i++)
                {
                    _DuctControlViews[i] = new ExhaustDuctView(i, this) { Password = "tsm35491" };
                    _DuctControlViews[i].LimitExceededChanged += DuctControlViews_LimitExceededChanged;

                    if (CFG.Get.Enableds[i])
                    {
                        _rf.AddExhaustDuctControl(_DuctControlViews[i]);
                    }
                }
            }
        }

        public void Dispose()
        {
            //if (_logTimer != null)
            //{
            //    _logTimer.Stop();
            //    _logTimer.Elapsed -= _logTimer_Elapsed;
            //    _logTimer.Dispose();
            //    _logTimer = null;
            //}

            CFG.Set();

            if (_DuctControlViews != null)
            {
                for (int i = 0; i < _DuctControlViews?.Length; i++)
                {
                    _rf.RemoveExhaustDuctControl(_DuctControlViews[i]);

                    _DuctControlViews[i].LimitExceededChanged -= DuctControlViews_LimitExceededChanged;
                    _DuctControlViews[i].Dispose();
                    _DuctControlViews[i] = null;
                }
            }
        }

        public void SetConnected(bool connected)
        {
            for (int i = 0; i < _DuctControlViews?.Length; i++)
            {
                if (_DuctControlViews[i] != null)
                {
                    _DuctControlViews[i].IsConnected = connected;
                }
            }
        }

        private void DuctControlViews_LimitExceededChanged(object s, int id, bool isExceeded)
        {
            if (_rf.Pv.ReflowMode == REFLOW_MODE.AUTO && isExceeded)
            {
                _rf.WriteAlarm4(15);
            }
        }

        #region Update
        public void UpdatePressurePv(int id, decimal value)
        {
            _DuctControlViews?[id]?.UpdatePressurePv(value);
        }
        public void UpdatePressureUcl(int id, decimal value)
        {
            _DuctControlViews?[id]?.UpdatePressureUcl(value);
        }
        public void UpdatePressureLcl(int id, decimal value)
        {
            _DuctControlViews?[id]?.UpdatePressureLcl(value);
        }

        public void UpdateDuctOpeningDegreePv(int id, decimal pv)
        {
            _DuctControlViews?[id]?.UpdateOpeningDegreePv(pv);
        }
        public void UpdateOpeningDegreeSv(int id, decimal value)
        {
            _DuctControlViews?[id]?.UpdateOpeningDegreeSv(value);
        }
        public void UpdateStartSpeed(int id, decimal value)
        {
            _DuctControlViews?[id]?.UpdateStartSpeed(value);
        }
        public void UpdateMaxSpeed(int id, decimal value)
        {
            _DuctControlViews?[id]?.UpdateMaxSpeed(value);
        }
        public void UpdateAccelerationTime(int id, decimal value)
        {
            _DuctControlViews?[id]?.UpdateAccelerationTime(value);
        }
        public void UpdateDecelerationTime(int id, decimal value)
        {
            _DuctControlViews?[id]?.UpdateDecelerationTime(value);
        }
        #endregion

        #region write
        public void WritePressureUcl(int id, decimal value)
        {
            switch (id)
            {
                case 0: _rf?.WriteCommandToPlc2(DM2.D164_DuctPressureUcl1, value); break;
                case 1: _rf?.WriteCommandToPlc2(DM2.D165_DuctPressureUcl2, value); break;
                case 2: _rf?.WriteCommandToPlc2(DM2.D166_DuctPressureUcl3, value); break;
                case 3: _rf?.WriteCommandToPlc2(DM2.D167_DuctPressureUcl4, value); break;
            }
        }
        public void WritePressureLcl(int id, decimal value)
        {
            switch (id)
            {
                case 0: _rf?.WriteCommandToPlc2(DM2.D160_DuctPressureLcl1, value); break;
                case 1: _rf?.WriteCommandToPlc2(DM2.D161_DuctPressureLcl2, value); break;
                case 2: _rf?.WriteCommandToPlc2(DM2.D162_DuctPressureLcl3, value); break;
                case 3: _rf?.WriteCommandToPlc2(DM2.D163_DuctPressureLcl4, value); break;
            }
        }
        public void WriteDuctOpeningDegreeSv(int id, decimal value)
        {
            switch (id)
            {
                case 0:
                    _rf?.WriteCommandToPlc2(DM2.D104_DuctOpeningDegreeSv1, value);
                    _rf?.WriteCommandToPlc2(DM2.D37_DuctSettingChanged, 0.SetBit(0));
                    break;
                case 1:
                    _rf?.WriteCommandToPlc2(DM2.D109_DuctOpeningDegreeSv2, value);
                    _rf?.WriteCommandToPlc2(DM2.D37_DuctSettingChanged, 0.SetBit(1));
                    break;
                case 2:
                    _rf?.WriteCommandToPlc2(DM2.D114_DuctOpeningDegreeSv3, value);
                    _rf?.WriteCommandToPlc2(DM2.D37_DuctSettingChanged, 0.SetBit(2));
                    break;
                case 3:
                    _rf?.WriteCommandToPlc2(DM2.D119_DuctOpeningDegreeSv4, value);
                    _rf?.WriteCommandToPlc2(DM2.D37_DuctSettingChanged, 0.SetBit(3));
                    break;
            }
        }
        public void WriteDuctStartSpeed(int id, decimal value)
        {
            switch (id)
            {
                case 0: _rf?.WriteCommandToPlc2(DM2.D100_DuctStartSpeed1, value); break;
                case 1: _rf?.WriteCommandToPlc2(DM2.D105_DuctStartSpeed2, value); break;
                case 2: _rf?.WriteCommandToPlc2(DM2.D110_DuctStartSpeed3, value); break;
                case 3: _rf?.WriteCommandToPlc2(DM2.D115_DuctStartSpeed4, value); break;
            }
        }
        public void WriteDuctMaxSpeed(int id, decimal value)
        {
            switch (id)
            {
                case 0: _rf?.WriteCommandToPlc2(DM2.D101_DuctMaxSpeed1, value); break;
                case 1: _rf?.WriteCommandToPlc2(DM2.D106_DuctMaxSpeed2, value); break;
                case 2: _rf?.WriteCommandToPlc2(DM2.D111_DuctMaxSpeed3, value); break;
                case 3: _rf?.WriteCommandToPlc2(DM2.D116_DuctMaxSpeed4, value); break;
            }
        }
        public void WriteDuctAccelerationTime(int id, decimal value)
        {
            switch (id)
            {
                case 0: _rf?.WriteCommandToPlc2(DM2.D102_DuctAccelerationTime1, value); break;
                case 1: _rf?.WriteCommandToPlc2(DM2.D107_DuctAccelerationTime2, value); break;
                case 2: _rf?.WriteCommandToPlc2(DM2.D112_DuctAccelerationTime3, value); break;
                case 3: _rf?.WriteCommandToPlc2(DM2.D117_DuctAccelerationTime4, value); break;
            }
        }
        public void WriteDuctDecelerationTime(int id, decimal value)
        {
            switch (id)
            {
                case 0: _rf?.WriteCommandToPlc2(DM2.D103_DuctDecelerationTime1, value); break;
                case 1: _rf?.WriteCommandToPlc2(DM2.D108_DuctDecelerationTime2, value); break;
                case 2: _rf?.WriteCommandToPlc2(DM2.D113_DuctDecelerationTime3, value); break;
                case 3: _rf?.WriteCommandToPlc2(DM2.D118_DuctDecelerationTime4, value); break;
            }
        }

        public void WriteReturnOrigin(int id)
        {
            switch (id)
            {
                case 0: _rf?.WriteCommandToPlc2(DM2.D30_DuctMotorSv1, 0.SetBit(5)); break;
                case 1: _rf?.WriteCommandToPlc2(DM2.D31_DuctMotorSv2, 0.SetBit(5)); break;
                case 2: _rf?.WriteCommandToPlc2(DM2.D32_DuctMotorSv3, 0.SetBit(5)); break;
                case 3: _rf?.WriteCommandToPlc2(DM2.D33_DuctMotorSv4, 0.SetBit(5)); break;
            }
        }
        public void WriteResetAlarm(int id)
        {
            switch (id)
            {
                case 0: _rf?.WriteCommandToPlc2(DM2.D30_DuctMotorSv1, 0.SetBit(6)); break;
                case 1: _rf?.WriteCommandToPlc2(DM2.D31_DuctMotorSv2, 0.SetBit(6)); break;
                case 2: _rf?.WriteCommandToPlc2(DM2.D32_DuctMotorSv3, 0.SetBit(6)); break;
                case 3: _rf?.WriteCommandToPlc2(DM2.D33_DuctMotorSv4, 0.SetBit(6)); break;
            }
        } 
        #endregion
    }


}
