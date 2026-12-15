using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace DktSecsGem.SelfTest.Wire
{
    internal sealed class HsmsFrame
    {
        public ushort SessionId;
        public byte StreamByte;
        public byte Function;
        public byte PType;
        public byte SType;
        public uint SystemBytes;
        public byte[] Body;
        public int Stream { get { return StreamByte & 0x7F; } }
        public bool WBit { get { return (StreamByte & 0x80) != 0; } }
    }

    internal sealed class LocalHsmsHost : IDisposable
    {
        private readonly List<string> _log;
        private readonly List<SecsItem> _pendingEventReports = new List<SecsItem>();
        private TcpClient _client;
        private NetworkStream _stream;
        private uint _systemBytes = 0x44550000;

        public LocalHsmsHost(List<string> log) { _log = log; }

        public void ConnectAndEstablish(string ip, int port, TimeSpan timeout)
        {
            ConnectAndEstablish(ip, port, timeout, null);
        }

        public void ConnectAndEstablish(
            string ip,
            int port,
            TimeSpan timeout,
            string expectedSoftwareRevision)
        {
            var deadline = DateTime.UtcNow + timeout;
            Exception lastError = null;
            while (DateTime.UtcNow < deadline)
            {
                try
                {
                    _client = new TcpClient();
                    _client.Connect(ip, port);
                    _client.ReceiveTimeout = 1000;
                    _client.SendTimeout = 1000;
                    _stream = _client.GetStream();
                    break;
                }
                catch (Exception ex)
                {
                    lastError = ex;
                    if (_client != null) _client.Close();
                    Thread.Sleep(100);
                }
            }
            if (_stream == null) throw new InvalidOperationException("HSMS TCP connect failed.", lastError);
            _log.Add("PASS TCP connected to equipment " + ip + ":" + port);

            var selectSystem = NextSystemBytes();
            SendControl(1, selectSystem);
            var selectReply = ReadNextMeaningful(deadline);
            if (selectReply.SType != 2 || selectReply.SystemBytes != selectSystem)
                throw new InvalidOperationException("Expected Select.rsp, received SType=" + selectReply.SType);
            _log.Add("PASS HSMS Select.req/Select.rsp");

            var establishSystem = NextSystemBytes();
            SendData(0, 1, 13, true, establishSystem, EncodeList());
            while (DateTime.UtcNow < deadline)
            {
                var frame = ReadNextMeaningful(deadline);
                if (frame.SType != 0) continue;
                if (frame.Stream == 1 && frame.Function == 14 && frame.SystemBytes == establishSystem)
                {
                    ValidateBinaryAcknowledge(frame, "S1F14 COMMACK", true);
                    ValidateSoftwareRevision(frame, expectedSoftwareRevision);
                    _log.Add("PASS SECS/GEM S1F13/S1F14 communication establish (COMMACK=0)");
                    return;
                }
                HandleEquipmentPrimary(frame);
            }
            throw new TimeoutException("S1F14 was not received.");
        }

        public SecsItem WaitForPeriodicS6F11(TimeSpan timeout)
        {
            return WaitForS6F11(1100, timeout);
        }

        public SecsItem RequestControlState(bool online, int expectedCeid, TimeSpan timeout)
        {
            if (HasPendingEventReport(expectedCeid))
                throw new InvalidOperationException("A stale CEID " + expectedCeid + " was pending before the control-state request.");

            var deadline = DateTime.UtcNow + timeout;
            var primaryFunction = online ? 17 : 15;
            var secondaryFunction = primaryFunction + 1;
            var systemBytes = NextSystemBytes();
            var responseReceived = false;
            SendData(0, 1, primaryFunction, true, systemBytes, new byte[0]);

            while (DateTime.UtcNow < deadline)
            {
                var frame = ReadNextMeaningful(deadline);
                if (frame.SType != 0) continue;
                if (frame.Stream == 1 && frame.Function == secondaryFunction && frame.SystemBytes == systemBytes)
                {
                    ValidateBinaryAcknowledge(frame, "S1F" + secondaryFunction + (online ? " ONLACK" : " OFLACK"), false);
                    _log.Add("PASS Host S1F" + primaryFunction + " / equipment S1F" + secondaryFunction + " control-state exchange (ACK=0)");
                    responseReceived = true;
                    continue;
                }
                if (frame.Stream == 6 && frame.Function == 11)
                {
                    var item = AcknowledgeEventReport(frame);
                    var ceid = GetCeid(item);
                    if (ceid == expectedCeid)
                    {
                        if (!responseReceived)
                            throw new InvalidOperationException("CEID " + expectedCeid + " arrived before S1F" + secondaryFunction + ".");
                        return item;
                    }
                    _pendingEventReports.Add(item);
                    continue;
                }
                HandleEquipmentPrimary(frame);
            }
            throw new TimeoutException("S1F" + secondaryFunction + " and CEID " + expectedCeid + " were not both received in order.");
        }

        public void RequestControlStateReplyOnly(bool online, TimeSpan timeout)
        {
            var deadline = DateTime.UtcNow + timeout;
            var primaryFunction = online ? 17 : 15;
            var secondaryFunction = primaryFunction + 1;
            var systemBytes = NextSystemBytes();
            SendData(0, 1, primaryFunction, true, systemBytes, new byte[0]);

            while (DateTime.UtcNow < deadline)
            {
                var frame = ReadNextMeaningful(deadline);
                if (frame.SType != 0) continue;
                if (frame.Stream == 1 && frame.Function == secondaryFunction && frame.SystemBytes == systemBytes)
                {
                    var name = "S1F" + secondaryFunction + (online ? " ONLACK" : " OFLACK");
                    var acknowledge = ReadBinaryAcknowledge(frame, name, false);
                    if (acknowledge != 0 && (!online || acknowledge != 2))
                        throw new InvalidOperationException(name + " rejected the request with value " + acknowledge + ".");
                    _log.Add("PASS Host S1F" + primaryFunction + " / equipment S1F" + secondaryFunction +
                             " reply-only precondition (ACK=" + acknowledge + ")");
                    return;
                }
                if (frame.Stream == 6 && frame.Function == 11)
                {
                    _pendingEventReports.Add(AcknowledgeEventReport(frame));
                    continue;
                }
                HandleEquipmentPrimary(frame);
            }
            throw new TimeoutException("S1F" + secondaryFunction + " reply was not received.");
        }

        public SecsItem RequestControlStateAndWithholdS6F12(
            bool online,
            int expectedCeid,
            TimeSpan timeout)
        {
            var deadline = DateTime.UtcNow + timeout;
            var primaryFunction = online ? 17 : 15;
            var secondaryFunction = primaryFunction + 1;
            var systemBytes = NextSystemBytes();
            var responseReceived = false;
            SecsItem eventReport = null;
            SendData(0, 1, primaryFunction, true, systemBytes, new byte[0]);

            while (DateTime.UtcNow < deadline)
            {
                HsmsFrame frame;
                try
                {
                    frame = ReadNextMeaningful(deadline);
                }
                catch (TimeoutException)
                {
                    if (!responseReceived)
                        throw;
                    _log.Add("PASS Host received S1F" + secondaryFunction +
                        " and no CEID " + expectedCeid + " S6F11 was available to acknowledge");
                    return null;
                }
                if (frame.SType != 0) continue;
                if (frame.Stream == 1 && frame.Function == secondaryFunction &&
                    frame.SystemBytes == systemBytes)
                {
                    var name = "S1F" + secondaryFunction + (online ? " ONLACK" : " OFLACK");
                    var acknowledge = ReadBinaryAcknowledge(frame, name, false);
                    if (acknowledge != 0 && (!online || acknowledge != 2))
                        throw new InvalidOperationException(
                            name + " rejected the request with value " + acknowledge + ".");
                    responseReceived = true;
                }
                else if (frame.Stream == 6 && frame.Function == 11)
                {
                    var item = SecsItem.Parse(frame.Body);
                    if (GetCeid(item) == expectedCeid)
                        eventReport = item;
                    else
                        _pendingEventReports.Add(AcknowledgeEventReport(frame));
                }
                else
                {
                    HandleEquipmentPrimary(frame);
                }

                if (responseReceived && eventReport != null)
                {
                    _log.Add("PASS Host withheld S6F12 for CEID " + expectedCeid);
                    return eventReport;
                }
            }

            if (responseReceived)
            {
                _log.Add("PASS Host received S1F" + secondaryFunction +
                    " and no CEID " + expectedCeid + " S6F11 was available to acknowledge");
                return null;
            }
            throw new TimeoutException(
                "S1F" + secondaryFunction + " and unacknowledged CEID " +
                expectedCeid + " were not both received.");
        }

        public SecsItem WaitForS6F11(int expectedCeid, TimeSpan timeout)
        {
            return WaitForS6F11(expectedCeid, timeout, null);
        }

        public SecsItem WaitForS6F11(
            int expectedCeid,
            TimeSpan timeout,
            Action beforeExpectedAcknowledge)
        {
            var deadline = DateTime.UtcNow + timeout;
            while (DateTime.UtcNow < deadline)
            {
                var pending = TakePendingEventReport(expectedCeid);
                if (pending != null) return pending;

                var frame = ReadNextMeaningful(deadline);
                if (frame.SType != 0) continue;
                if (frame.Stream == 6 && frame.Function == 11)
                {
                    var item = AcknowledgeEventReport(
                        frame,
                        delegate(SecsItem report)
                        {
                            if (beforeExpectedAcknowledge != null &&
                                GetCeid(report) == expectedCeid)
                                beforeExpectedAcknowledge();
                        });
                    var ceid = GetCeid(item);
                    if (ceid == expectedCeid) return item;
                    _pendingEventReports.Add(item);
                    continue;
                }
                HandleEquipmentPrimary(frame);
            }
            throw new TimeoutException("CEID " + expectedCeid + " S6F11 was not received.");
        }

        public int DiscardPendingEventReports(int ceid)
        {
            var removed = 0;
            for (var index = _pendingEventReports.Count - 1; index >= 0; index--)
            {
                if (GetCeid(_pendingEventReports[index]) != ceid) continue;
                _pendingEventReports.RemoveAt(index);
                removed++;
            }
            if (removed > 0)
                _log.Add("PASS discarded " + removed + " preconditioning CEID " + ceid + " event(s)");
            return removed;
        }

        public string WaitForEquipmentStop(TimeSpan timeout)
        {
            if (timeout <= TimeSpan.Zero)
                throw new ArgumentOutOfRangeException("timeout");

            var deadline = DateTime.UtcNow + timeout;
            while (DateTime.UtcNow < deadline)
            {
                HsmsFrame frame;
                try
                {
                    frame = ReadFrame();
                }
                catch (EndOfStreamException)
                {
                    _log.Add("PASS equipment Stop closed the HSMS socket (EOF)");
                    return "EOF";
                }
                catch (IOException)
                {
                    continue;
                }
                catch (ObjectDisposedException)
                {
                    _log.Add("PASS equipment Stop closed the HSMS socket");
                    return "Closed";
                }

                if (frame.SType == 9)
                {
                    _log.Add("PASS equipment Stop sent HSMS Separate.req");
                    return "Separate.req";
                }
                if (frame.SType == 5)
                {
                    SendControl(6, frame.SystemBytes);
                    _log.Add("PASS HSMS Linktest response while waiting for equipment Stop");
                    continue;
                }
                if (frame.SType != 0)
                    continue;
                if (frame.Stream == 6 && frame.Function == 11)
                {
                    AcknowledgeEventReport(frame);
                    continue;
                }
                HandleEquipmentPrimary(frame);
            }

            CloseTransport();
            throw new TimeoutException("Equipment Stop did not send Separate.req or close the HSMS socket.");
        }

        private HsmsFrame ReadNextMeaningful(DateTime deadline)
        {
            while (DateTime.UtcNow < deadline)
            {
                HsmsFrame frame;
                try { frame = ReadFrame(); }
                catch (IOException) { continue; }
                if (frame.SType == 5)
                {
                    SendControl(6, frame.SystemBytes);
                    _log.Add("PASS HSMS Linktest response");
                    continue;
                }
                return frame;
            }
            throw new TimeoutException("Timed out waiting for HSMS frame.");
        }

        private void HandleEquipmentPrimary(HsmsFrame frame)
        {
            if (!frame.WBit) return;
            if (frame.Stream == 1 && frame.Function == 13)
            {
                var body = EncodeList(EncodeBinary(0), EncodeList(EncodeAscii("LOCAL_HOST"), EncodeAscii("1.0")));
                SendData(frame.SessionId, 1, 14, false, frame.SystemBytes, body);
                return;
            }
            if (frame.Stream == 1 && frame.Function == 1)
            {
                SendData(frame.SessionId, 1, 2, false, frame.SystemBytes, EncodeList(EncodeAscii("LOCAL_HOST"), EncodeAscii("1.0")));
                return;
            }
            if (frame.Stream == 6 && frame.Function == 11)
            {
                _pendingEventReports.Add(AcknowledgeEventReport(frame));
            }
        }

        private SecsItem AcknowledgeEventReport(HsmsFrame frame)
        {
            return AcknowledgeEventReport(frame, null);
        }

        private SecsItem AcknowledgeEventReport(
            HsmsFrame frame,
            Action<SecsItem> beforeAcknowledge)
        {
            var item = SecsItem.Parse(frame.Body);
            if (beforeAcknowledge != null)
                beforeAcknowledge(item);
            SendData(frame.SessionId, 6, 12, false, frame.SystemBytes, EncodeBinary(0));
            _log.Add("PASS S6F11 received and S6F12 ACKC6=0 returned (CEID=" + GetCeid(item) + ")");
            return item;
        }

        private static void ValidateBinaryAcknowledge(HsmsFrame frame, string name, bool firstListItem)
        {
            var acknowledge = ReadBinaryAcknowledge(frame, name, firstListItem);
            if (acknowledge != 0)
                throw new InvalidOperationException(name + " rejected the request with value " + acknowledge + ".");
        }

        private void ValidateSoftwareRevision(HsmsFrame frame, string expectedSoftwareRevision)
        {
            if (string.IsNullOrWhiteSpace(expectedSoftwareRevision)) return;

            var root = SecsItem.Parse(frame.Body);
            if (!root.IsList || root.Children.Count < 2 ||
                !root.Children[1].IsList || root.Children[1].Children.Count < 2)
                throw new InvalidOperationException("S1F14 MDLN/SOFTREV identity is missing.");

            var modelName = root.Children[1].Children[0].Value as string;
            var softwareRevision = root.Children[1].Children[1].Value as string;
            if (!string.Equals(softwareRevision, expectedSoftwareRevision, StringComparison.Ordinal))
                throw new InvalidOperationException(
                    "S1F14 SOFTREV mismatch. Expected " + expectedSoftwareRevision +
                    ", received " + (softwareRevision ?? "<null>") + ".");

            _log.Add("PASS target identity MDLN=" + (modelName ?? "<null>") +
                     ", SOFTREV=" + softwareRevision);
        }

        private static byte ReadBinaryAcknowledge(HsmsFrame frame, string name, bool firstListItem)
        {
            var item = SecsItem.Parse(frame.Body);
            if (firstListItem)
            {
                if (!item.IsList || item.Children.Count < 1)
                    throw new InvalidOperationException(name + " response must be a non-empty list.");
                item = item.Children[0];
            }
            var bytes = item.Value as byte[];
            if (bytes == null || bytes.Length != 1)
                throw new InvalidOperationException(name + " must be B[1].");
            return bytes[0];
        }

        private SecsItem TakePendingEventReport(int expectedCeid)
        {
            for (var index = 0; index < _pendingEventReports.Count; index++)
            {
                if (GetCeid(_pendingEventReports[index]) != expectedCeid) continue;
                var item = _pendingEventReports[index];
                _pendingEventReports.RemoveAt(index);
                return item;
            }
            return null;
        }

        private bool HasPendingEventReport(int expectedCeid)
        {
            return _pendingEventReports.Any(item => GetCeid(item) == expectedCeid);
        }

        private static int GetCeid(SecsItem root)
        {
            if (!root.IsList || root.Children.Count < 2) throw new InvalidOperationException("S6F11 root is not L[3].");
            return checked((int)root.Children[1].AsInt64());
        }

        private HsmsFrame ReadFrame()
        {
            var lengthBytes = ReadExact(4);
            var length = (int)ReadUInt32(lengthBytes, 0);
            if (length < 10 || length > 16 * 1024 * 1024) throw new InvalidOperationException("Invalid HSMS frame length " + length);
            var bytes = ReadExact(length);
            var body = new byte[length - 10];
            if (body.Length > 0) Buffer.BlockCopy(bytes, 10, body, 0, body.Length);
            return new HsmsFrame
            {
                SessionId = (ushort)((bytes[0] << 8) | bytes[1]), StreamByte = bytes[2], Function = bytes[3],
                PType = bytes[4], SType = bytes[5], SystemBytes = ReadUInt32(bytes, 6), Body = body
            };
        }

        private void SendControl(byte sType, uint systemBytes)
        {
            SendFrame(new HsmsFrame { SessionId = 0xFFFF, PType = 0, SType = sType, SystemBytes = systemBytes, Body = new byte[0] });
        }

        private void SendData(ushort sessionId, int stream, int function, bool wBit, uint systemBytes, byte[] body)
        {
            SendFrame(new HsmsFrame { SessionId = sessionId, StreamByte = (byte)(stream | (wBit ? 0x80 : 0)), Function = (byte)function, PType = 0, SType = 0, SystemBytes = systemBytes, Body = body ?? new byte[0] });
        }

        private void SendFrame(HsmsFrame frame)
        {
            var length = 10 + frame.Body.Length;
            var bytes = new byte[4 + length];
            WriteUInt32(bytes, 0, (uint)length);
            bytes[4] = (byte)(frame.SessionId >> 8); bytes[5] = (byte)frame.SessionId;
            bytes[6] = frame.StreamByte; bytes[7] = frame.Function; bytes[8] = frame.PType; bytes[9] = frame.SType;
            WriteUInt32(bytes, 10, frame.SystemBytes);
            if (frame.Body.Length > 0) Buffer.BlockCopy(frame.Body, 0, bytes, 14, frame.Body.Length);
            _stream.Write(bytes, 0, bytes.Length);
            _stream.Flush();
        }

        private byte[] ReadExact(int length)
        {
            var bytes = new byte[length];
            var offset = 0;
            while (offset < length)
            {
                var read = _stream.Read(bytes, offset, length - offset);
                if (read <= 0) throw new EndOfStreamException("HSMS socket closed.");
                offset += read;
            }
            return bytes;
        }

        private uint NextSystemBytes() { return ++_systemBytes; }

        private static byte[] EncodeList(params byte[][] children)
        {
            var result = new List<byte> { 0x01, checked((byte)children.Length) };
            foreach (var child in children) result.AddRange(child);
            return result.ToArray();
        }

        private static byte[] EncodeAscii(string value)
        {
            var data = Encoding.ASCII.GetBytes(value ?? string.Empty);
            var result = new List<byte> { 0x41, checked((byte)data.Length) }; result.AddRange(data); return result.ToArray();
        }

        private static byte[] EncodeBinary(byte value) { return new[] { (byte)0x21, (byte)0x01, value }; }

        private static uint ReadUInt32(byte[] bytes, int offset)
        {
            return ((uint)bytes[offset] << 24) | ((uint)bytes[offset + 1] << 16) | ((uint)bytes[offset + 2] << 8) | bytes[offset + 3];
        }

        private static void WriteUInt32(byte[] bytes, int offset, uint value)
        {
            bytes[offset] = (byte)(value >> 24); bytes[offset + 1] = (byte)(value >> 16); bytes[offset + 2] = (byte)(value >> 8); bytes[offset + 3] = (byte)value;
        }

        public void Dispose()
        {
            CloseTransport();
        }

        public void AbortTransport()
        {
            var client = _client;
            _stream = null;
            _client = null;
            if (client == null)
                return;

            try
            {
                client.Client.LingerState = new LingerOption(true, 0);
            }
            catch
            {
                // 이미 닫힌 소켓이어도 아래 Close로 정리한다.
            }
            client.Close();
            _log.Add("PASS host aborted TCP without S1F15 or Separate.req");
        }

        private void CloseTransport()
        {
            var stream = _stream;
            var client = _client;
            _stream = null;
            _client = null;
            if (stream != null) stream.Dispose();
            if (client != null) client.Close();
        }
    }
}
