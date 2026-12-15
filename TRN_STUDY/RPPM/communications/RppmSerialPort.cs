using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using TsmReference;
using System.Timers;

namespace RPPM
{
    public partial class RppmSerialPort : SerialPort
    {
        //private readonly NLogger5 log = new NLogger5("RPPM_RppmSerialPort");

        private Timer TimeoutTimer;
        private Timer DataRequestTimer;

        private Queue<byte> InBuffer = new Queue<byte>();

        //rs485 -> 38400, 8, 1, none
        public const byte SLAVE_ID = 1;
        public const byte FUNCTION_READ = 4; // Read Input Registers
        public const byte FUNCTION_WRITE = 16; // Write Multiple Registers

        public const ushort START_ADDRESS = 30;

        private int _n2SensorNo = 1;
        private int _n2DataReadDelayTime = 1;// offset * 5;
        private int _n2DataReadTime = 1;// 0ffset * 10;
        private int _n2DataReadEndTime = 1;// 0ffset * 10;
        private int _autoRotation = 0;

        public delegate void ChangeAddressHandler(int address, string data);
        public event ChangeAddressHandler Receive;

        public delegate void CommunicationHandler(bool error);
        public event CommunicationHandler Timeout;
        private bool _timeout = true;
        private void OnTimeout(bool timeout)
        {
            if (_timeout != timeout)
            {
                _timeout = timeout;
                Timeout?.Invoke(timeout);
            }
        }

        private int wantedLengths = -1;
        private short[] Func4Values = null;

        private bool _settingChanged = true;

        // =====

        public RppmSerialPort()
        {
            UseDebugLog(PREF.Get().UseDebugLog);

            Debugs.Get.RPPM?.Info("<CREATE>");

            TimeoutTimer = new Timer(3000);
            TimeoutTimer.AutoReset = false;
            TimeoutTimer.Elapsed += TimeoutTimer_Elapsed;

            DataRequestTimer = new Timer(1000);
            DataRequestTimer.AutoReset = false;
            DataRequestTimer.Elapsed += DataRequestTimer_Elapsed;

            BaudRate = 38400;
            DataBits = 8;
            StopBits = StopBits.One;
            Parity = Parity.None;
            DataReceived += This_DataReceived;
        }

        public void UseDebugLog(bool use)
        {
            Debugs.Get.RPPM.Enabled = use;
        }

        public void Stop()
        {
            try
            {
                DataRequestTimer?.Stop();
                TimeoutTimer?.Stop();

                if (IsOpen)
                {
                    InBuffer?.Clear();
                    DiscardInBuffer();
                    DiscardOutBuffer();
                    System.Threading.Tasks.Task.Factory.StartNew(() => Close())?.Wait();
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.RPPM?.Error(ex);
            }
        }

        private void TimeoutTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            // notify timeout event
            Debugs.Get.RPPM?.Info("<TIMEOUT>");
            OnTimeout(true);

            // restart com port
            Debugs.Get.RPPM?.Info("<RESTART>");
            // close port in new thread to avoid hang
            new System.Threading.Thread(() => ClosePort()).Start();
        }

        private void DataRequestTimer_Elapsed(object sender, EventArgs e)
        {
            if (!IsOpen)
            {
                Connection();
            }
            if (IsOpen)
            {
                if (_settingChanged)
                {
                    InBuffer?.Clear();
                    DiscardInBuffer();
                    DiscardOutBuffer();
                    SendFunc16_WriteMultipleRegisters();
                    _settingChanged = false;
                }
                else
                {
                    SendFunc4_ReadInputRegisters();
                }

                TimeoutTimer?.Start();
            }
            else
            {
                OnTimeout(true);
                DataRequestTimer?.Start();
            }
        }

        private void ClosePort(string port = "")
        {
            try
            {
                if (IsOpen)
                {
                    InBuffer?.Clear();
                    DiscardInBuffer();
                    DiscardOutBuffer();
                    System.Threading.Tasks.Task.Factory.StartNew(() => Close())?.Wait();
                }

                if (!string.IsNullOrEmpty(port) && PortName != port)
                {
                    PortName = port;
                }
                _settingChanged = true;
                DataRequestTimer?.Start();
            }
            catch (Exception ex)
            {
                Debugs.Get.RPPM?.Error(ex);
            }
        }

        public void ChangeSettings(string port, int n2No, int n2ReadDelay, int n2Read, int n2ReadEndTime, int autorot)
        {
            try
            {
                Debugs.Get.RPPM?.Info("<START>");

                DataRequestTimer?.Stop();
                TimeoutTimer?.Stop();

                _n2SensorNo = n2No;
                _n2DataReadDelayTime = n2ReadDelay;
                _n2DataReadTime = n2Read;
                _n2DataReadEndTime = n2ReadEndTime;
                _autoRotation = autorot;

                // close port in new thread to avoid hang
                new System.Threading.Thread(() => ClosePort(port)).Start();
            }
            catch (Exception ex)
            {
                Debugs.Get.RPPM?.Error(ex);
            }
        }

        private bool Connection()
        {
            try
            {
                Open();
            }
            catch
            {
                return false;
            }
            return true;
        }

        private void GetCRC(byte[] message, ref byte[] CRC)
        {
            //Function expects a modbus message of any length as well as a 2 byte CRC array in which to 
            //return the CRC values:

            ushort CRCFull = 0xFFFF;
            byte CRCHigh = 0xFF, CRCLow = 0xFF;
            char CRCLSB;

            for (int i = 0; i < (message.Length) - 2; i++)
            {
                CRCFull = (ushort)(CRCFull ^ message[i]);

                for (int j = 0; j < 8; j++)
                {
                    CRCLSB = (char)(CRCFull & 0x0001);
                    CRCFull = (ushort)((CRCFull >> 1) & 0x7FFF);

                    if (CRCLSB == 1)
                        CRCFull = (ushort)(CRCFull ^ 0xA001);
                }
            }
            CRC[1] = CRCHigh = (byte)((CRCFull >> 8) & 0xFF);
            CRC[0] = CRCLow = (byte)(CRCFull & 0xFF);
        }

        private void BuildMessage(byte address, byte type, ushort start, ushort registers, ref byte[] message)
        {
            //Array to receive CRC bytes:
            byte[] CRC = new byte[2];

            message[0] = address;
            message[1] = type;
            message[2] = (byte)(start >> 8);
            message[3] = (byte)start;
            message[4] = (byte)(registers >> 8);
            message[5] = (byte)registers;

            GetCRC(message, ref CRC);
            message[message.Length - 2] = CRC[0];
            message[message.Length - 1] = CRC[1];
        }

        private void BuildMessage1(ref byte[] message)
        {
            //Array to receive CRC bytes:
            byte[] CRC = new byte[2];

            GetCRC(message, ref CRC);
            message[message.Length - 2] = CRC[0];
            message[message.Length - 1] = CRC[1];
        }

        private bool CheckResponse(byte[] response)
        {
            //Perform a basic CRC check:
            byte[] CRC = new byte[2];
            GetCRC(response, ref CRC);
            if (CRC[0] == response[response.Length - 2] && CRC[1] == response[response.Length - 1])
                return true;
            else
                return false;
        }

        private void GetResponse(ref byte[] response)
        {
            for (int i = 0; i < response.Length; i++)
            {
                response[i] = (byte)(ReadByte());
                //Console.Write("0x{0:X} ", response[i]);
            }
            //Console.WriteLine("");
        }

        public bool SendFunc16_WriteMultipleRegisters()
        {
            if (IsOpen)
            {
                short[] values = new short[5];
                values[0] = (short)_n2SensorNo;
                values[1] = (short)(_n2DataReadDelayTime * 10);
                values[2] = (short)(_n2DataReadTime * 10);
                values[3] = (short)(_n2DataReadEndTime * 10);
                values[4] = (short)_autoRotation;

                byte[] message = new byte[9 + 2 * values.Length];
                wantedLengths = 8;
                Func4Values = null;
                message[6] = (byte)(values.Length * 2);
                for (int i = 0; i < values.Length; i++)
                {
                    message[7 + 2 * i] = (byte)(values[i] >> 8);
                    message[8 + 2 * i] = (byte)(values[i]);
                }
                BuildMessage(SLAVE_ID, FUNCTION_WRITE, START_ADDRESS, (ushort)values.Length, ref message);

                try
                {
                    Write(message, 0, message.Length);
                    Debugs.Get.RPPM?.Info($"[Change Settings] {message.Select(x => $"{x.ToHex()} ").Aggregate((x, y) => x + y)}");
                }
                catch (Exception err)
                {
                    Debugs.Get.RPPM?.Error(err);
                    return false;
                }
                return true;

            }
            return false;
        }

        public bool SendFunc4_ReadInputRegisters()
        {
            if (IsOpen)
            {
                short[] values = new short[_n2SensorNo + 1];

                byte[] message = new byte[8];
                wantedLengths = 5 + 2 * values.Length;
                BuildMessage(SLAVE_ID, (byte)4, (ushort)1, (ushort)values.Length, ref message);
                try
                {
                    Func4Values = values;
                    Write(message, 0, message.Length);
                    Debugs.Get.RPPM?.Info($"[S] {message.Select(x => $"{x.ToHex()} ").Aggregate((x, y) => x + y)}");
                }
                catch (Exception err)
                {
                    Debugs.Get.RPPM?.Error(err);
                    return false;
                }
                return true;
            }
            else
            {
                Debugs.Get.RPPM?.Info("Serial port not open");
                return false;
            }
        }


        private void This_DataReceived(object sender, EventArgs e)
        {
            if (wantedLengths > 0)
            {
                try
                {
                    // timeout condition released
                    TimeoutTimer?.Stop();
                    OnTimeout(false);

                    var readByteLength = BytesToRead;
                    for (int i = 0; i < readByteLength; i++)
                    {
                        InBuffer.Enqueue((byte)ReadByte());
                    }
                    if (InBuffer?.Count > 0)
                    {
                        //log?.Info($"[R1] wantedLengths={wantedLengths} {InBuffer.Select(x => x.ToHex() + " ").Aggregate((x, y) => x + y)}");
                    }

                    if (InBuffer.Count >= wantedLengths)
                    {
                        var response = new byte[wantedLengths];
                        for (int i = 0; i < wantedLengths; i++)
                        {
                            response[i] = InBuffer.Dequeue();
                        }
                        InBuffer?.Clear();
                        //log?.Info($"[R2] {response.Select(x => x.ToHex() + ",").Aggregate((x, y) => x + y)}");

                        if (CheckResponse(response))
                        {
                            if (Func4Values != null)
                            {
                                for (int i = 0; i < (response.Length - 5) / 2; i++)
                                {
                                    Func4Values[i] = response[2 * i + 3];
                                    Func4Values[i] <<= 8;
                                    Func4Values[i] += response[2 * i + 4];
                                }

                                var ppms = "";
                                for (int i = 1; i < Func4Values.Length; i++)
                                {
                                    var ppm = ToHex(Func4Values[i]);
                                    ppms += $"{ppm},";
                                }
                                if (ppms.EndsWith(","))
                                {
                                    ppms = ppms.Remove(ppms.Length - 1);
                                }

                                var addr = Convert.ToInt32(Func4Values[0]);
                                Receive?.Invoke(addr, ppms);
                                Debugs.Get.RPPM?.Info($"[R3] Address = {addr}, PPMs = {ppms}");
                            }
                        }
                        else
                        {
                            InBuffer?.Clear();
                            DiscardInBuffer();
                            DiscardOutBuffer();
                        }
                    }
                }
                catch (Exception ex)
                {
                    InBuffer?.Clear();
                    DiscardInBuffer();
                    DiscardOutBuffer();
                    Debugs.Get.RPPM?.Error(ex);
                }
                finally
                {
                    DataRequestTimer?.Start();
                }
            }
        }

        private string ToHex(short dec)
        {
            return $"{dec:X4}".PadLeft(4, '0').Substring(0, 4);
        }
    }
}