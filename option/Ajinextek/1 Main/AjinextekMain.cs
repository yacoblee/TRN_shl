using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

using TsmReference;
using Oracle.ManagedDataAccess.Client;
using System.Drawing;
using Ajinextek._3_Dialog;
using TsmReference.UserDialogs;
using System.Threading;
using KeyenceCommandEthernet;
using System.Windows.Forms;
using System.Runtime.Remoting.Messaging;
using System.Configuration;

namespace Ajinextek
{
    public class AjinextekMain
    {
        //private NLogger6 logger = new NLogger6("Logs\\Ajinextek", "AjinextekLog");

        public event TEvent<bool> ScannerConnected;

        private KeyenceCommandEthernet.KeyenceCommandEthernet scanner;

        private System.Timers.Timer scanTimer;

        private System.Timers.Timer OneMinuteTimer;

        public AjinextekMain(IRF rf, IPV pv)
        {
            Logs.Get.Ajinextek.Info("[시작]");

            PV.Get.Rf = pv;

            StartNewScanner();

            StartNewScanTimer();

            StartNewOneMinuteTimer();

        }

        private void StartNewScanner()
        {
            if (scanner == null)
            {
                scanner = new KeyenceCommandEthernet.KeyenceCommandEthernet(0, SV.Get.ScannerIP, SV.Get.ScannerPort);

                scanner.Connected += Scanner_PortOpened;
                scanner.MessageReceived += Scanner_BarcodeReceived;
                scanner.MessageSent += Scanner_RequestSent;

                scanner.BeginSocket();
                Logs.Get.Ajinextek.Info($"[스캐너 시작] IP = {SV.Get.ScannerIP}, Port = {SV.Get.ScannerPort}");
            }
        }

        private void StartNewScanTimer()
        {
            if (scanTimer == null)
            {
                scanTimer = new System.Timers.Timer();

                scanTimer.Interval = 5000;
                scanTimer.AutoReset = true;
                scanTimer.Elapsed += ScanTimer_Elapsed;

                scanTimer.Start();
                Logs.Get.Ajinextek.Info($"[스캔 타이머 시작] Interval = {scanTimer.Interval}, AutoReset = {scanTimer.AutoReset}");
            }
        }

        private void StartNewOneMinuteTimer()
        {
            if (OneMinuteTimer == null)
            {
                OneMinuteTimer = new System.Timers.Timer();

                OneMinuteTimer.Interval = 60000;
                OneMinuteTimer.AutoReset = true;
                OneMinuteTimer.Elapsed += OneMinuteTimer_Elapsed;

                OneMinuteTimer.Enabled = true;
            }
        }

        public void Dispose()
        {
            DisposeOneMinuteTimer();

            DisposeScanTimer();

            DisposeScanner();

            TEVENT.Unsubscribe(ref ScannerConnected);

            Logs.Get.Ajinextek.Info("[종료]");
        }

        private void DisposeScanner()
        {
            if (scanner != null)
            {
                scanner.Dispose();
                scanner = null;
                Logs.Get.Ajinextek.Info("[스캐너 종료]");
            }
        }

        private void DisposeScanTimer()
        {
            if (scanTimer != null)
            {
                scanTimer.Stop();
                scanTimer.Dispose();
                scanTimer = null;
                Logs.Get.Ajinextek.Info("[스캔 타이머 종료]");
            }
        }

        private void DisposeOneMinuteTimer()
        {
            if (OneMinuteTimer != null)
            {
                OneMinuteTimer.Enabled = false;
                OneMinuteTimer.Elapsed -= OneMinuteTimer_Elapsed;
                OneMinuteTimer.Dispose();
                OneMinuteTimer = null;
            }
        }

        public void ShowSettingDialog(Form owner)
        {
            if (owner.InvokeRequired)
            {
                owner.Invoke(new Action(() => ShowSettingDialog(owner)));
            }
            else
            {
                Logs.Get.Ajinextek.Info("Show the setting dialog.");
                var dialog = new SettingDialog();
                dialog.ShowDialog(owner);

                if (dialog.SettingsChanged)
                {
                    DisposeOneMinuteTimer();
                    DisposeScanTimer();
                    DisposeScanner();

                    StartNewScanner();
                    StartNewScanTimer();
                    StartNewOneMinuteTimer();
                }

                dialog.Dispose();
                dialog = null;
            }
        }

        public void ShowLogDialog(Form owner)
        {
            if (owner.InvokeRequired)
            {
                owner.Invoke(new Action(() => ShowLogDialog(owner)));
            }
            else
            {
                Logs.Get.Ajinextek.Info("Show the log dialog.");
                //var dialog = new LogViewDialog2(logger.GetLogFilePath());
                //dialog.ShowDialog(owner);
                //dialog.Dispose();
                //dialog = null;
                System.Diagnostics.Process.Start("baretail.exe", Logs.Get.Ajinextek.GetLogFilePath());
            }
        }

        private void OneMinuteTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            InsertData();
        }

        private void ScanTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            scanner?.DoScan();
        }

        #region Scanner Socket
        private void Scanner_RequestSent(object s, string message)
        {
            Logs.Get.Ajinextek.Info($"[발신] {message}");
        }

        private void Scanner_BarcodeReceived(object s, string barcode)
        {
            Logs.Get.Ajinextek.Info($"[수신] {barcode}");
            if (PV.Get.Barcode != barcode)
            {
                if (barcode != "ERROR")
                    PV.Get.Barcode = barcode;

                InsertBarcodeData();
            }
        }

        private void Scanner_PortOpened(object s, bool connected)
        {
            ScannerConnected?.Invoke(this, connected);
            Logs.Get.Ajinextek.Info($"[스캐너 연결] {(connected ? "OK" : "NG")}");
        }
        #endregion

        #region DB
        public void InsertData()
        {
            var connectionString = $"Data Source = " +
                $"(DESCRIPTION = " +
                    $"(ADDRESS_LIST = " +
                        $"(ADDRESS = " +
                            $"(PROTOCOL = TCP)" +
                            $"(HOST = {SV.Get.IP})" +
                            $"(PORT = {SV.Get.Port})" +
                        $")" +
                    $")" +
                    $"(CONNECT_DATA = " +
                        $"(SERVICE_NAME = {SV.Get.ServiceName})" +
                    $")" +
                $");" +
                $"User ID = {SV.Get.UserID};" +
                $"Password = {SV.Get.UserPW};";

            Logs.Get.Ajinextek.Info($"[Connection string] {connectionString}");
            // 오라클 연결
            var conn = new OracleConnection(connectionString);
            try
            {
                conn.Open();
                // 명령 객체 생성
                var cmd = new OracleCommand();
                cmd.Connection = conn;

                // SQL문 지정 및 INSERT 실행
                cmd.CommandText = $"INSERT INTO IF_SMT_REFLOW ({GetItemNames()}) VALUES ({GetItemValues()})";
                Logs.Get.Ajinextek.Info($"[Query] {cmd.CommandText}");

                cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                Logs.Get.Ajinextek.Info($"[ERROR] {ex.Message}\r\n{ex.StackTrace}");
            }
            finally
            {
                if (conn != null)
                {
                    conn.Close();
                    conn.Dispose();
                    conn = null;
                }
            }
        }

        private string GetItemNames()
        {
            var names = new string[]
            {
                "TRANS_DTM"
                ,"EQP_CODE"
                ,"BCD"
                ,"STATUS_MODE"
                ,"TOT_ELEC_POWER"
                ,"INSTANT_POWER"
                ,"TOT_FLOWRATE"
                ,"INSTANT_FLOWRATE"
                ,"AIR_UNIT"
                ,"AIR_O2"
                ,"AIR_TYPE"
                ,"PWB_IN_QTY"
                ,"PWB_OUT_QTY"
                ,"PWB_STOP"
                ,"HEAT_TOP"
                ,"HEAT_BOT"
                ,"COOL"
                ,"CV_SPEED"
                ,"CV_WIDTH"
                ,"ZT_SV1","ZT_PV1"
                ,"ZB_SV1","ZB_PV1"
                ,"ZT_SV2","ZT_PV2"
                ,"ZB_SV2","ZB_PV2"
                ,"ZT_SV3","ZT_PV3"
                ,"ZB_SV3","ZB_PV3"
                ,"ZT_SV4","ZT_PV4"
                ,"ZB_SV4","ZB_PV4"
                ,"ZT_SV5","ZT_PV5"
                ,"ZB_SV5","ZB_PV5"
                ,"ZT_SV6","ZT_PV6"
                ,"ZB_SV6","ZB_PV6"
                ,"ZT_SV7","ZT_PV7"
                ,"ZB_SV7","ZB_PV7"
                ,"ZT_SV8","ZT_PV8"
                ,"ZB_SV8","ZB_PV8"
                ,"ZT_SV9","ZT_PV9"
                ,"ZB_SV9","ZB_PV9"
                ,"ZT_SV10","ZT_PV10"
                ,"ZB_SV10","ZB_PV10"
                ,"FRONTZONE_SV","FRONTZONE_PV"
                ,"COOL_SV1","COOL_PV1"
                ,"COOL_SV2","COOL_PV2"
                ,"COOL_SV3","COOL_PV3"
            };

            return names.Join(",");
        }

        private string GetItemValues()
        {
            var values = new string[]
            {
                $"'{DateTime.Now:yyyyMMddHHmmss}'",
                $"'{SV.Get.EqCode}'",
                $"'{PV.Get.Barcode}'",
                $"'{PV.Get.StatusMode}'",
                $"{PV.Get.TotalPower}",
                $"{PV.Get.InstantPower}",
                $"{PV.Get.TotalFlowrate}",
                $"{PV.Get.InstantFlowrate}",
                $"'{PV.Get.AirUnit}'",
                $"{PV.Get.AirValue}",
                $"'{PV.Get.AirType}'",
                $"{PV.Get.PcbIncount}",
                $"{PV.Get.PcbOutcount}",
                $"{PV.Get.PCbStopTime}",
                $"{PV.Get.Bms[0]}",
                $"{PV.Get.Bms[1]}",
                $"{PV.Get.Bms[2]}",
                $"{PV.Get.Cvs}",
                $"{PV.Get.Cvw}",
                $"{PV.Get.HeatersSV[00]}",$"{PV.Get.HeatersPV[00]}",
                $"{PV.Get.HeatersSV[01]}",$"{PV.Get.HeatersPV[01]}",
                $"{PV.Get.HeatersSV[02]}",$"{PV.Get.HeatersPV[02]}",
                $"{PV.Get.HeatersSV[03]}",$"{PV.Get.HeatersPV[03]}",
                $"{PV.Get.HeatersSV[04]}",$"{PV.Get.HeatersPV[04]}",
                $"{PV.Get.HeatersSV[05]}",$"{PV.Get.HeatersPV[05]}",
                $"{PV.Get.HeatersSV[06]}",$"{PV.Get.HeatersPV[06]}",
                $"{PV.Get.HeatersSV[07]}",$"{PV.Get.HeatersPV[07]}",
                $"{PV.Get.HeatersSV[08]}",$"{PV.Get.HeatersPV[08]}",
                $"{PV.Get.HeatersSV[09]}",$"{PV.Get.HeatersPV[09]}",
                $"{PV.Get.HeatersSV[10]}",$"{PV.Get.HeatersPV[10]}",
                $"{PV.Get.HeatersSV[11]}",$"{PV.Get.HeatersPV[11]}",
                $"{PV.Get.HeatersSV[12]}",$"{PV.Get.HeatersPV[12]}",
                $"{PV.Get.HeatersSV[13]}",$"{PV.Get.HeatersPV[13]}",
                $"{PV.Get.HeatersSV[14]}",$"{PV.Get.HeatersPV[14]}",
                $"{PV.Get.HeatersSV[15]}",$"{PV.Get.HeatersPV[15]}",
                $"{PV.Get.HeatersSV[16]}",$"{PV.Get.HeatersPV[16]}",
                $"{PV.Get.HeatersSV[17]}",$"{PV.Get.HeatersPV[17]}",
                $"{PV.Get.HeatersSV[18]}",$"{PV.Get.HeatersPV[18]}",
                $"{PV.Get.HeatersSV[19]}",$"{PV.Get.HeatersPV[19]}",
                $"{PV.Get.HeatersSV[20]}",$"{PV.Get.HeatersPV[20]}",
                $"{PV.Get.HeatersSV[21]}",$"{PV.Get.HeatersPV[21]}",
                $"{PV.Get.HeatersSV[22]}",$"{PV.Get.HeatersPV[22]}",
                $"{PV.Get.HeatersSV[23]}",$"{PV.Get.HeatersPV[23]}",
            };
            return values.Join(",");
        }

        private void InsertBarcodeData()
        {
            var connectionString = $"Data Source = (DESCRIPTION = (ADDRESS_LIST = (ADDRESS = (PROTOCOL = TCP)" +
                $"(HOST = {SV.Get.IP})" +
                $"(PORT = {SV.Get.Port})))" +
                $"(CONNECT_DATA = (SERVICE_NAME = {SV.Get.ServiceName})));" +
                $"User ID = {SV.Get.UserID};" +
                $"Password = {SV.Get.UserPW};";

            Logs.Get.Ajinextek.Info($"[Connection string] {connectionString}");
            // 오라클 연결
            var conn = new OracleConnection(connectionString);
            try
            {
                conn.Open();
                // 명령 객체 생성
                var cmd = new OracleCommand();
                cmd.Connection = conn;

                // SQL문 지정 및 INSERT 실행
                cmd.CommandText = $"INSERT INTO IF_SMT_REFLOW_BCD ({GetBarcodeItemNames()}) VALUES ({GetBarcodeItemValues()})";
                Logs.Get.Ajinextek.Info($"[Query] {cmd.CommandText}");

                cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                Logs.Get.Ajinextek.Info($"[ERROR] {ex.Message}\r\n{ex.StackTrace}");
            }
            finally
            {
                if (conn != null)
                {
                    conn.Close();
                    conn.Dispose();
                    conn = null;
                }
            }
        }

        private string GetBarcodeItemNames()
        {
            var names = new string[]
            {
                "TRANS_DTM",
                "EQP_CODE",
                "BCD",
            };
            return names.Join(",");
        }

        private string GetBarcodeItemValues()
        {
            var values = new string[]
            {
                $"'{DateTime.Now:yyyyMMddHHmmss}'",
                $"'{SV.Get.EqCode}'",
                $"'{PV.Get.Barcode}'",
            };
            return values.Join(",");
        }
        #endregion
    }
}
