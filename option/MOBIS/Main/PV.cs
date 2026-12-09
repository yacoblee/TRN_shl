using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace MOBIS
{
    public enum PROCESS_STATE { NONE, RUN, IDLE, DOWN, PM_DOWN }
    public enum PROCESS_MODE { NONE, AUTO, MANUAL }

    public partial class PV
    {
        private PROCESS_MODE _ProcessMode = PROCESS_MODE.NONE;
        private PROCESS_STATE _ProcessState = PROCESS_STATE.NONE;
        public string SettingFileName { get; set; }
        //public float CycleTime { get; set; }
        public PROCESS_MODE ProcessMode { get => _ProcessMode; set => _ProcessMode = value; }
        public PROCESS_STATE ProcessState { get => _ProcessState; set => _ProcessState = value; }

        public void SetMode(PROCESS_MODE mode, PROCESS_STATE state)
        {
            var valueChanged = false;

            if (ProcessMode != mode)
            {
                valueChanged = true;
                ProcessMode = mode;
            }

            if (ProcessState != state)
            {
                valueChanged = true;
                ProcessState = state;
            }

            if (valueChanged)
            {
                ProcessStateChanged?.Invoke(this);
            }
        }

        public void SetMode(PROCESS_STATE state)
        {
            var valueChanged = false;

            if (ProcessState != state)
            {
                valueChanged = true;
                ProcessState = state;
            }

            if (valueChanged)
            {
                ProcessStateChanged?.Invoke(this);
            }
        }

        public float[] Heats { get; set; } = new float[24];
        public float[] Cools { get; set; } = new float[3];
        public int O2PPM { get; set; } = 0;
        public float CVS_SV { get; set; } = 0.0f;
        public float CVS_PV { get; set; } = 0.0f;
        public string TraceAbilityData
        {
            get
            {
                var FS = (char)0x1C;
                var US = (char)0x1F;
                var sb = $"SMD_RF{US}";

                for (int i = 0; i < Heats.Length; i++)
                {
                    sb += $"{Heats[i]:0.0}{FS}";
                }
                for (int i = 0; i < Cools.Length; i++)
                {
                    sb += $"{Cools[i]:0.0}{FS}";
                }
                sb += $"{O2PPM}{FS}";
                sb += $"{CVS_SV:0.0}{FS}";
                sb += $"{CVS_PV:0.0}";

                return sb;
            }
        }
    }

    public partial class PV
    {
        public event TEvent ProcessStateChanged;
    }

    public partial class PV
    {
        private static object _lock = new object();
        private static PV _pv;
        private static readonly string _filePath = @"Mobis\PVs.json";

        public static PV Get()
        {
            if (_pv == null)
            {
                lock (_lock)
                {
                    JSON.FrJsonFile(out _pv, _filePath);
                    if (_pv == null) _pv = new PV();
                }
            }
            return _pv;
        }

        public static void Set()
        {
            if (_pv == null)
            {
                _pv = new PV();
            }
            JSON.ToJsonFile(_pv, _filePath);
        }
    }
}
