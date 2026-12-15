using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO.Ports;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace TSM_Reflow.ExternalPsa
{
    /// <summary>
    /// 외부 PSA LS/XGT PLC에 짧은 open-write-read-close 방식으로 접근하는 Cnet ASCII 클라이언트입니다.
    /// Reflow 메인 PLC(_plcPort)와 섞지 않고 별도 COM 포트만 사용합니다.
    /// </summary>
    public sealed class PsaExternalLsCnetClient : IDisposable
    {
        private readonly PsaExternalSwingTimeSettings _settings;
        private SerialPort _port;

        public PsaExternalLsCnetClient(PsaExternalSwingTimeSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException("settings");
            }

            _settings = settings;
        }

        public void Open()
        {
            if (_port != null && _port.IsOpen)
            {
                return;
            }

            _port = new SerialPort(
                _settings.PortName,
                _settings.BaudRate,
                _settings.Parity,
                _settings.DataBits,
                _settings.StopBits);

            _port.ReadTimeout = _settings.TimeoutMs;
            _port.WriteTimeout = _settings.TimeoutMs;
            _port.Open();
        }

        public void Close()
        {
            try
            {
                if (_port != null)
                {
                    if (_port.IsOpen)
                    {
                        try { _port.DiscardInBuffer(); } catch { }
                        try { _port.DiscardOutBuffer(); } catch { }
                        _port.Close();
                    }
                    _port.Dispose();
                }
            }
            finally
            {
                _port = null;
            }
        }

        public void Dispose()
        {
            Close();
        }

        public void WriteDWord(int address, ushort value)
        {
            WriteDWords(address, new ushort[] { value });
        }

        public void WriteDWords(int startAddress, ushort[] values)
        {
            if (values == null || values.Length == 0)
            {
                throw new ArgumentException("No values.", "values");
            }

            byte[] request = BuildWriteRequest(FormatDWordVariable(startAddress), values);
            byte[] response = ExecuteRequest(request);
            ValidateWriteAck(response);
        }

        public ushort[] ReadDWords(int startAddress, int count)
        {
            if (count <= 0 || count > 120)
            {
                throw new ArgumentOutOfRangeException("count");
            }

            byte[] request = BuildReadRequest(FormatDWordVariable(startAddress), count);
            byte[] response = ExecuteRequest(request);
            return ParseReadWordsAck(response, count);
        }

        public void WriteMBit(int bitAddress, bool value)
        {
            // LS/XGT Cnet에서 M bit 직접 쓰기는 현장 PLC/통신 설정에 따라 %MX 단일 bit write가 필요합니다.
            // 여기서는 우선 WSB 기반 block write를 사용합니다. 만약 PLC가 NAK를 반환하면,
            // PLC 래더에서 D command word를 M0770/M0772로 변환하거나 Cnet bit write 포맷을 현장 설정에 맞춰 조정해야 합니다.
            byte[] request = BuildWriteRequest(FormatMBitVariable(bitAddress), new ushort[] { value ? (ushort)1 : (ushort)0 });
            byte[] response = ExecuteRequest(request);
            ValidateWriteAck(response);
        }

        public void PulseMBit(int bitAddress, int pulseMs)
        {
            WriteMBit(bitAddress, true);
            Thread.Sleep(Math.Max(50, pulseMs));
            WriteMBit(bitAddress, false);
        }

        private byte[] ExecuteRequest(byte[] request)
        {
            if (_port == null || !_port.IsOpen)
            {
                throw new InvalidOperationException("External PSA COM port is not open.");
            }

            Thread.Sleep(Math.Max(0, _settings.InterFrameDelayMs));
            try { _port.DiscardInBuffer(); } catch { }
            try { _port.DiscardOutBuffer(); } catch { }

            _port.Write(request, 0, request.Length);

            DateTime deadline = DateTime.UtcNow.AddMilliseconds(Math.Max(100, _settings.TimeoutMs));
            List<byte> bytes = new List<byte>();

            while (DateTime.UtcNow < deadline)
            {
                int available = _port.BytesToRead;
                if (available > 0)
                {
                    byte[] buffer = new byte[available];
                    int read = _port.Read(buffer, 0, buffer.Length);
                    for (int i = 0; i < read; i++)
                    {
                        bytes.Add(buffer[i]);
                    }

                    // 일반 ACK 응답은 ETX(0x03) 또는 EOT(0x04)까지 들어온다.
                    if (Array.IndexOf(buffer, (byte)0x03) >= 0 || Array.IndexOf(buffer, (byte)0x04) >= 0)
                    {
                        break;
                    }
                }
                else
                {
                    Thread.Sleep(5);
                }
            }

            if (bytes.Count == 0)
            {
                throw new TimeoutException("External PSA PLC did not respond.");
            }

            return bytes.ToArray();
        }

        private byte[] BuildReadRequest(string variable, int count)
        {
            string station = NormalizeStation(_settings.StationNo);
            string body = station + "RSB" + variable.Length.ToString("X2", CultureInfo.InvariantCulture) + variable + count.ToString("X2", CultureInfo.InvariantCulture);
            return WrapEnqFrame(body);
        }

        private byte[] BuildWriteRequest(string variable, ushort[] values)
        {
            string station = NormalizeStation(_settings.StationNo);
            StringBuilder data = new StringBuilder();
            for (int i = 0; i < values.Length; i++)
            {
                data.Append(values[i].ToString("X4", CultureInfo.InvariantCulture));
            }

            string body = station + "WSB" + variable.Length.ToString("X2", CultureInfo.InvariantCulture) + variable + values.Length.ToString("X2", CultureInfo.InvariantCulture) + data;
            return WrapEnqFrame(body);
        }

        private static byte[] WrapEnqFrame(string body)
        {
            List<byte> bytes = new List<byte>();
            bytes.Add(0x05); // ENQ
            bytes.AddRange(Encoding.ASCII.GetBytes(body));
            bytes.Add(0x04); // EOT
            return bytes.ToArray();
        }

        private static string FormatDWordVariable(int startAddress)
        {
            if (startAddress < 0)
            {
                throw new ArgumentOutOfRangeException("startAddress");
            }

            string number = startAddress < 1000
                ? startAddress.ToString("D3", CultureInfo.InvariantCulture)
                : startAddress.ToString(CultureInfo.InvariantCulture);

            return "%DW" + number;
        }

        private static string FormatMBitVariable(int bitAddress)
        {
            if (bitAddress < 0)
            {
                throw new ArgumentOutOfRangeException("bitAddress");
            }

            return "%MX" + bitAddress.ToString("D4", CultureInfo.InvariantCulture);
        }

        private static string NormalizeStation(string station)
        {
            string value = (station ?? string.Empty).Trim().ToUpperInvariant();
            return Regex.IsMatch(value, "^[0-9A-F]{2}$") ? value : "02";
        }

        private static void ValidateWriteAck(byte[] response)
        {
            ExtractAckBody(response, 'W');
        }

        private static ushort[] ParseReadWordsAck(byte[] response, int expectedWordCount)
        {
            string body = ExtractAckBody(response, 'R');
            if (body.Length < 7)
            {
                throw new InvalidOperationException("RSB ACK body is too short: " + body);
            }

            int expectedChars = expectedWordCount * 4;
            string data = string.Empty;

            // 일반 구조: station(2) + RSB(3) + blockCount(2) + byteCount(2) + data
            if (body.Length >= 9 + expectedChars && IsHexString(body.Substring(5, 2)) && IsHexString(body.Substring(7, 2)))
            {
                int byteCount = ParseHexByte(body.Substring(7, 2));
                if (byteCount == expectedWordCount * 2 && IsHexString(body.Substring(9, expectedChars)))
                {
                    data = body.Substring(9, expectedChars);
                }
            }

            // fallback: station(2) + RSB(3) + blockCount(2) + data
            if (string.IsNullOrEmpty(data) && body.Length >= 7 + expectedChars && IsHexString(body.Substring(7, expectedChars)))
            {
                data = body.Substring(7, expectedChars);
            }

            if (string.IsNullOrEmpty(data))
            {
                throw new InvalidOperationException("RSB ACK data format is invalid: " + body);
            }

            ushort[] values = new ushort[expectedWordCount];
            for (int i = 0; i < expectedWordCount; i++)
            {
                values[i] = ushort.Parse(data.Substring(i * 4, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            }

            return values;
        }

        private static string ExtractAckBody(byte[] response, char expectedCommand)
        {
            if (response == null || response.Length < 2)
            {
                throw new InvalidOperationException("PLC response is empty.");
            }

            if (response[0] == 0x15)
            {
                throw new InvalidOperationException("PLC NAK response: " + ToVisibleAscii(response));
            }

            if (response[0] != 0x06)
            {
                throw new InvalidOperationException("PLC ACK was expected: " + ToVisibleAscii(response));
            }

            int etxIndex = Array.IndexOf(response, (byte)0x03);
            int endIndex = etxIndex >= 0 ? etxIndex : response.Length;
            while (endIndex > 1 && (response[endIndex - 1] == 0x04 || response[endIndex - 1] == 0x0D || response[endIndex - 1] == 0x0A))
            {
                endIndex--;
            }

            string body = Encoding.ASCII.GetString(response, 1, endIndex - 1);
            if (body.Length < 5 || char.ToUpperInvariant(body[2]) != expectedCommand)
            {
                throw new InvalidOperationException("ACK command does not match request: " + body);
            }

            return body;
        }

        private static bool IsHexString(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                bool isHex = (c >= '0' && c <= '9') || (c >= 'A' && c <= 'F') || (c >= 'a' && c <= 'f');
                if (!isHex)
                {
                    return false;
                }
            }
            return true;
        }

        private static int ParseHexByte(string value)
        {
            return int.Parse(value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }

        public static string ToVisibleAscii(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
            {
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                byte b = bytes[i];
                if (b < 0x20 || b == 0x7F)
                {
                    sb.Append('<').Append(b.ToString("X2", CultureInfo.InvariantCulture)).Append('>');
                }
                else
                {
                    sb.Append((char)b);
                }
            }
            return sb.ToString();
        }
    }
}
