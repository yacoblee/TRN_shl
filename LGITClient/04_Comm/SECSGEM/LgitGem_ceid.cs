using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.IO;

using TsmReference;
using GEM2;
using EZGemPlusCS;
using System.Xml.Linq;
using static LgitClient.LotIDReadingForm;
using System.Diagnostics;
using System.Security.Cryptography;
using static System.Net.Mime.MediaTypeNames;
using System.Windows.Forms.VisualStyles;
using System.Reflection.Emit;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using System.Data.SqlTypes;

namespace LgitClient
{
    public partial class LgitGem
    {
        private void InitializeCEID()
        {
            ResetCEID();

            AddCEID((int)Ceid.OfflineChangeRequest, "Offlien Change Request", "");
            AddCEID((int)Ceid.OfflineChangedReport, "Offline Change Report", "");
            AddCEID((int)Ceid.OnlineLocalChangedReport, "Online Local Changed Report", "");
            AddCEID((int)Ceid.OnlineRemoteChangedReport, "Online Remote Changed Report", "");

            AddCEID((int)Ceid.EquipmentConstantChangedReport, "Equipment Constant Changed Report", "");

            AddCEID((int)Ceid.EquipmentOperationModeChangedReport, "Equipment Operation Mode Changed Report", "");

            AddCEID((int)Ceid.ProcessStateChangedReport, "Process State Changed Report", "");
            AddCEID((int)Ceid.IdleReasonReport, "Idle Reason Report", "");

            // 260706 jdh
            if (Cfg.Get.IsFsConnection)
            {
                AddCEID((int)Ceid.FS_ProcessProgramStateChangedReport, "Process Program State Changed Report", "");
                AddCEID((int)Ceid.FS_LoadedLotDataReport, "Loaded Lot Data Report", "");
                AddCEID((int)Ceid.FS_ProcessProgramSelectedReport, "Process Program Selected Report", "");
                AddCEID((int)Ceid.FS_LotProcessStartedReport, "(First) Lot Process Started Report", "");
                AddCEID((int)Ceid.FS_LotProcessCompletedReport, "(First) Lot Process Completed Report", "");
                AddCEID((int)Ceid.FS_LotCanceledReport, "Lot Canceled Report", "");
                AddCEID((int)Ceid.FS_LotDeletedReport, "Lot Deleted Report", "");
                AddCEID((int)Ceid.FS_LotPQChangedReport, "Lot PQ Changed Report", "");
                AddCEID((int)Ceid.FS_TraceInitializationRequest, "Trace Initialization Request", "");
                AddCEID((int)Ceid.PanelProcessingStartReport, "Panel Processing Start Report", "");
                AddCEID((int)Ceid.PanelProcessingEndReport, "Panel Processing End Report", "");
                // 260730 jdh
                //AddCEID((int)Ceid.FS_PanelActualProcessingDataReport, "Panel Actual Processing Data Report", "");
                AddCEID((int)Ceid.LotActualProcessingDataReport, "Lot Actual Processing Data Report", "");

                AddCEID((int)Ceid.OperatorRecognizedOperatorCallMessage, "Operator Recognized Operator Call Message", "");

                AddCEID((int)Ceid.OperatorRecognizedTerminalMessage, "Operator Recognized Terminal Message", "");

                AddCEID((int)Ceid.T3TimeoutReport, "T3 Timeout Report", "");
                AddCEID((int)Ceid.CTTimeoutReport, "CT Timeout Report", "");
            }
            else
            {
                AddCEID((int)Ceid.ProcessProgramStateChangedReport, "Process Program State Changed Report", "");
                AddCEID((int)Ceid.LoadedLotDataReport, "Loaded Lot Data Report", "");
                AddCEID((int)Ceid.LotConfirmedReport, "Lot Confirmed Report", "");
                AddCEID((int)Ceid.ProcessProgramSelectedReport, "Process Program Selected Report", "");
                AddCEID((int)Ceid.LotProcessStartedReport, "(First) Lot Process Started Report", "");
                AddCEID((int)Ceid.LotProcessCompletedReport, "(First) Lot Process Completed Report", "");
                AddCEID((int)Ceid.LotCanceledReport, "Lot Canceled Report", "");
                AddCEID((int)Ceid.LotPausedReport, "Lot Paused Report", "");
                AddCEID((int)Ceid.LotResumedReport, "Lot Resumed Report", "");
                AddCEID((int)Ceid.LotAbortedReport, "Lot Aborted Report", "");
                AddCEID((int)Ceid.LotDeletedReport, "Lot Deleted Report", "");
                AddCEID((int)Ceid.LotPQChangedReport, "Lot PQ Changed Report", "");
                AddCEID((int)Ceid.LotEndDataRequest, "Lot End Data Request", "");
                AddCEID((int)Ceid.TraceInitializationRequest, "Trace Initialization Request", "");
                AddCEID((int)Ceid.PanelProcessingStartReport, "Panel Processing Start Report", ""); // NEW, 250527
                AddCEID((int)Ceid.PanelProcessingEndReport, "Panel Processing End Report", "");   // NEW, 250527
                AddCEID((int)Ceid.LotActualProcessingDataReport, "Lot Actual Processing Data Report", "");
                AddCEID((int)Ceid.PanelActualProcessingDataReport, "Panel Actual Processing Data Report", ""); // NEW, 250527

                AddCEID((int)Ceid.OperatorRecognizedOperatorCallMessage, "Operator Recognized Operator Call Message", "");

                AddCEID((int)Ceid.OperatorRecognizedTerminalMessage, "Operator Recognized Terminal Message", "");

                AddCEID((int)Ceid.T3TimeoutReport, "T3 Timeout Report", "");
                AddCEID((int)Ceid.CTTimeoutReport, "CT Timeout Report", "");
            }

            RegisterCEID();
        }

        public void SendEventReport(Ceid ceid)
        {
            SendEventReport(ceid.ToInt());
        }

        public void SendEventReportEx(Ceid id)
        {
            try
            {
                var ceid = id.ToInt();

                Gem.SendEventReportEx(ceid, ceid);

                var sysByte = (int)Gem.GetSysByteEx(ceid);
                _t3RetryInfos.TrySet(sysByte, ceid);
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }


    }
}
