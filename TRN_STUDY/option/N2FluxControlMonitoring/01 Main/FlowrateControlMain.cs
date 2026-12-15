using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace N2FlowrateControl
{
    public class FlowrateControlMain : IFlowrateControl
    {
        private IRF _rf;
        private FlowrateControlView[] _FlowControlViews;

        public FlowrateControlMain(IRF rf)
        {
            _rf = rf;

            _FlowControlViews = new FlowrateControlView[10];

            _FlowControlViews[0] = new FlowrateControlView(0, this);
            _FlowControlViews[0].LimitExceededChanged += FluxControViews_LimitExceededChanged;
            if (CFG.Get.Enableds[0])
            {
                _rf.AddN2FluxControlView(_FlowControlViews[0]);
            }

            for (int i = 2; i < _FlowControlViews?.Length; i++)
            {
                _FlowControlViews[i] = new FlowrateControlView(i, this);
                _FlowControlViews[i].LimitExceededChanged += FluxControViews_LimitExceededChanged;
                if (CFG.Get.Enableds[i])
                {
                    _rf.AddN2FluxControlView(_FlowControlViews[i]);
                }
            }

            _FlowControlViews[1] = new FlowrateControlView(1, this);
            _FlowControlViews[2].LimitExceededChanged += FluxControViews_LimitExceededChanged;
            if (CFG.Get.Enableds[1])
            {
                _rf.AddN2FluxControlView(_FlowControlViews[1]);
            }
        }

        public void Dispose()
        {
            CFG.Set();

            if (_FlowControlViews != null)
            {
                for (int i = 0; i < _FlowControlViews?.Length; i++)
                {
                    _rf.RemoveN2FluxControlView(_FlowControlViews[i]);

                    _FlowControlViews[i].Dispose();
                    _FlowControlViews[i] = null;
                }
            }
        }

        public void SetConnected(bool connected)
        {
            for (int i = 0; i < _FlowControlViews?.Length; i++)
            {
                if (_FlowControlViews[i] != null)
                {
                    _FlowControlViews[i].IsConnected = connected;
                }
            }
        }

        private void FluxControViews_LimitExceededChanged(object s, int id, bool isExceeded)
        {
            if (_rf.Pv.ReflowMode == REFLOW_MODE.AUTO && isExceeded)
            {
                _rf.WriteAlarm4(13);
            }
        }

        #region Update
        public void UpdatePv(int id, decimal value)
        {
            _FlowControlViews?[id]?.UpdatePv(value);
        }

        public void UpdateSv(int id, decimal value)
        {
            _FlowControlViews?[id]?.UpdateSv(value);
        }

        public void UpdateUcl(int id, decimal value)
        {
            _FlowControlViews?[id]?.UpdateUcl(value);
        }

        public void UpdateLcl(int id, decimal value)
        {
            _FlowControlViews?[id]?.UpdateLcl(value);
        }
        #endregion

        #region Write
        public void WriteSv(int id, decimal value)
        {
            switch (id)
            {
                case 00: _rf.WriteCommandToPlc2(DM2.D120_FlowmeterSv01, value); break;
                case 01: _rf.WriteCommandToPlc2(DM2.D121_FlowmeterSv02, value); break;
                case 02: _rf.WriteCommandToPlc2(DM2.D122_FlowmeterSv03, value); break;
                case 03: _rf.WriteCommandToPlc2(DM2.D123_FlowmeterSv04, value); break;
                case 04: _rf.WriteCommandToPlc2(DM2.D124_FlowmeterSv05, value); break;
                case 05: _rf.WriteCommandToPlc2(DM2.D125_FlowmeterSv06, value); break;
                case 06: _rf.WriteCommandToPlc2(DM2.D126_FlowmeterSv07, value); break;
                case 07: _rf.WriteCommandToPlc2(DM2.D127_FlowmeterSv08, value); break;
                case 08: _rf.WriteCommandToPlc2(DM2.D128_FlowmeterSv09, value); break;
                case 09: _rf.WriteCommandToPlc2(DM2.D129_FlowmeterSv10, value); break;
            }
        }

        public void WriteUcl(int id, decimal value)
        {
            switch (id)
            {
                case 00: _rf.WriteCommandToPlc2(DM2.D140_FlowmeterUcl01, value); break;
                case 01: _rf.WriteCommandToPlc2(DM2.D141_FlowmeterUcl02, value); break;
                case 02: _rf.WriteCommandToPlc2(DM2.D142_FlowmeterUcl03, value); break;
                case 03: _rf.WriteCommandToPlc2(DM2.D143_FlowmeterUcl04, value); break;
                case 04: _rf.WriteCommandToPlc2(DM2.D144_FlowmeterUcl05, value); break;
                case 05: _rf.WriteCommandToPlc2(DM2.D145_FlowmeterUcl06, value); break;
                case 06: _rf.WriteCommandToPlc2(DM2.D146_FlowmeterUcl07, value); break;
                case 07: _rf.WriteCommandToPlc2(DM2.D147_FlowmeterUcl08, value); break;
                case 08: _rf.WriteCommandToPlc2(DM2.D148_FlowmeterUcl09, value); break;
                case 09: _rf.WriteCommandToPlc2(DM2.D149_FlowmeterUcl10, value); break;
            }
        }

        public void WriteLcl(int id, decimal value)
        {
            switch (id)
            {
                case 00: _rf.WriteCommandToPlc2(DM2.D130_FlowmeterLcl01, value); break;
                case 01: _rf.WriteCommandToPlc2(DM2.D131_FlowmeterLcl02, value); break;
                case 02: _rf.WriteCommandToPlc2(DM2.D132_FlowmeterLcl03, value); break;
                case 03: _rf.WriteCommandToPlc2(DM2.D133_FlowmeterLcl04, value); break;
                case 04: _rf.WriteCommandToPlc2(DM2.D134_FlowmeterLcl05, value); break;
                case 05: _rf.WriteCommandToPlc2(DM2.D135_FlowmeterLcl06, value); break;
                case 06: _rf.WriteCommandToPlc2(DM2.D136_FlowmeterLcl07, value); break;
                case 07: _rf.WriteCommandToPlc2(DM2.D137_FlowmeterLcl08, value); break;
                case 08: _rf.WriteCommandToPlc2(DM2.D138_FlowmeterLcl09, value); break;
                case 09: _rf.WriteCommandToPlc2(DM2.D139_FlowmeterLcl10, value); break;
            }
        }
        #endregion
    }
}
