using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Timers;
using System.IO.Ports;
using TsmReference;

namespace MOBIS.Barcode
{
    public class RS232Port
    {
        //private readonly NLogger<RS232Port> MobisRs232PortLogger = NLogger<RS232Port>.GetLogger("SCANNER_RS232C");

        public event TEvent<bool> PortOpened;
        public event TEvent<string> DataReceived;

        public bool IsOpen { get => isOpen; }
        public string PortName { get; set; } = "COM1";
        public int BaudRate { get; set; } = 9600;
        public Parity Parity { get; set; } = Parity.None;
        public int DataBits { get; set; } = 8;
        public StopBits StopBits { get; set; } = StopBits.One;

        public string STX { get; set; } = ( (char)0x02 ).ToString();
        public string ETX { get; set; } = ( (char)0x03 ).ToString();

        private SerialPort serialPort;
        private Timer connectionCheckTimer;
        private bool isOpen;
        private string readBuffer = "";
        private int errorCount = 0;



        public RS232Port(string portName = "COM1", int baudRate = 9600, Parity parity = Parity.None, int dataBits = 8, StopBits stopBits = StopBits.One)
        {
            if (string.IsNullOrEmpty(portName) || baudRate < 4800)
                return;

            PortName = portName;
            BaudRate = baudRate;
            Parity = parity;
            DataBits = dataBits;
            StopBits = stopBits;
        }



        public void Initialize()
        {
            //MobisRs232PortLogger.Info("Initialize");

            if (serialPort == null)
            {
                try
                {
                    serialPort = new SerialPort(PortName, BaudRate, Parity, DataBits, StopBits);
                    serialPort.DataReceived += SerialPort_DataReceived;
                    serialPort.Open();
                }
                catch (Exception ex)
                {
                    //MobisRs232PortLogger.Error(ex);
                }
            }
            if (connectionCheckTimer == null)
            {
                connectionCheckTimer = new Timer(3000);
                connectionCheckTimer.AutoReset = false;
                connectionCheckTimer.Elapsed += ConnectionCheckTimer_Elapsed;
                connectionCheckTimer.Start();
            }

            OnPortOpened();
        }

        public void Dispose()
        {
            //MobisRs232PortLogger.Info("Dispose");

            if (connectionCheckTimer != null)
            {
                connectionCheckTimer.Stop();
                connectionCheckTimer.Dispose();
                connectionCheckTimer = null;
            }

            if (serialPort != null)
            {
                if(serialPort.IsOpen)
                {
                    serialPort.DiscardInBuffer();
                    serialPort.DiscardOutBuffer();
                    System.Threading.Tasks.Task.Factory.StartNew(() => serialPort?.Close())?.Wait();
                }
                serialPort.Dispose();
                serialPort = null;
            }

            isOpen = false;
            PortOpened?.Invoke(this, false);

            TEVENT.Unsubscribe(ref PortOpened);
            TEVENT.Unsubscribe(ref DataReceived);
        }



        private void ConnectionCheckTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            //MobisRs232PortLogger.Info("ConnectionCheckTimer_Elapsed");

            OnPortOpened();

            connectionCheckTimer?.Start();
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                var port = sender as SerialPort;
                if (port == null) return;

                readBuffer += port.ReadExisting();
                //MobisRs232PortLogger.Info($"EVENT | SerialPort_DataReceived | ReadBuffer = {readBuffer}");

                //if (readBuffer.StartsWith(STX) && readBuffer.EndsWith(ETX))
                if (readBuffer.Contains(STX) && readBuffer.EndsWith(ETX))
                {
                    var indexStx = readBuffer.IndexOf(STX);
                    var indexEtx = readBuffer.IndexOf(ETX);

                    var data = "";
                    if (indexStx < indexEtx)
                    {
                        if (indexEtx + 1 == readBuffer.Length)
                        {
                            data = readBuffer;
                        }
                        else
                        {
                            data = readBuffer.Remove(indexEtx + 1);//.Remove(indexEtx + 1);
                        }
                    }
                    else
                    {
                        readBuffer = readBuffer.Remove(0, indexEtx + 1);
                        indexStx = readBuffer.IndexOf(STX);
                        indexEtx = readBuffer.IndexOf(ETX);
                    }

                    if (!string.IsNullOrEmpty(STX))
                        data = data.Replace(STX, "");
                    if (!string.IsNullOrEmpty(ETX))
                        data = data.Replace(ETX, "");

                    OnDataReceived(data);

                    readBuffer = readBuffer.Remove(0, indexEtx + 1);
                    errorCount = 0;
                }
                if (++errorCount > 50)
                {
                    //MobisRs232PortLogger.Info($"ERROR | COUNT = {errorCount} | ReadBuffer = {readBuffer}");
                    readBuffer = "";
                    errorCount = 0;
                    return;
                }
            }
            catch (Exception ex)
            {
                //MobisRs232PortLogger.Error(ex);
                readBuffer = "";
                errorCount = 0;
            }
        }



        private void OnPortOpened()
        {
            if (serialPort == null)
                return;

            if (isOpen != serialPort.IsOpen)
            {
                isOpen = serialPort.IsOpen;

                PortOpened?.Invoke(this, isOpen);

                //MobisRs232PortLogger.Info($"EVENT | PortOpened | IsOpen = {isOpen} | PortName = {PortName} | BaudRate = {BaudRate} | Parity = {Parity} | DataBits = {DataBits} | StopBits = {StopBits}");
            }
        }

        private void OnDataReceived(string data)
        {
            if (string.IsNullOrEmpty(data))
                return;

            DataReceived?.Invoke(this, data);

            //MobisRs232PortLogger.Info($"EVENT | DataReceived | Data = {data}");
        }
    }
}
