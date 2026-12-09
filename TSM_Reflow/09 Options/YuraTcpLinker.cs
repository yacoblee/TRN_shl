using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using zlib;
using System.Runtime.InteropServices;
using TsmReference;

namespace TSM_Reflow.YURA
{
    public class YuraTcpLinker : IDisposable
    {
        public event TEvent<string, bool, bool, string, int> DataReceived;
        public event TEvent<bool> SocketConnected;

        //private readonly NLogger<YuraTcpLinker> YuraTcpLinkerLogger = NLogger<YuraTcpLinker>.GetLogger("YURA");
        private Socket _activeSocket;
        private Thread _receiveDataThread;
        private System.Timers.Timer _connectTimer;
        private bool _disposed = false;
        private string _ip = "127.0.0.1";
        private int _port = 39822;
        private int _selectCrtd = 99996;
        private int _insertCrtd = 99998;
        public static int _loginCrtd = 00001;
        public static readonly byte PACKET_SELECT = 0x90;
        public static readonly byte PACKET_INSERT = 0x92;
        public static readonly byte PACKET_PROC_SELECT = 0x90;
        public static readonly byte PACKET_PROC_INSERT = 0x92;

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct HEADER
        {
            public int nSize;
            public char CompressFlg;
            public byte PacketID;
            public byte ErrGu;
            public int TrCd;
            public byte BeAf;
            [MarshalAs( UnmanagedType.ByValArray, SizeConst = 4 )]
            public byte[] MsgCd;
            [MarshalAs( UnmanagedType.ByValArray, SizeConst = 80 )]
            public byte[] Msg;
            public int WinID;
            public int Org_Len;
            public byte SQLGu;
            public int NxLen;
            [MarshalAs( UnmanagedType.ByValArray, SizeConst = 15 )]
            public byte[] Filler;
            public int RCnd;
        }

        public YuraTcpLinker(string ip, int port, int selectCrtd, int insertCrtd)
        {
            if(ip != null) _ip = ip;
            if(port > 0) _port = port;
            _selectCrtd = selectCrtd;
            _insertCrtd = insertCrtd;
        }

        public void BeginProcess()
        {
            InitializeConnectTimer();
        }
        public void EndProcess()
        {
            DisposeConnectTimer();
            DisposeDataReceiveThread();
            DisposeActiveSocket();
        }

        private void InitializeActiveSocket()
        {
            try {
                if(_activeSocket == null) {
                    var ipep = new IPEndPoint( IPAddress.Parse( _ip ), _port );
                    _activeSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    _activeSocket.BeginConnect(ipep, new AsyncCallback(ActiveSocket_BeginConnect_AsyncCallback), _activeSocket);
                }
            }
            catch(Exception ex) {
                //YuraTcpLinkerLogger.Error(ex);
                SocketConnected?.Invoke(null, false);
                DisposeActiveSocket();
                InitializeConnectTimer();
            }
        }
        private void DisposeActiveSocket()
        {
            try {
                if(_activeSocket != null) {
                    _activeSocket.Shutdown(SocketShutdown.Both);
                    _activeSocket.Close();
                    _activeSocket.Dispose();
                }
            }
            catch(Exception ex) {

            }
            finally {
                _activeSocket = null;
            }
        }
        public void ActiveSocket_BeginConnect_AsyncCallback(IAsyncResult ar)
        {
            try {
                _activeSocket = (Socket)ar.AsyncState;
                _activeSocket.EndConnect(ar);

                InitializeDataReceiveThread();

                SocketConnected?.Invoke(null, true);
                //YuraTcpLinkerLogger.Info("Connected.");
            }
            catch(Exception ex) {
                //YuraTcpLinkerLogger.Error(ex);
                SocketConnected?.Invoke(null, false);
                DisposeDataReceiveThread();
                DisposeActiveSocket();
                InitializeConnectTimer();
            }
        }

        private void InitializeDataReceiveThread()
        {
            try {
                if(_receiveDataThread == null) {
                    _receiveDataThread = new Thread(new ThreadStart(ReceiveData));
                    _receiveDataThread.IsBackground = true;
                    _receiveDataThread.Start();
                }
            }
            catch(Exception ex) {
                //YuraTcpLinkerLogger.Error(ex);
                SocketConnected?.Invoke(null, false);
                DisposeDataReceiveThread();
                DisposeActiveSocket();
                InitializeConnectTimer();
            }
        }
        private void DisposeDataReceiveThread()
        {
            try {
                if(_receiveDataThread != null && _receiveDataThread.IsAlive) {
                    _receiveDataThread.Abort();
                }
            }
            catch(Exception ex) {

            }
            finally {
                _receiveDataThread = null;
            }
        }

        private void InitializeConnectTimer()
        {
            try {
                if(_connectTimer == null) {
                    _connectTimer = new System.Timers.Timer();
                    _connectTimer.AutoReset = false;
                    _connectTimer.Interval = 2000;
                    _connectTimer.Elapsed += (s, e) => InitializeActiveSocket();
                }
                if(!_connectTimer.Enabled) {
                    _connectTimer.Start();
                }
            }
            catch(Exception ex) {
                //YuraTcpLinkerLogger.Error(ex);

            }
        }
        private void DisposeConnectTimer()
        {
            try {
                if(_connectTimer != null) {
                    _connectTimer.Stop();
                    _connectTimer.Dispose();
                }
            }
            catch(Exception ex) {
            }
            finally {
                _connectTimer = null;
            }
        }

        public void ChangeSettings(string ipAddress, int portNumber, int selectCrtd, int insertCrtd)
        {
            if(_ip != ipAddress || _port != portNumber) {
                DisposeDataReceiveThread();
                DisposeActiveSocket();

                _ip = ipAddress;
                _port = portNumber;

                InitializeConnectTimer();
            }

            _selectCrtd = selectCrtd;
            _insertCrtd = insertCrtd;
        }

        public bool IsConnected()
        {
            return _activeSocket != null && _activeSocket.Connected && _receiveDataThread != null && _receiveDataThread.IsAlive;
        }
        public void SendLogin(string msg)
        {
            if(!string.IsNullOrEmpty(msg)) {
                Send(msg, PACKET_SELECT, _loginCrtd);
            }
        }
        public void SendSelect(string msg)
        {
            if(!string.IsNullOrEmpty(msg)) {
                Send(msg, PACKET_SELECT, _selectCrtd);
            }
        }
        public void SendInsert(string msg)
        {
            if(!string.IsNullOrEmpty(msg)) {
                Send(msg, PACKET_INSERT, _insertCrtd);
            }
        }
        public void SendProcSelect(string msg)
        {
            if(!string.IsNullOrEmpty(msg)) {
                Send(msg, PACKET_PROC_SELECT, PREF.Get().YURA_ProcSelectCode.ToMaxString(5).ToInt());
            }
        }
        public void SendProcInsert(string msg)
        {
            if(!string.IsNullOrEmpty(msg)) {
                Send(msg, PACKET_PROC_INSERT, PREF.Get().YURA_ProcInsertCode.ToMaxString(5).ToInt());
            }
        }

        private void ReceiveData()
        {
            try {
                while(_activeSocket != null && _activeSocket.Connected) {
                    var error = false;
                    var select = false;
                    var trcd = 0;
                    var message = "";
                    var data = this.ParseReceivedData( ref select, ref error, ref message, ref trcd );
                    if(data != null) {
                        if(trcd == PREF.Get().YURA_ProcSelectCode.ToInt()) {
                            var dst = new byte[4];
                            Array.Copy(data, 0, dst, 0, 4);
                            var data1 = Encoding.Default.GetString(dst);

                            Array.Clear(dst, 0, 4);
                            Array.Copy(data, 4, dst, 0, 4);
                            var data2 = BitConverter.ToInt32(dst, 0);

                            dst = new byte[1];
                            Array.Copy(data, 8, dst, 0, 1);
                            var data3 = Encoding.Default.GetString(dst);

                            DataReceived?.Invoke(null, $"{data1};{data2};{data3}", error, select, message, trcd);
                            //_Logger.Info($"[RCV] {data1};{data2};{data3}");
                        }
                        else {
                            var msg = Encoding.Default.GetString( data );
                            //_Logger.Info($"[RCV] {msg}");
                            DataReceived?.Invoke(null, msg.Trim(), error, select, message, trcd);
                        }
                    }
                    else {
                        SocketConnected?.Invoke(null, false);
                        break;
                    }
                }
            }
            catch(ThreadAbortException ex) {
                //YuraTcpLinkerLogger.Error(ex);
            }
            catch(Exception ex1) {
                //YuraTcpLinkerLogger.Error(ex1);
            }
        }
        private byte[] ParseReceivedData(ref bool select, ref bool error, ref string message, ref int trcd)
        {
            try {
                var h = new HEADER();
                var buffer = new byte[Marshal.SizeOf( h )];
                var offset = 0;
                var size = buffer.Length;
                var rcvLength = 0;
                while(offset < buffer.Length) {
                    rcvLength = this._activeSocket.Receive(buffer, offset, size, SocketFlags.None);
                    if(rcvLength == 0) {
                        break;
                    }
                    offset += rcvLength;
                    size -= rcvLength;
                }

                h = (HEADER)ByteToStructure(buffer, typeof(HEADER));

                error = h.ErrGu == 49; // '1'
                trcd = h.TrCd;
                select = h.PacketID == PACKET_SELECT;

                if(h.Msg != null) {
                    message = Encoding.Default.GetString(h.Msg);
                }
                if(h.nSize > 0) {
                    if(h.nSize - Marshal.SizeOf(h) + 4 > 0) {
                        buffer = null;
                        buffer = new byte[h.nSize - Marshal.SizeOf(h) + 4];
                        this._activeSocket.Receive(buffer, 0, buffer.Length, SocketFlags.None);
                        if(h.CompressFlg == (char)0x80) {
                            //YuraTcpLinkerLogger.Info($"CompressFlag was 0x80");
                            byte[] rows1;
                            DecompressData(buffer, out rows1);
                            return rows1;
                        }
                        return buffer;
                    }
                    byte[] ret = new byte[1];
                    ret[0] = 32;
                    return ret;
                }
                return null;
            }
            catch(Exception ex) {
                //YuraTcpLinkerLogger.Error(ex);
                return null;
            }
        }
        private void Send(string msg, byte packetType, int TrCd)
        {
            try {
                if(_activeSocket.Connected) {
                    var data = Encoding.Default.GetBytes( msg );
                    SendData(data, packetType, TrCd);
                    //_Logger.Info("[SND] {0}", msg);
                }
                else {
                    //YuraTcpLinkerLogger.Info("Send Data Error");
                }
            }
            catch(Exception ex) {
                //YuraTcpLinkerLogger.Error(ex);
            }
        }
        private void SendData(byte[] data, byte packetID, int TrCd)
        {
            try {
                byte[] rows1;
                if(PREF.Get().YURA_UseCompress) {
                    CompressData(data, out rows1);
                }
                else {
                    rows1 = data;
                }

                HEADER h = new HEADER();

                h.nSize = rows1.Length + Marshal.SizeOf(h) - 4;
                h.CompressFlg = PREF.Get().YURA_UseCompress ? (char)0x80 : ' ';
                h.PacketID = packetID;
                h.ErrGu = 0x00;
                h.Org_Len = data.Length;
                h.SQLGu = 0x05;
                h.WinID = 4008632;
                h.TrCd = TrCd;

                byte[] buffer = StructureToByte( h );

                this._activeSocket.Send(buffer, 0, buffer.Length, SocketFlags.None);
                this._activeSocket.Send(rows1, 0, rows1.Length, SocketFlags.None);
            }
            catch(Exception ex) {
                Console.WriteLine("SendData : " + ex);
                //this.wnd.Add_MSG(ex.Message);
            }
        }

        public static void CompressData(byte[] inData, out byte[] outData)
        {
            using(MemoryStream outMemoryStream = new MemoryStream())
            using(ZOutputStream outZStream = new ZOutputStream(outMemoryStream, zlibConst.Z_DEFAULT_COMPRESSION))
            using(Stream inMemoryStream = new MemoryStream(inData)) {
                CopyStream(inMemoryStream, outZStream);
                outZStream.finish();
                outData = outMemoryStream.ToArray();
            }
        }
        public static void DecompressData(byte[] inData, out byte[] outData)
        {
            using(MemoryStream outMemoryStream = new MemoryStream())
            using(ZOutputStream outZStream = new ZOutputStream(outMemoryStream))
            using(Stream inMemoryStream = new MemoryStream(inData)) {
                CopyStream(inMemoryStream, outZStream);
                outZStream.finish();
                outData = outMemoryStream.ToArray();
            }
        }
        public static void CopyStream(System.IO.Stream input, System.IO.Stream output)
        {
            byte[] buffer = new byte[2000];
            int len;
            while((len = input.Read(buffer, 0, 2000)) > 0) {
                output.Write(buffer, 0, len);
            }
            output.Flush();
        }
        public static object ByteToStructure(byte[] data, Type type)
        {
            IntPtr buff = Marshal.AllocHGlobal( data.Length ); // 배열의 크기만큼 비관리 메모리 영역에 메모리를 할당한다.
            Marshal.Copy(data, 0, buff, data.Length); // 배열에 저장된 데이터를 위에서 할당한 메모리 영역에 복사한다.
            object obj = Marshal.PtrToStructure( buff, type ); // 복사된 데이터를 구조체 객체로 변환한다.
            Marshal.FreeHGlobal(buff); // 비관리 메모리 영역에 할당했던 메모리를 해제함
            if(Marshal.SizeOf(obj) != data.Length) {// (((PACKET_DATA)obj).TotalBytes != data.Length) // 구조체와 원래의 데이터의 크기 비교
                return null; // 크기가 다르면 null 리턴
            }
            return obj; // 구조체 리턴
        }
        public static byte[] StructureToByte(object obj)
        {
            int datasize = Marshal.SizeOf( obj );//((PACKET_DATA)obj).TotalBytes; // 구조체에 할당된 메모리의 크기를 구한다.
            IntPtr buff = Marshal.AllocHGlobal( datasize ); // 비관리 메모리 영역에 구조체 크기만큼의 메모리를 할당한다.
            Marshal.StructureToPtr(obj, buff, false); // 할당된 구조체 객체의 주소를 구한다.
            byte[] data = new byte[datasize]; // 구조체가 복사될 배열
            Marshal.Copy(buff, data, 0, datasize); // 구조체 객체를 배열에 복사
            Marshal.FreeHGlobal(buff); // 비관리 메모리 영역에 할당했던 메모리를 해제함
            return data; // 배열을 리턴
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected void Dispose(bool disposing)
        {
            if(_disposed)
                return;

            if(disposing) {
                DisposeConnectTimer();
                DisposeDataReceiveThread();
                DisposeActiveSocket();

                TEVENT.Unsubscribe(ref SocketConnected);
                TEVENT.Unsubscribe(ref DataReceived);
            }

            _disposed = true;
        }
    }
}
