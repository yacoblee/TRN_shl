using System;
using System.Collections.Generic;
using System.Text;

namespace NamkangControls
{
    public class NSocketUtils
    {
        public const int SOCKET_PORT = 6000;

        public const string CONVEYOR_SPEED = "CVS/";
        public const string REAR_CONVEYOR_SPEED = "REAR_CVS/";
        public const string CONVEYOR_SPEED_PLC = "CVS_PLC/";
        public const string REAR_CONVEYOR_SPEED_PLC = "REAR_CVS_PLC/";
        public const string N2_PPM = "PPM/";
        public const string CURRENT_PPM = "CPPM/";
        public const string TOTAL_PPM = "TPPM/";
        public const string TEMP = "TEMP/";
        public const string SV_TEMP = "SV_TEMP/";
        public const string TEMP_BOTTOM = "BOTTOM_TEMP/";
        public const string PCB_IN = "PCBIN/";
        public const string PCB_OUT = "PCBOUT/";
        public const string JOB_NAME = "JOBNAME/";
        public const string SHOW_NAVIGATOR = "NAVIGATOR/";
        public const string SHOW_MAIN = "MAIN/";
        public const string CLIENT_BYE = "CLIENT_BYE/";
        public const string PROGRAM_NAME = "PROGRAM_NAME/";
        public const string SECS_GEM = "SECS_GEM/";
        public const string BARCODE = "BARCODE/";


        public const string TSM_REFLOW_NAME = "TSM_Reflow";
        public const string TSM_RTPMS_NAME = "RTPM";
        public const string TSM_RPPMS_NAME = "RPPM";

        public const string RTPM_SPEC_ERROR = "RTPM_SPEC_ERROR/"; // 0 -> NOError, 1->Error
        public const string RTPM_PROFILER = "PROFILER_TEMP/";
        public const string RTPM_JOB_NAME = "FDC2_JOB_NAME/";
        public const string RTPM_CLOSE = "RTPM_CLOSE/";
        public const string RTPM_FDC_RECIPE = "FDC_RECIPE/";
        public const string RTPM_FDC_RECIPE_SoakDwell = "FDC_RECIPE_SoakDwell/";
        public const string RTPM_FDC_RECIPE_SSEFLIP = "FDC_RECIPE_SSEFLIP/";
        public const string RTPM_FDC_SENSOR = "FDC_SENSOR/";
        public const string RTPM_FDC2_RST = "FDC2_RST/";
        public const string RTPM_FDC2_RCP = "FDC2_RCP/";
        public const string RTPM_FDC2_SEN = "FDC2_SEN/";
        public const string RTPM_FDC2_CH_PWI = "FDC2_CH_PWI/";

        public const string RTPM_SEN = "RTPM_SEN/";
        public const string RTPM_SVs = "RTPM_SVs/";
        public const string RTPM_CHs = "RTPM_CHs/";
        public const string RTPM_TCs = "RTPM_TCs/";

        public const string RPPM_SPEC_ERROR = "RPPM_SPEC_ERROR/"; // 0 -> NOError, 1->Error
        public const string RPPM_SensorData = "PROFILER_N2/";
        public const string RPPM_CLOSE = "RPPM_CLOSE/";

        //public const string REFLOW_READY = "REFLOW_READY/";
    }
}
