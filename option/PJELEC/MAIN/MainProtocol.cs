using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using TsmReference;
using TsmTCP.Standard;
using TsmSerialPort;
using PJELEC.SettingDialog;

namespace PJELEC
{
    public class MainProtocol
    {
        //private readonly NLogger5 PjeMainLog = new NLogger5("PJELEC_MainProtocol");
        //private readonly NLogger5 PjeInOutLog = new NLogger5("PJELEC_MainProtocol_TrackInOut");
        //private readonly NLogger5 PjeScannerLog = new NLogger5("PJELEC_MainProtocol_Scanner");

        private System.Timers.Timer MesTimeoutTimer;
        private PassiveSocket_1vs1 _MesSocket;
        //private TScanner _ScannerSocket;
        private TSerialPort1 ScannerPort;
        private IRF _MmiEvts;
        private Control _parents;
        private string Barcode;
        private bool IsOpen;
        private bool IsMesConnected;
        private bool IsScannerDelayTime;
        private System.Timers.Timer ScannerDelayTimer;

        #region EVENTS

        public event TEvent<bool> BlockSmema;
        protected virtual void OnBlockSmema(bool block)
        {
            BlockSmema?.Invoke(this, block);
            Debugs.Get.PJ?.Info($"BlockSmema => {block}");
        }

        public event TEvent<bool> PassPcb;
        protected virtual void OnPassPcb(bool pass)
        {
            PassPcb?.Invoke(this, pass);
            Debugs.Get.PJ?.Info($"PassPcb => {pass}");
        }

        public event TEvent ResetBcd;
        protected virtual void OnResetBcd()
        {
            ResetBcd?.Invoke(this);
            Debugs.Get.PJ?.Info("ResetBcd");
        }

        public event TEvent<bool> ScannerPortOpened;
        protected virtual void OnScannerPortOpened(bool isOpen)
        {
            if (IsOpen != isOpen)
            {
                IsOpen = isOpen;
                ScannerPortOpened?.Invoke(this, isOpen);
                Debugs.Get.PJ?.Info($"ScannerPortOpened => {isOpen}");
            }
        }

        public event TEvent<bool> MesConnected;
        protected virtual void OnMesConnected(bool connected)
        {
            if (IsMesConnected != connected)
            {
                IsMesConnected = connected;
                MesConnected?.Invoke(this, connected);
                Debugs.Get.PJ?.Info($"MesConnected => {connected}");
            }
        }

        public event TEvent<string> BarcodeRead;
        protected virtual void OnBarcodRead(string barcode)
        {
            if (!IsScannerDelayTime && Barcode != barcode)
            {
                Barcode = barcode;
                if (!IsScannerDelayTime)
                {
                    IsScannerDelayTime = true;
                    Debugs.Get.PJ?.Info($"IsScannerDelayTime = true");
                    ScannerDelayTimer?.Start();

                    BarcodeRead?.Invoke(this, barcode);
                    Debugs.Get.PJ?.Info($"BarcodeRead => {barcode}");
                    SendRwBcReadRpt(barcode);
                }
            }
        }

        public event TEvent<string> Noticed;
        protected virtual void OnNoticed(string message)
        {
            Noticed?.Invoke(this, message);
            Debugs.Get.PJ?.Info($"Noticed => {message}");
        }

        public event TEvent<string> PopupMessage;
        protected virtual void OnPopupMessage(string message)
        {
            PopupMessage?.Invoke(this, message);
            Debugs.Get.PJ?.Info($"PopupMessage => {message}");
        }

        public event TEvent MesTimeout;
        protected virtual void OnMesTimeout()
        {
            Debugs.Get.PJ?.Info();
            MesTimeout?.Invoke(this, null);
        }

        #endregion

        public MainProtocol(Control parents, IRF events)
        {
            Debugs.Get.PJ?.Info("=== CREATE ===");

            _parents = parents;
            _MmiEvts = events;

            MMIEvts_Subscribe();
        }

        public void Dispose()
        {
            Debugs.Get.PJ?.Info("=== DISPOSE ===");

            MMIEvts_Unsubscribe();

            TEVENT.Unsubscribe(ref BlockSmema);
            TEVENT.Unsubscribe(ref PassPcb);
            TEVENT.Unsubscribe(ref ResetBcd);
            TEVENT.Unsubscribe(ref ScannerPortOpened);
            TEVENT.Unsubscribe(ref MesConnected);
            TEVENT.Unsubscribe(ref BarcodeRead);
            TEVENT.Unsubscribe(ref Noticed);
            TEVENT.Unsubscribe(ref PopupMessage);
            TEVENT.Unsubscribe(ref MesTimeout);
        }

        public void Start()
        {
            Debugs.Get.PJ?.Info("=== START ===");

            if (SV.Get.ScannerEnabled) ScannerPort_Initial();

            if (SV.Get.MesEnabled) MesSocket_Initial();
        }

        public void Stop()
        {
            Debugs.Get.PJ?.Info("=== STOP ===");

            MesSocket_Dispose();

            ScannerPort_Dispose();
        }

        public void ShowDialog_BCD()
        {
            Debugs.Get.PJ?.Info("Scanner: Show Dialog");

            var dlg = new BcdSettingDialog();
            dlg.Applied += (s, e) =>
            {
                if (SV.Get.ScannerEnabled)
                {
                    Debugs.Get.PJ?.Info("Scanner: Setting Changed");
                    ScannerPort_Dispose();
                    ScannerPort_Initial();
                }
                else
                {
                    Debugs.Get.PJ?.Info("Scanner: Setting Changed => Disable Scanner.");
                    ScannerPort_Dispose();
                    OnNoticed("스캐너 통신이 비활성화 되었습니다.");
                }

                ScannerDelayTimer_Dispose();
                ScannerDelayTimer_Initial();
            };

            dlg.ShowDialog(_parents);
        }

        public void ShowDialog_MES()
        {
            Debugs.Get.PJ?.Info("MES: Show Dialog");

            var dlg = new MesSettingDialog();
            dlg.Applied += (s, e) =>
            {
                if (SV.Get.MesEnabled)
                {
                    Debugs.Get.PJ?.Info("MES: Setting Changed.");
                    MesSocket_Dispose();
                    MesSocket_Initial();
                }
                else
                {
                    Debugs.Get.PJ?.Info("MES: Setting Changed. => Disable MES.");
                    MesSocket_Dispose();
                    OnNoticed("MES 통신이 비활성화 되었습니다.");
                }

                MesTimeoutTimer_Dispose();
                MesTimeoutTimer_Initial();
            };

            dlg.ShowDialog(_parents);
        }

        public void ResetBarcode()
        {
            Debugs.Get.PJ?.Info();
            Barcode = "";
        }

        #region MMIEvts

        private void MMIEvts_Unsubscribe()
        {
            Debugs.Get.PJ?.Info("PJE: UNSUBSCRIBE MMI EVENTS");
            _MmiEvts.AlarmStateChanged -= MmiEvts_AL_StateChanged;
            _MmiEvts.PcbExists -= MmiEvts_EQ_PCBExists;
            _MmiEvts.StandbyChanged -= MmiEvts_EQ_StandbyChanged;
            _MmiEvts.PcbUnloaded -= MmiEvts_PCB_Unloaded;
            _MmiEvts.RunModeChanged -= MmiEvts_EQ_ModeChanged;

            _MmiEvts.AirPvChanged -= MmiEvts_PV_PPM_ValueChanged;
            _MmiEvts.BmsPvChanged -= MmiEvts_PV_BMS_ValueChanged;
            _MmiEvts.CvsPvChanged -= MmiEvts_PV_CVS_ValueChanged;
            _MmiEvts.TmpPvChanged -= MmiEvts_PV_TMP_ValueChanged;
        }

        private void MMIEvts_Subscribe()
        {
            Debugs.Get.PJ?.Info("PJE: SUBSCRIBE MMI EVENTS");
            _MmiEvts.AlarmStateChanged += MmiEvts_AL_StateChanged;
            _MmiEvts.PcbExists += MmiEvts_EQ_PCBExists;
            _MmiEvts.StandbyChanged += MmiEvts_EQ_StandbyChanged;
            _MmiEvts.PcbLoaded += MmiEvts_PCB_Loaded;
            _MmiEvts.PcbUnloaded += MmiEvts_PCB_Unloaded;
            _MmiEvts.RunModeChanged += MmiEvts_EQ_ModeChanged;

            _MmiEvts.AirPvChanged += MmiEvts_PV_PPM_ValueChanged;
            _MmiEvts.BmsPvChanged += MmiEvts_PV_BMS_ValueChanged;
            _MmiEvts.CvsPvChanged += MmiEvts_PV_CVS_ValueChanged;
            _MmiEvts.TmpPvChanged += MmiEvts_PV_TMP_ValueChanged;
        }


        private void MmiEvts_PV_TMP_ValueChanged(object s, int id, float pre, float tmp)
        {
            try
            {
                switch (id)
                {
                    case 0: PV.Get.TEMP1 = tmp; break;
                    case 1: PV.Get.TEMP2 = tmp; break;
                    case 2: PV.Get.TEMP3 = tmp; break;
                    case 3: PV.Get.TEMP4 = tmp; break;
                    case 4: PV.Get.TEMP5 = tmp; break;
                    case 5: PV.Get.TEMP6 = tmp; break;
                    case 6: PV.Get.TEMP7 = tmp; break;
                    case 7: PV.Get.TEMP8 = tmp; break;
                    case 8: PV.Get.TEMP9 = tmp; break;
                    case 9: PV.Get.TEMP10 = tmp; break;
                    case 10: PV.Get.TEMP11 = tmp; break;
                    case 11: PV.Get.TEMP12 = tmp; break;
                    case 12: PV.Get.TEMP13 = tmp; break;
                    case 13: PV.Get.TEMP14 = tmp; break;
                    case 14: PV.Get.TEMP15 = tmp; break;
                    case 15: PV.Get.TEMP16 = tmp; break;
                    case 16: PV.Get.TEMP17 = tmp; break;
                    case 17: PV.Get.TEMP18 = tmp; break;
                    case 18: PV.Get.TEMP19 = tmp; break;
                    case 19: PV.Get.TEMP20 = tmp; break;
                    case 20: PV.Get.TEMP21 = tmp; break;
                    case 21: PV.Get.TEMP22 = tmp; break;
                    case 22: PV.Get.TEMP23 = tmp; break;
                    case 23: PV.Get.TEMP24 = tmp; break;
                    case 24: PV.Get.TEMP25 = tmp; break;
                    case 25: PV.Get.TEMP26 = tmp; break;
                    case 26: PV.Get.TEMP27 = tmp; break;
                    case 27: PV.Get.TEMP28 = tmp; break;
                    case 28: PV.Get.TEMP29 = tmp; break;
                    case 29: PV.Get.TEMP30 = tmp; break;
                    case 30: PV.Get.TEMP31 = tmp; break;
                    case 31: PV.Get.TEMP32 = tmp; break;
                    default: break;
                }
            }
            catch (Exception ex)
            {
                //TError.Error(ex);
            }
        }

        private void MmiEvts_PV_CVS_ValueChanged(object s, int id, float pre, float cvs)
        {
            if (id == 0) PV.Get.SPEED1 = cvs;
        }

        private void MmiEvts_PV_BMS_ValueChanged(object s, int id, float pre, float cvs)
        {
            switch (id)
            {
                case 0: PV.Get.FAN_RPM1 = cvs; break;
                case 1: PV.Get.FAN_RPM2 = cvs; break;
                case 2: PV.Get.FAN_RPM3 = cvs; break;
                default: break;
            }
        }

        private void MmiEvts_PV_PPM_ValueChanged(object s, float pre, float ppm)
        {
            PV.Get.O2 = ppm;
        }

        private async void MmiEvts_EQ_ModeChanged(object s, REFLOW_MODE mode)
        {
            Debugs.Get.PJ?.Info($"EQ MODE => {mode}");
            PV.Get.IsAutoMode = REFLOW_MODE.AUTO == mode;

            await Task.Run(() => SendEqStatusChgRpt());
        }

        private async void MmiEvts_EQ_StandbyChanged(object s, bool standby)
        {
            Debugs.Get.PJ?.Info($"EQ STANDBY => {standby}");
            PV.Get.IsStandby = standby;

            await Task.Run(() => SendEqStatusChgRpt());
        }

        private async void MmiEvts_EQ_PCBExists(object s, bool exists)
        {
            Debugs.Get.PJ?.Info($"PCB EXISTS => {exists}");

            PV.Get.IsPcbExists = exists;

            await Task.Run(() => SendEqStatusChgRpt());
        }

        private void MmiEvts_PCB_Loaded(object s, PCBInfo pcb)
        {
            Debugs.Get.PJTrackInOut?.Info($"{pcb.LaneNo} | {pcb.Barcode}");
            Debugs.Get.PJ?.Info($"{pcb.LaneNo} | {pcb.Barcode}");
        }

        private async void MmiEvts_PCB_Unloaded(object s, PCBInfo pcb)
        {
            Debugs.Get.PJTrackInOut?.Info($"{pcb.LaneNo} | {pcb.Barcode}");
            Debugs.Get.PJ?.Info($"{pcb.LaneNo} | {pcb.Barcode}");

            await Task.Run(() => SendRwFinishRst(pcb.Barcode));
        }

        private async void MmiEvts_AL_StateChanged(object s, int alid, bool alcd, string altx)
        {
            Debugs.Get.PJ?.Info($"ALARM => ALID: {alid}, ALCD: {alcd}, ALTX: {altx}");

            PV.Get.IsAlarmed = alcd;

            await Task.Run(() => SendEqStatusChgRpt());
            await Task.Run(() => SendEqAlarmRpt(alcd, $"A{alid:000}", altx));
        }

        #endregion

        #region MesTimeoutTimer

        private void MesTimeoutTimer_Initial()
        {
            if (MesTimeoutTimer == null && SV.Get.NoResponseWaitTime > 0)
            {
                MesTimeoutTimer = new System.Timers.Timer((double)SV.Get.NoResponseWaitTime * 1000d);
                MesTimeoutTimer.AutoReset = false;
                MesTimeoutTimer.Elapsed += MesTimeoutTimer_Elapsed;
            }
        }

        private void MesTimeoutTimer_Dispose()
        {
            if (MesTimeoutTimer != null)
            {
                MesTimeoutTimer.Stop();
                MesTimeoutTimer.Elapsed -= MesTimeoutTimer_Elapsed;
                MesTimeoutTimer.Dispose();
                MesTimeoutTimer = null;
            }
        }

        private void MesTimeoutTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            OnMesTimeout();
        }

        #endregion

        #region MesSocket

        private void MesSocket_Initial()
        {
            Debugs.Get.PJ?.Info("MES: INIT");
            OnBlockSmema(true);

            MesTimeoutTimer_Initial();

            if (_MesSocket == null)
            {
                _MesSocket = new PassiveSocket_1vs1(Encoding.GetEncoding("euc-kr"), SV.Get.MesPort.ToInt());
                _MesSocket.STX = "";
                _MesSocket.ETX = "\n\n";
                _MesSocket.Connected += MesSocket_Connected;
                _MesSocket.MessageReceived += MesSocket_MessageReceived;
                _MesSocket.MessageSent += MesSocket_MessageSent;
                _MesSocket.Begin();
            }
        }

        private void MesSocket_Dispose()
        {
            Debugs.Get.PJ?.Info("MES: DISPOSE");

            MesTimeoutTimer_Dispose();

            if (_MesSocket != null)
            {
                _MesSocket.Dispose();
                _MesSocket = null;
            }

            OnMesConnected(false);
            OnBlockSmema(false);
        }

        private void MesSocket_Connected(object s, bool connected)
        {
            Debugs.Get.PJ?.Info($"MES: CONNECTED => {connected}");
            OnMesConnected(connected);
        }

        private void MesSocket_MessageSent(object s, string message)
        {
            Debugs.Get.PJ?.Info($"MES: SENT => {message}");
            MesTimeoutTimer?.Start();
        }

        private void MesSocket_MessageReceived(object s, string message)
        {
            Debugs.Get.PJ?.Info($"MES: RECEIVED => {message}");
            MesTimeoutTimer?.Stop();
            MesSocket_ParseMessage(message);
        }

        private void MesSocket_ParseMessage(string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                Debugs.Get.PJ?.Error("MESSAGE IS NULL OR EMPTY.");
            }
            Debugs.Get.PJ?.Info($"MES: PARSING");
            try
            {
                var msgid = message.Substring("<MSG_ID>", "</MSG_ID>").Trim();
                switch (msgid)
                {
                    case "EQ_STATUS_CHG_RPL": ReceiveEqStatusChgRpl(XML.ToClass<EQ_STATUS_CHG_RPL.MESSAGE>(message)); break;

                    case "EQ_ALARM_RPL": ReceiveEqAlarmRpl(XML.ToClass<EQ_ALARM_RPL.MESSAGE>(message)); break;

                    case "RW_BC_READ_RPL": ReceiveRwBcReadRpl(XML.ToClass<RW_BC_READ_RPL.MESSAGE>(message)); break;

                    case "RW_FINISH_RPL": ReceiveRwFinishRpl(XML.ToClass<RW_FINISH_RPL.MESSAGE>(message)); break;

                        //default: PjeMainLog?.Error($"MESSAGE WAS WRONG."); break;
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.PJ?.Error(ex);
            }
        }

        #region RECEIVE

        private void ReceiveEqStatusChgRpl(EQ_STATUS_CHG_RPL.MESSAGE converted)
        {
            if (converted == null)
            {
                Debugs.Get.PJ?.Error("MES: PARSED => NULL");
                return;
            }

            Debugs.Get.PJ?.Info("MES: PARSED => EQ_STATUS_CHG_RPL");
            var rptxt = converted.REPLY_TEXT;
            OnNoticed(rptxt);

            //if( converted.REPLY != "0" )
            //{
            //    OnPopupMessage( rptxt );
            //}
        }

        private void ReceiveEqAlarmRpl(EQ_ALARM_RPL.MESSAGE converted)
        {
            if (converted == null)
            {
                Debugs.Get.PJ?.Error("MES: PARSED => NULL");
                return;
            }

            Debugs.Get.PJ?.Info("MES: PARSED => EQ_ALARM_RPL");
            var rptxt = converted.REPLY_TEXT;
            OnNoticed(rptxt);

            //if( converted.REPLY != "0" )
            //{
            //    OnPopupMessage( rptxt );
            //}
        }

        private void ReceiveRwBcReadRpl(RW_BC_READ_RPL.MESSAGE converted)
        {
            if (converted == null)
            {
                Debugs.Get.PJ?.Error("MES: PARSED => NULL");
                return;
            }

            Debugs.Get.PJ?.Info("MES: PARSED => RW_BC_READ_RPL");
            var rptxt = converted.REPLY_TEXT;
            OnNoticed(rptxt);

            if (converted.REPLY == "0")
            {
                Debugs.Get.PJ?.Info("PCB PASS => true");
                OnPassPcb(true);
            }
            else if (converted.REPLY == "2")
            {
                Debugs.Get.PJ?.Info("BC READ");
                OnResetBcd();
            }
            else
            {
                Debugs.Get.PJ?.Info("PCB PASS => false");
                OnPassPcb(false);

                OnPopupMessage(rptxt);
            }
        }

        private void ReceiveRwFinishRpl(RW_FINISH_RPL.MESSAGE converted)
        {
            if (converted == null)
            {
                Debugs.Get.PJ?.Error("MES: PARSED => NULL");
                return;
            }

            Debugs.Get.PJ?.Info("MES: PARSED => RW_FINISH_RPL");
            var rptxt = converted.REPLY_TEXT;
            OnNoticed(rptxt);

            if (converted.REPLY != "0")
            {
                OnPopupMessage(rptxt);
            }
        }

        #endregion

        #region SEND

        private void SendEqStatusChgRpt()
        {
            if (PV.Get.Mode == PV.Get.OldMode) return;
            else PV.Get.OldMode = PV.Get.Mode;

            var message = new EQ_STATUS_CHG_RPT.MESSAGE
            {
                EQUIP_ID = SV.Get.MesEQUIP_ID,
                DATE = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),

                STATE = PV.Get.Mode.ToIntStr(),
            };

            var msg = XML.ToString(message).Remove("<?", "?>").Trim();
            _MesSocket?.Send(msg);
        }

        private void SendEqAlarmRpt(bool alcd, string alid, string altx)
        {
            var message = new EQ_ALARM_RPT.MESSAGE
            {
                EQUIP_ID = SV.Get.MesEQUIP_ID,
                DATE = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),

                STEP = alcd ? "S" : "R",
                ALARM_ID = alid,
                ALARM_MSG = altx,
            };

            var msg = XML.ToString(message).Remove("<?", "?>").Trim();
            _MesSocket?.Send(msg);
        }

        private void SendRwBcReadRpt(string barcode)
        {
            try
            {
                if (_MmiEvts.Pv.HeatZoneCount == 10)
                {
                    var message = new RW_BC_READ_RPT.MESSAGE
                    {
                        EQUIP_ID = SV.Get.MesEQUIP_ID,
                        DATE = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),

                        BARCODE = barcode,
                        O2 = $"{PV.Get.O2}",
                        HEAT_TOP = $"{PV.Get.FAN_RPM1}",
                        HEAT_BOT = $"{PV.Get.FAN_RPM2}",
                        COOL = $"{PV.Get.FAN_RPM3}",
                        CONVEYER_SPEED = $"{PV.Get.SPEED1}",

                        TOP_TEMP01 = $"{PV.Get.TEMP1}",
                        BOT_TEMP01 = $"{PV.Get.TEMP2}",
                        TOP_TEMP02 = $"{PV.Get.TEMP3}",
                        BOT_TEMP02 = $"{PV.Get.TEMP4}",
                        TOP_TEMP03 = $"{PV.Get.TEMP5}",
                        BOT_TEMP03 = $"{PV.Get.TEMP6}",
                        TOP_TEMP04 = $"{PV.Get.TEMP7}",
                        BOT_TEMP04 = $"{PV.Get.TEMP8}",
                        TOP_TEMP05 = $"{PV.Get.TEMP9}",
                        BOT_TEMP05 = $"{PV.Get.TEMP10}",
                        TOP_TEMP06 = $"{PV.Get.TEMP11}",
                        BOT_TEMP06 = $"{PV.Get.TEMP12}",
                        TOP_TEMP07 = $"{PV.Get.TEMP13}",
                        BOT_TEMP07 = $"{PV.Get.TEMP14}",
                        TOP_TEMP08 = $"{PV.Get.TEMP15}",
                        BOT_TEMP08 = $"{PV.Get.TEMP16}",
                        TOP_TEMP09 = $"{PV.Get.TEMP17}",
                        BOT_TEMP09 = $"{PV.Get.TEMP18}",
                        TOP_TEMP10 = $"{PV.Get.TEMP19}",
                        BOT_TEMP10 = $"{PV.Get.TEMP20}",
                    };

                    var msg = XML.ToString(message).Remove("<?", "?>").Trim();
                    _MesSocket?.Send(msg);

                }
                else if (_MmiEvts.Pv.HeatZoneCount == 11)
                {
                    var message = new RW_BC_READ_RPT1.MESSAGE
                    {
                        EQUIP_ID = SV.Get.MesEQUIP_ID,
                        DATE = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),

                        BARCODE = barcode,
                        O2 = $"{PV.Get.O2}",
                        HEAT_TOP = $"{PV.Get.FAN_RPM1}",
                        HEAT_BOT = $"{PV.Get.FAN_RPM2}",
                        COOL = $"{PV.Get.FAN_RPM3}",
                        CONVEYER_SPEED = $"{PV.Get.SPEED1}",

                        TOP_TEMP01 = $"{PV.Get.TEMP1}",
                        BOT_TEMP01 = $"{PV.Get.TEMP2}",
                        TOP_TEMP02 = $"{PV.Get.TEMP3}",
                        BOT_TEMP02 = $"{PV.Get.TEMP4}",
                        TOP_TEMP03 = $"{PV.Get.TEMP5}",
                        BOT_TEMP03 = $"{PV.Get.TEMP6}",
                        TOP_TEMP04 = $"{PV.Get.TEMP7}",
                        BOT_TEMP04 = $"{PV.Get.TEMP8}",
                        TOP_TEMP05 = $"{PV.Get.TEMP9}",
                        BOT_TEMP05 = $"{PV.Get.TEMP10}",
                        TOP_TEMP06 = $"{PV.Get.TEMP11}",
                        BOT_TEMP06 = $"{PV.Get.TEMP12}",
                        TOP_TEMP07 = $"{PV.Get.TEMP13}",
                        BOT_TEMP07 = $"{PV.Get.TEMP14}",
                        TOP_TEMP08 = $"{PV.Get.TEMP15}",
                        BOT_TEMP08 = $"{PV.Get.TEMP16}",
                        TOP_TEMP09 = $"{PV.Get.TEMP17}",
                        BOT_TEMP09 = $"{PV.Get.TEMP18}",
                        TOP_TEMP10 = $"{PV.Get.TEMP19}",
                        BOT_TEMP10 = $"{PV.Get.TEMP20}",
                        TOP_TEMP11 = $"{PV.Get.TEMP21}",
                        BOT_TEMP11 = $"{PV.Get.TEMP22}",
                    };

                    var msg = XML.ToString(message).Remove("<?", "?>").Trim();
                    _MesSocket?.Send(msg);
                }
            }
            catch (Exception ex)
            {
                //TError.Error(ex);
            }
        }

        private void SendRwFinishRst(string barcode)
        {
            try
            {
                if (_MmiEvts.Pv.HeatZoneCount == 10)
                {
                    var message = new RW_FINISH_RST.MESSAGE
                    {
                        EQUIP_ID = SV.Get.MesEQUIP_ID,
                        DATE = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),

                        BARCODE = barcode,
                        O2 = $"{PV.Get.O2}",
                        HEAT_TOP = $"{PV.Get.FAN_RPM1}",
                        HEAT_BOT = $"{PV.Get.FAN_RPM2}",
                        COOL = $"{PV.Get.FAN_RPM3}",
                        CONVEYER_SPEED = $"{PV.Get.SPEED1}",
                        TOP_TEMP01 = $"{PV.Get.TEMP1}",
                        BOT_TEMP01 = $"{PV.Get.TEMP2}",
                        TOP_TEMP02 = $"{PV.Get.TEMP3}",
                        BOT_TEMP02 = $"{PV.Get.TEMP4}",
                        TOP_TEMP03 = $"{PV.Get.TEMP5}",
                        BOT_TEMP03 = $"{PV.Get.TEMP6}",
                        TOP_TEMP04 = $"{PV.Get.TEMP7}",
                        BOT_TEMP04 = $"{PV.Get.TEMP8}",
                        TOP_TEMP05 = $"{PV.Get.TEMP9}",
                        BOT_TEMP05 = $"{PV.Get.TEMP10}",
                        TOP_TEMP06 = $"{PV.Get.TEMP11}",
                        BOT_TEMP06 = $"{PV.Get.TEMP12}",
                        TOP_TEMP07 = $"{PV.Get.TEMP13}",
                        BOT_TEMP07 = $"{PV.Get.TEMP14}",
                        TOP_TEMP08 = $"{PV.Get.TEMP15}",
                        BOT_TEMP08 = $"{PV.Get.TEMP16}",
                        TOP_TEMP09 = $"{PV.Get.TEMP17}",
                        BOT_TEMP09 = $"{PV.Get.TEMP18}",
                        TOP_TEMP10 = $"{PV.Get.TEMP19}",
                        BOT_TEMP10 = $"{PV.Get.TEMP20}",
                    };

                    var msg = XML.ToString(message).Remove("<?", "?>").Trim();
                    _MesSocket?.Send(msg); 
                }
                else if (_MmiEvts.Pv.HeatZoneCount == 11)
                {
                    var message = new RW_FINISH_RST1.MESSAGE
                    {
                        EQUIP_ID = SV.Get.MesEQUIP_ID,
                        DATE = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),

                        BARCODE = barcode,
                        O2 = $"{PV.Get.O2}",
                        HEAT_TOP = $"{PV.Get.FAN_RPM1}",
                        HEAT_BOT = $"{PV.Get.FAN_RPM2}",
                        COOL = $"{PV.Get.FAN_RPM3}",
                        CONVEYER_SPEED = $"{PV.Get.SPEED1}",
                        TOP_TEMP01 = $"{PV.Get.TEMP1}",
                        BOT_TEMP01 = $"{PV.Get.TEMP2}",
                        TOP_TEMP02 = $"{PV.Get.TEMP3}",
                        BOT_TEMP02 = $"{PV.Get.TEMP4}",
                        TOP_TEMP03 = $"{PV.Get.TEMP5}",
                        BOT_TEMP03 = $"{PV.Get.TEMP6}",
                        TOP_TEMP04 = $"{PV.Get.TEMP7}",
                        BOT_TEMP04 = $"{PV.Get.TEMP8}",
                        TOP_TEMP05 = $"{PV.Get.TEMP9}",
                        BOT_TEMP05 = $"{PV.Get.TEMP10}",
                        TOP_TEMP06 = $"{PV.Get.TEMP11}",
                        BOT_TEMP06 = $"{PV.Get.TEMP12}",
                        TOP_TEMP07 = $"{PV.Get.TEMP13}",
                        BOT_TEMP07 = $"{PV.Get.TEMP14}",
                        TOP_TEMP08 = $"{PV.Get.TEMP15}",
                        BOT_TEMP08 = $"{PV.Get.TEMP16}",
                        TOP_TEMP09 = $"{PV.Get.TEMP17}",
                        BOT_TEMP09 = $"{PV.Get.TEMP18}",
                        TOP_TEMP10 = $"{PV.Get.TEMP19}",
                        BOT_TEMP10 = $"{PV.Get.TEMP20}",
                        TOP_TEMP11 = $"{PV.Get.TEMP21}",
                        BOT_TEMP11 = $"{PV.Get.TEMP22}",
                    };

                    var msg = XML.ToString(message).Remove("<?", "?>").Trim();
                    _MesSocket?.Send(msg);
                }
            }
            catch (Exception ex)
            {
                //TError.Error(ex);
            }
        }

        #endregion

        #endregion

        #region ScannerSerialPort

        private void ScannerPort_Initial()
        {
            ScannerDelayTimer_Initial();

            if (ScannerPort == null)
            {
                ScannerPort = new TSerialPort1("", "\r\n", 5000);
                ScannerPort.PortOpened += ScannerPort_PortOpened;
                ScannerPort.Received += ScannerPort_Received;
                ScannerPort.Sent += ScannerPort_Sent;

                if (System.IO.Ports.SerialPort.GetPortNames().Any(x => x == SV.Get.ScannerPortName))
                {
                    ScannerPort.Start(
                        SV.Get.ScannerPortName,
                        SV.Get.ScannerBaudrate.ToInt(),
                        SV.Get.ScannerDataBits.ToInt(),
                        SV.Get.ScannerStopBits,
                        SV.Get.ScannerParity);
                }
                else
                {
                    OnPopupMessage("포트 설정이 잘못 되었습니다. 재설정해주십시요.");
                }
            }
        }

        private void ScannerPort_Dispose()
        {
            ScannerDelayTimer_Dispose();

            if (ScannerPort != null)
            {
                ScannerPort.Stop();
                ScannerPort.PortOpened -= ScannerPort_PortOpened;
                ScannerPort.Received -= ScannerPort_Received;
                ScannerPort.Sent -= ScannerPort_Sent;
                ScannerPort.Dispose();
                ScannerPort = null;
            }
        }

        private void ScannerPort_Sent(object s, string msg)
        {
            Debugs.Get.PJ?.Info($"Sent => {msg}");
        }

        private void ScannerPort_Received(object s, string barcode)
        {
            OnBarcodRead(barcode);
        }

        private void ScannerPort_PortOpened(object s, bool isOpen)
        {
            OnScannerPortOpened(isOpen);
        }

        #endregion

        #region ScannerDelayTimer

        private void ScannerDelayTimer_Initial()
        {
            Debugs.Get.PJ?.Info();

            IsScannerDelayTime = false;

            if (ScannerDelayTimer == null && SV.Get.ScannerDelayTime > 0)
            {
                ScannerDelayTimer = new System.Timers.Timer((double)SV.Get.ScannerDelayTime * 1000);
                ScannerDelayTimer.AutoReset = false;
                ScannerDelayTimer.Elapsed += ScannerDelayTimer_Elapsed;
            }
        }

        private void ScannerDelayTimer_Dispose()
        {
            Debugs.Get.PJ?.Info();

            if (ScannerDelayTimer != null)
            {
                ScannerDelayTimer.Stop();
                ScannerDelayTimer.Elapsed -= ScannerDelayTimer_Elapsed;
                ScannerDelayTimer.Dispose();
                ScannerDelayTimer = null;
            }
        }

        private void ScannerDelayTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            IsScannerDelayTime = false;
            Debugs.Get.PJ?.Info($"IsScannerDelayTime = false");
        }

        #endregion

        #region ScannerSocket

        //private void ScannerSocket_Initial()
        //{
        //    mesLog?.Info( "SCANNER: INITIALIZE" );
        //    if( _ScannerSocket == null )
        //    {
        //        _ScannerSocket = new TScanner( TScanner.MODE.MATRIX );
        //        _ScannerSocket.IP = SV.Get.ScannerIP;
        //        _ScannerSocket.Port = SV.Get.ScannerPort;
        //        _ScannerSocket.Header = "\x2";
        //        _ScannerSocket.Terminator = "\x3";
        //        _ScannerSocket.BarcodeReceived += ScannerSocket_BarcodeReceived;
        //        _ScannerSocket.PortOpened += ScannerSocket_PortOpened;
        //        _ScannerSocket.RequestSent += ScannerSocket_RequestSent;
        //        _ScannerSocket.Init();
        //        _ScannerSocket.Start();
        //    }
        //}

        //private void ScannerSocket_Dispose()
        //{
        //    mesLog?.Info( "SCANNER: DISPOSE" );
        //    if( _ScannerSocket != null )
        //    {
        //        _ScannerSocket.Stop();
        //        _ScannerSocket.BarcodeReceived -= ScannerSocket_BarcodeReceived;
        //        _ScannerSocket.PortOpened -= ScannerSocket_PortOpened;
        //        _ScannerSocket.RequestSent -= ScannerSocket_RequestSent;
        //        _ScannerSocket.Dispose();
        //        _ScannerSocket = null;
        //    }
        //    OnScannerConnected( false );
        //}

        //private void ScannerSocket_RequestSent( object s, string msg )
        //{
        //    mesLog?.Info( $"SCANNER: SENT => {msg}" );
        //}

        //private void ScannerSocket_PortOpened( object s, bool connected )
        //{
        //    mesLog?.Info( $"SCANNER: CONNECTED => {connected}" );
        //    OnScannerConnected( connected );
        //}

        //private async void ScannerSocket_BarcodeReceived( object s, string msg )
        //{
        //    try
        //    {
        //        mesLog?.Info( $"SCANNER: RECEIVED => {msg}" );
        //        if( string.IsNullOrEmpty( msg ) )
        //            return;

        //        var splited = msg.Split( '/' );
        //        if( splited?.Length != 2 )
        //            return;

        //        mesLog?.Info( $"SCANNER: BARCODE => {splited[1]}" );
        //        var barcode = splited[1];

        //        OnBarcodRead( barcode );

        //        await Task.Run( () => SendRwBcReadRpt( barcode ) );
        //    }
        //    catch( Exception ex )
        //    {
        //        mesLog?.Error( ex );
        //    }
        //}

        #endregion
    }
}
