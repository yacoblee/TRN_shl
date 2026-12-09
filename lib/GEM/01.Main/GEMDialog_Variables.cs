using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using System.IO;
using TsmReference;
using System.Runtime.Remoting.Messaging;

namespace HSMS
{
    public partial class GEMDialog
    {
        public event TEvent Initialized;
        public event TEvent<bool, string> Connected;
        public event TEvent<bool> Established;
        public event TEvent<CtrlStat> ControlStateChanged;
        public event TEvent Applied;

        protected virtual void OnInitialized(bool passive, string ip, int port)
        {
            Initialized?.BeginInvoke(this, new object[] { passive, ip, port }, new AsyncCallback(InitializedCallback), null);
        }
        private void InitializedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected virtual void OnConnected(bool connected, string ip)
        {
            SetConnected = connected;
            Connected?.BeginInvoke(this, connected, ip, new AsyncCallback(ConnectedCallback), null);
        }
        private void ConnectedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<bool, string>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected virtual void OnEstablished(bool established)
        {
            SetEstablished = established;
            Established?.BeginInvoke(this, established, new AsyncCallback(EstablishedCallback), null);
        }
        private void EstablishedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<bool>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected virtual void OnControlStateChanged(CtrlStat ctrlStat)
        {
            ControlStateChanged?.BeginInvoke(this, ctrlStat, new AsyncCallback(ControlStateChangedCallback), null);
        }
        private void ControlStateChangedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<CtrlStat>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected virtual void OnApplied(bool passive, string ip, int port)
        {
            Applied?.BeginInvoke(this, new object[] { passive, ip, port }, new AsyncCallback(AppliedCallback), null);
        }
        private void AppliedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public enum _OPT { Amkor, SEM_ACI, SEM_EAD, SSE_Module }
        public enum CtrlStat { OFFLINE, ONLINE_REMOTE, ONLINE_LOCAL }

        const int SC_CLOSE = 0xF060;
        const int MF_ENABLED = 0x0;
        const int MF_GRAYED = 0x1;
        const int MF_DISABLED = 0x2;

        public bool saveLogParameterChanged;

        PortInfo _portInfo = new PortInfo();
        FileInfo fileinfo = new FileInfo(Application.ExecutablePath);

        bool _IsConnected = false;
        bool _IsEstablished = false;
        CtrlStat _ControlState = CtrlStat.OFFLINE;

        _OPT _Mode;

        private bool SetEstablished
        {
            set
            {
                _IsEstablished = value;
                uiLbl_Established.Text = value ? "Established" : "Not Established";
            }
        }

        private bool SetConnected
        {
            set
            {
                _IsConnected = value;
                uiLbl_Connection.Text = value ? "Connected" : "Not Connected";
            }
        }

        private CtrlStat SetControlState
        {
            set
            {
                _ControlState = value;

                uiLbl_ControlState.Text = value.ToString();
                switch (value)
                {
                    case CtrlStat.ONLINE_REMOTE:
                        uiLbl_ControlState.ForeColor = System.Drawing.Color.DarkGreen;
                        break;
                    case CtrlStat.ONLINE_LOCAL:
                        uiLbl_ControlState.ForeColor = System.Drawing.Color.DarkGoldenrod;
                        break;
                    case CtrlStat.OFFLINE:
                        uiLbl_ControlState.ForeColor = System.Drawing.Color.DarkRed;
                        break;
                }
            }
            get
            {
                return _ControlState;
            }
        }

        // ===== Setting

        private int _DevID;
        protected int DevID
        {
            get => _DevID;
            set
            {
                _DevID = value;
                uiGEM.DeviceID = (short)value;
                uiTbx_deviceID.Text = value.ToString();
            }
        }

        private string _IP;
        protected string IP
        {
            get => _IP;
            set
            {
                _IP = value;
                uiTbx_IP.Text = value;
                uiGEM?.SetIP(value);
            }
        }

        private int _Port;
        protected int Port
        {
            get => _Port;
            set
            {
                _Port = value;
                uiTbx_port.Text = value.ToString();
                uiGEM.Port = (short)value;
            }
        }

        private int _RetryCount;
        protected int Retry
        {
            get => _RetryCount;
            set
            {
                _RetryCount = value;
                uiTbx_retry.Text = value.ToString();
                uiGEM.RetryCount = (short)value;
            }
        }
        protected int T3
        {
            set
            {
                uiTbx_T3.Text = value.ToString();
                uiGEM.T3 = (short)value;
            }
            get
            {
                return uiGEM.T3;
            }
        }
        protected int T5
        {
            set
            {
                uiTbx_T5.Text = value.ToString();
                uiGEM.T5 = (short)value;
            }
            get
            {
                return uiGEM.T5;
            }
        }
        protected int T6
        {
            set
            {
                uiTbx_T6.Text = value.ToString();
                uiGEM.T6 = (short)value;
            }
            get
            {
                return uiGEM.T6;
            }
        }
        protected int T7
        {
            set
            {
                uiTbx_T7.Text = value.ToString();
                uiGEM.T7 = (short)value;
            }
            get
            {
                return uiGEM.T7;
            }
        }
        protected int T8
        {
            set
            {
                uiTbx_T8.Text = value.ToString();
                uiGEM.T8 = (short)value;
            }
            get
            {
                return uiGEM.T8;
            }
        }
        protected int LinkTestInterval
        {
            set
            {
                uiTbx_linkTestInterval.Text = value.ToString();
                uiGEM.LinkTestInterval = (short)value;
            }
            get
            {
                return uiGEM.LinkTestInterval;
            }
        }

        protected bool PassiveMode
        {
            set
            {
                if (uiGEM != null)          uiGEM.PassiveMode = Convert.ToInt16(value);
                if (uiRdo_Passive != null)  uiRdo_Passive.Checked = value;
                if (uiRdo_Active != null)   uiRdo_Active.Checked = !value;
                if (uiTbx_IP != null)       uiTbx_IP.Enabled = !value;
            }
            get
            {
                return Convert.ToBoolean(uiGEM.PassiveMode);
            }
        }
        protected int EstablishCommRequestTimer
        {
            set
            {
                uiGEM.CommRequest = (short)value;
            }
            get
            {
                return uiGEM.CommRequest;
            }
        }

        private int _TimeFormat;
        protected int TimeFormat
        {
            get => _TimeFormat;
            set
            {
                _TimeFormat = value;
                uiGEM.SetTimeFormat((short)value);
            }
        }
        protected string _ModelName;
        protected string ModelName
        {
            set
            {
                _ModelName = value;
                uiTbx_ModelName.Text = value;
                uiGEM.SetModelName(value);
            }
            get
            {
                return _ModelName;
            }
        }
        protected string _SoftRev;
        protected string SoftRev
        {
            set
            {
                uiGEM.SetSoftRev(value);
                uiTbx_SoftRev.Text = value;
                _SoftRev = value;
            }
            get
            {
                return _SoftRev;
            }
        }

        private string _LogFilePath;
        protected string LogFilePath
        {
            get => _LogFilePath;
            set
            {
                _LogFilePath = value;
                uiGEM.SetLogFile(value);
            }
        }
        protected int LogRetention
        {
            set
            {
                uiGEM.SetLogRetention((short)value);
            }
            get
            {
                return uiGEM.GetLogRetention();
            }
        }
        private string _FormatFileName;
        protected string FormatFileName
        {
            get => _FormatFileName;
            set
            {
                _FormatFileName = value;
                uiGEM.SetFormatFile(value);
            }
        }

        private bool _spoolEnabled;
        protected bool SpoolEnabled
        {
            set
            {
                _spoolEnabled = value;
                if (value)
                    uiGEM?.EnableSpooling();
                else
                    uiGEM?.DisableSpooling();
            }
            get
            {
                return _spoolEnabled;
            }
        }

        private bool _spoolOverwrite;
        protected bool SpoolOverwrite
        {
            set
            {
                _spoolOverwrite = value;
                if (value)
                    uiGEM?.EnableSpoolOverwrite();
                else
                    uiGEM?.DisableSpoolOverwrite();
            }
            get
            {
                return _spoolOverwrite;
            }
        }
        protected int FormatCheckUse
        {
            set
            {
                uiGEM.SetFormatCheck((short)value);
            }
            get
            {
                return uiGEM.GetFormatCheck();
            }
        }

        private int _spoolMaxCount;
        protected int SpoolMaxCount
        {
            set
            {
                _spoolMaxCount = value;
                uiGEM?.SetMaxSpoolCount((uint)value);
            }
            get
            {
                return _spoolMaxCount;
            }
        }

        private int _spoolMaxTransmitCount;
        protected int SpoolMaxTransmitCount
        {
            set
            {
                _spoolMaxTransmitCount = value;
                uiGEM?.SetMaxSpoolTransmitCount((uint)value);
            }
            get
            {
                return _spoolMaxTransmitCount;
            }
        }
        protected string TerminalMessage
        {
            get { return uiTbx_Msg.Text; }
        }
    }
}
