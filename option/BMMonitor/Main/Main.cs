using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;
using Omron;
using System.Threading.Tasks;
using System.Runtime.Remoting.Messaging;

namespace RPMS
{
    public class Main
    {
        //private readonly NLogger5 _log = new NLogger5("RPMS_Main");

        #region Events
        public event TEvent<bool> PortOpenedChanged;
        protected virtual void OnPortOpenedChanged(bool open)
        {
            if(_isOpen != open)
            {
                _isOpen = open;
                Debugs.Get.RPMS?.Info($"[O] {open}");
                PortOpenedChanged?.Invoke(this, open);
            }
        }
        

        public event TEvent<bool> ConnectedChanged;
        protected virtual void OnConnectedChanged(bool connected)
        {
            if(_IsConnected != connected)
            {
                _IsConnected = connected;
                Debugs.Get.RPMS?.Info($"[E] {!connected}");
                ConnectedChanged?.BeginInvoke(this, connected, new AsyncCallback(ConnectedChangedCallback), null);
            }
        }
         private void ConnectedChangedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as System.Runtime.Remoting.Messaging.AsyncResult;
                var caller = result?.AsyncDelegate as TEvent<bool>;
                caller?.EndInvoke(ar);
            }
            catch (Exception ex)
            {
                Debugs.Get.RPMS.Error(ex);
            }
        }

        public event TEvent<int, int> DataReceived;
        protected virtual void OnDataReceived(int address, int value)
        {
            Debugs.Get.RPMS?.Info($"[R] ADDRESS = {address}, VALUE = {value}");
            DataReceived?.BeginInvoke(this, address, value, new AsyncCallback(DataReceivedCallback), null);
        }
        private void DataReceivedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as System.Runtime.Remoting.Messaging.AsyncResult;
                var caller = result?.AsyncDelegate as TEvent<int, int>;
                caller?.EndInvoke(ar);
            }
            catch (Exception ex)
            {
                Debugs.Get.RPMS.Error(ex);
            }
        }

        public event TEvent<string> DataSent;
        private void OnDataSent(string data)
        {
            Debugs.Get.RPMS?.Info($"[S] {data}");
            DataSent?.BeginInvoke(this, data, new AsyncCallback(DataSentCallback), null);
        }
        private void DataSentCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as System.Runtime.Remoting.Messaging.AsyncResult;
                var caller = result?.AsyncDelegate as TEvent<string>;
                caller?.EndInvoke(ar);
            }
            catch (Exception ex)
            {
                Debugs.Get.RPMS.Error(ex);
            }
        }

        #endregion

        #region Variables

        private bool? _isOpen = null;
        private bool? _IsConnected = null;

        private OmronSerialPort plcPort;

        #endregion

        public Main()
        {
            if(plcPort == null)
            {
                plcPort = new OmronSerialPort();

                plcPort.AddRequest(0, 16);
                plcPort.AddRequest(16, 16);

                plcPort.PortOpenedChanged += (s, opened) => OnPortOpenedChanged(opened);
                plcPort.DataSent += (s, data) => OnDataSent(data);
                plcPort.DataReceived += (s, address, value) => OnDataReceived(address, value);
                plcPort.ConnectedChanged += (s, connected) => OnConnectedChanged(connected);
            }
        }

        public void Dispose()
        {
            if(plcPort != null)
            {
                plcPort.Dispose();
                plcPort = null;
            }

            TEVENT.Unsubscribe(ref PortOpenedChanged);
            TEVENT.Unsubscribe(ref DataReceived);
            TEVENT.Unsubscribe(ref ConnectedChanged);
        }

        public void Start()
        {
            try
            {
                if(plcPort != null)
                {
                    plcPort.PortName = SVAL.Get().PortName;
                    plcPort.BaudRate = SVAL.Get().BaudRate;
                    plcPort.TimeoutInterval_ms = SVAL.Get().TimeoutInterval_s * 1000;
                    plcPort.RequestInterval_ms = SVAL.Get().RequestInterval_s * 1000;

                    plcPort.BeginConnection();
                }
            }
            catch(Exception ex)
            {
                Debugs.Get.RPMS.Error(ex);
            }
        }
        public void Stop()
        {
            try
            {
                if(plcPort != null)
                {
                    plcPort.EndConnection();
                }
            }
            catch(Exception ex)
            {
                Debugs.Get.RPMS.Error(ex);
            }
        }

        public void ShowSettingDialog(System.Globalization.CultureInfo culture = null)
        {
            var dialog = new SettingDialog(culture);
            var result = dialog.ShowDialog();
            if(result == System.Windows.Forms.DialogResult.OK)
            {
                Task.Run(() =>
                {
                    if(plcPort != null)
                    {
                        plcPort.EndConnection();

                        Task.Delay(3000);

                        plcPort.PortName = SVAL.Get().PortName;
                        plcPort.BaudRate = SVAL.Get().BaudRate;
                        plcPort.TimeoutInterval_ms = SVAL.Get().TimeoutInterval_s * 1000;
                        plcPort.RequestInterval_ms = SVAL.Get().RequestInterval_s * 1000;

                        plcPort.BeginConnection();
                    }
                });
            }
        }
    }
}
