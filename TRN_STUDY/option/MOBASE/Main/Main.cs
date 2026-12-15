using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;
using Oracle.DataAccess.Client;
using System.Data;
using System.Runtime.Remoting.Messaging;

namespace MOBASE
{
    public class Main
    {
        public event Action<string> PopupMessage;
        protected virtual void OnPopupMessage(string message)
        {
            PopupMessage?.BeginInvoke(message, new AsyncCallback(PopupMessageCallback), null);
        }
        private void PopupMessageCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as Action<string>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private IRF Events;

        public Main(IRF events, string jobFileNameWithoutExt)
        {
            PV.Get.FILENAME = jobFileNameWithoutExt;

            Events = events;

            SubscribeEvents();
        }

        public void Dispose()
        {
            UnsubscribeEvents();
        }

        private void SubscribeEvents()
        {
            Events.PcbBarcodeRead += Events_PCB_BarcodeRead;
            Events.PcbLoaded += Events_PCB_Loaded;
            Events.PcbUnloaded += Events_PCB_Unloaded;
            Events.JobFileSelected += Events_RCP_Selected;
        }

        private void UnsubscribeEvents()
        {
            Events.PcbBarcodeRead -= Events_PCB_BarcodeRead;
            Events.PcbLoaded -= Events_PCB_Loaded;
            Events.PcbUnloaded -= Events_PCB_Unloaded;
            Events.JobFileSelected -= Events_RCP_Selected;
        }

        private void Events_RCP_Selected(object s, string filePath)
        {
            PV.Get.FILENAME = System.IO.Path.GetFileNameWithoutExtension(filePath) + ".tsm";
        }

        private void Events_PCB_BarcodeRead(object s, int laneIdx, string barcode)
        {
            PV.Get.SERIALNO = barcode;
        }

        private void Events_PCB_Loaded(object s, PCBInfo pcb)
        {
            PV.Get.SERIALNO = pcb.Barcode;
            PV.Get.STARTDATE = pcb.LoadedTime.ToString("yyyy-MM-dd");
            PV.Get.STARTTIME = pcb.LoadedTime.ToString("HH:mm:ss");
        }

        private void Events_PCB_Unloaded(object s, PCBInfo pcb)
        {
            PV.Get.SERIALNO = pcb.Barcode;
            PV.Get.ENDDATE = pcb.UnloadedTime.ToString("yyyy-MM-dd");
            PV.Get.ENDTIME = pcb.UnloadedTime.ToString("HH:mm:ss");
        }

        public void SendSaveProdRecode()
        {
            try
            {
                var outValue1 = GetReturnValue("O_RETURN_CODE");
                var outValue2 = GetReturnValue("O_RETRUN_MSG");

                var oracleCon = new OracleConnection(GetORADB());
                var oracleCmd = GetOracleCommand("SAVE_PROD_RECORD", oracleCon);

                oracleCmd?.Parameters?.Add(GetInput("I_CORCD", SV.Get.CORCD));             // 법인
                oracleCmd?.Parameters?.Add(GetInput("I_BIZCD", SV.Get.BIZCD));             // 사업장
                oracleCmd?.Parameters?.Add(GetInput("I_WORKORDER", SV.Get.WORKORDER));              // 작업지시번호
                oracleCmd?.Parameters?.Add(GetInput("I_PARTNO", SV.Get.PARTNO));           // 품번
                oracleCmd?.Parameters?.Add(GetInput("I_SERIAL_NO", PV.Get.SERIALNO));      // PCB 시리얼 번호
                oracleCmd?.Parameters?.Add(GetInput("I_FACILITY_NO", SV.Get.FACILITYNO));  // 설비 번호
                oracleCmd?.Parameters?.Add(GetInput("I_PASS_YN", PV.Get.PASSYN));                // 결과    
                oracleCmd?.Parameters?.Add(GetInput("I_FILE_NAME", PV.Get.FILENAME));              // 파일명
                oracleCmd?.Parameters?.Add(GetInput("I_START_DATE", PV.Get.STARTDATE));             // 생산시작일
                oracleCmd?.Parameters?.Add(GetInput("I_START_TIME", PV.Get.STARTTIME));             // 생산시작시간
                oracleCmd?.Parameters?.Add(GetInput("I_END_DATE", PV.Get.ENDDATE));               // 생산종료일
                oracleCmd?.Parameters?.Add(GetInput("I_END_TIME", PV.Get.ENDTIME));               // 생산종료시간

                oracleCmd?.Parameters?.Add(outValue1);
                oracleCmd?.Parameters?.Add(outValue2);

                oracleCon?.Open();
                oracleCmd?.ExecuteNonQuery();
                oracleCon?.Close();

                var returnCode = outValue1.Value.ToString();
                var returnMsg = outValue2.Value.ToString();
                switch (returnCode)
                {
                    case "0": break; // 정상

                    default: OnPopupMessage($"{returnCode} | {returnMsg}"); break;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SendGetQcResult()
        {
            try
            {
                var outValue1 = GetReturnValue("O_RETURN_CODE");
                var outValue2 = GetReturnValue("O_RETRUN_MSG");

                var oracleCon = new OracleConnection(GetORADB());
                var oracleCmd = GetOracleCommand("GET_QC_RESULT", oracleCon);

                oracleCmd?.Parameters?.Add(GetInput("I_CORCD", SV.Get.CORCD));             // 법인
                oracleCmd?.Parameters?.Add(GetInput("I_BIZCD", SV.Get.BIZCD));             // 사업장
                oracleCmd?.Parameters?.Add(GetInput("I_PARTNO", SV.Get.PARTNO));           // 품번
                oracleCmd?.Parameters?.Add(GetInput("I_SERIAL_NO", PV.Get.SERIALNO));      // PCB 시리얼 번호
                oracleCmd?.Parameters?.Add(GetInput("I_FACILITY_NO", SV.Get.FACILITYNO));  // 설비 번호

                oracleCmd?.Parameters?.Add(outValue1);
                oracleCmd?.Parameters?.Add(outValue2);

                oracleCon?.Open();
                oracleCmd?.ExecuteNonQuery();
                oracleCon?.Close();

                var returnCode = outValue1.Value.ToString();
                var returnMsg = outValue2.Value.ToString();

                switch (returnCode)
                {
                    case "Y": break; // 정상

                    case "V": break; // 정상

                    case "R": break; // 정상

                    default: OnPopupMessage($"{returnCode} | {returnMsg}"); break;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private string GetORADB()
        {
            return $"Data Source=(DESCRIPTION = " +
                $"(ADDRESS_LIST = (ADDRESS = (PROTOCOL = TCP)(HOST = {SV.Get.HOSTIP})(PORT = {SV.Get.PORT})))" +
                $"(CONNECT_DATA = (SERVICE_NAME = {SV.Get.SERVICENAME})));" +
                $"User ID={SV.Get.ID};" +
                $"Password={SV.Get.PW}";
        }

        private OracleCommand GetOracleCommand(string name, OracleConnection con)
        {
            return new OracleCommand(name, con)
            {
                CommandTimeout = 2000,
                CommandType = CommandType.StoredProcedure
            };
        }

        private OracleParameter GetReturnValue(string name, int size = 100)
        {
            return new OracleParameter(name, OracleDbType.Varchar2, size)
            {
                Direction = ParameterDirection.ReturnValue
            };
        }

        private OracleParameter GetInput(string name, string msg)
        {
            return new OracleParameter(name, OracleDbType.Varchar2)
            {
                Direction = ParameterDirection.Input,
                Value = msg
            };
        }
    }
}
