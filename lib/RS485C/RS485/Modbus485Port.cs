using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO.Ports;
using TsmReference;
using System.Runtime.Remoting.Messaging;

namespace MODBUS
{
    public enum RS485C_TYPE { ASCII, RTU }

    public class Modbus485Port : IDisposable
    {
        //public readonly NLogger<Modbus485Port> ModbusRs485cLogger = NLogger<Modbus485Port>.GetLogger("RS485C");

        public event TEvent<bool> Linked;
        public event TEvent<string> Received;
        public event TEvent<string> Sent;
        public event TEvent<SerialError> ErrorReceived;
        public event TEvent<SerialPinChange> PinChanged;

        private SerialPort _SerialPort;
        private StringBuilder _SerialReceiveQue = new StringBuilder();
        private bool _disposed = false;
        public RS485C_TYPE Type { get; set; }
        public byte Address { get; set; }
        public byte Function { get; set; }
        public string PortName { get; set; }
        public int BaudRate { get; set; }
        public Parity Parity { get; set; }
        public int DataBits { get; set; }
        public StopBits StopBits { get; set; }



        public Modbus485Port(RS485C_TYPE type = RS485C_TYPE.RTU)
        {
            Type = type;
        }

        public void Initialize()
        {
            if (_SerialPort == null)
            {
                _SerialPort = new SerialPort(PortName, BaudRate, Parity, DataBits, StopBits);
                _SerialPort.Disposed += SerialPort_Disposed;
                _SerialPort.DataReceived += SerialPort_DataReceived;
                _SerialPort.ErrorReceived += SerialPort_ErrorReceived;
                _SerialPort.PinChanged += SerialPort_PinChanged;
                _SerialPort.Open();

                if (_SerialPort.IsOpen)
                {
                    OnLinked(true);
                }
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public void Send(string data)
        {
            switch (Type)
            {
            case RS485C_TYPE.ASCII:
                {
                    var packet = ASCII.Packet.GetPacket(Address, Function, data);
                    _SerialPort?.Write(packet);
                    //ModbusRs485cLogger.Info(packet);
                }
                break;

            case RS485C_TYPE.RTU:
                {
                    var packet = RTU.Packet.GetPacket(Address, Function, data);
                    _SerialPort?.Write(packet);
                    //ModbusRs485cLogger.Info(packet);
                }
                break;
            }

            OnSent(data);
        }



        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
                return;
            if (disposing)
            {
                if (_SerialPort != null)
                {
                    if(_SerialPort.IsOpen)
                    {
                        _SerialPort.DiscardInBuffer();
                        _SerialPort.DiscardOutBuffer();
                        System.Threading.Tasks.Task.Factory.StartNew(()=>_SerialPort?.Close())?.Wait();
                    }
                    _SerialPort.Dispose();
                    _SerialPort = null;
                }

                TEVENT.Unsubscribe(ref Linked);
                TEVENT.Unsubscribe(ref Received);
                TEVENT.Unsubscribe(ref Sent);
            }
            _disposed = true;
        }

        protected virtual void OnReceived(string data)
        {
            Received?.BeginInvoke(this, data, new AsyncCallback(ReceivedCallback), null);
        }
        private void ReceivedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<string>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected virtual void OnSent(string data)
        {
            Sent?.BeginInvoke(this, data, new AsyncCallback(SentCallback), null);
        }
        private void SentCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<string>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected virtual void OnLinked(bool linked)
        {
            Linked?.BeginInvoke(this, linked, new AsyncCallback(LinkedCallback), null);
        }
        private void LinkedCallback(IAsyncResult ar)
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

        protected virtual void OnErrorReceived(SerialError error)
        {
            ErrorReceived?.BeginInvoke(this, error, new AsyncCallback(ErrorReceivedCallback), null);
        }
        private void ErrorReceivedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<SerialError>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected virtual void OnPinChanged(SerialPinChange pinChange)
        {
            PinChanged?.BeginInvoke(this, pinChange, new AsyncCallback(PinChangedCallback), null);
        }
        private void PinChangedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<SerialPinChange>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }



        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            var port = (SerialPort)sender;

            switch (Type)
            {
            case RS485C_TYPE.ASCII:
                {
                    _SerialReceiveQue.Append(port.ReadExisting());
                    var packet = _SerialReceiveQue.ToString();
                    //ModbusRs485cLogger.Info(packet);

                    if (ASCII.Packet.IsPacketInvalid(packet))
                    {
                        break;
                    }
                    else
                    {
                        var data = ASCII.Packet.ParsePacket(packet);
                        OnReceived(data);
                        _SerialReceiveQue.Clear();
                    }
                }
                break;

            case RS485C_TYPE.RTU:
                {
                    _SerialReceiveQue.Append(port.ReadExisting());
                    var packet = _SerialReceiveQue.ToString();
                    //ModbusRs485cLogger.Info(packet);

                    if (RTU.Packet.IsPacketInvalid(packet))
                    {
                        break;
                    }
                    else
                    {
                        var data = RTU.Packet.ParsePacket(packet);
                        OnReceived(data);
                        _SerialReceiveQue.Clear();
                    }
                }
                break;
            }
        }

        private void SerialPort_Disposed(object sender, EventArgs e)
        {
            OnLinked(false);
        }

        private void SerialPort_ErrorReceived(object sender, SerialErrorReceivedEventArgs e)
        {
            OnErrorReceived(e.EventType);
        }

        private void SerialPort_PinChanged(object sender, SerialPinChangedEventArgs e)
        {
            OnPinChanged(e.EventType);
        }
    }
}
