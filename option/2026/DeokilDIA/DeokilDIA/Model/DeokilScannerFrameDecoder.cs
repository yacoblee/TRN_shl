using System;
using System.Collections.Generic;
using System.Text;

namespace DeokilDIA.Model
{
    // Scanner/Keyence의 TCP 결과를 공통으로 처리한다.
    // CR, LF, CRLF를 모두 한 프레임의 종료로 인정하고, TCP 분할/병합 수신을 보존한다.
    internal sealed class DeokilScannerFrameDecoder
    {
        private const int MaxFrameBytes = 4096;

        private readonly List<byte> _buffer = new List<byte>();
        private bool _discardUntilLineEnd;
        private bool _swallowLf;

        public bool HasBufferedData => _buffer.Count > 0;
        public bool IsDiscarding => _discardUntilLineEnd;

        public IList<string> Push(byte[] data, Encoding encoding, out bool overflowed)
        {
            List<string> frames = new List<string>();
            overflowed = false;
            if (data == null || data.Length == 0) { return frames; }
            if (encoding == null) { encoding = Encoding.UTF8; }

            for (int i = 0; i < data.Length; i++)
            {
                byte value = data[i];

                if (_swallowLf)
                {
                    _swallowLf = false;
                    if (value == (byte)'\n') { continue; }
                }

                if (_discardUntilLineEnd)
                {
                    if (value == (byte)'\r')
                    {
                        _discardUntilLineEnd = false;
                        _swallowLf = true;
                    }
                    else if (value == (byte)'\n')
                    {
                        _discardUntilLineEnd = false;
                    }
                    continue;
                }

                if (value == (byte)'\r')
                {
                    AddFrame(frames, encoding);
                    _swallowLf = true;
                    continue;
                }
                if (value == (byte)'\n')
                {
                    AddFrame(frames, encoding);
                    continue;
                }

                if (_buffer.Count >= MaxFrameBytes)
                {
                    _buffer.Clear();
                    _discardUntilLineEnd = true;
                    overflowed = true;
                    continue;
                }

                _buffer.Add(value);
            }

            return frames;
        }

        // Discard both the buffered prefix and its late tail up to the delimiter.
        public void CancelPartialFrame()
        {
            if (_buffer.Count > 0 || _discardUntilLineEnd)
            {
                _buffer.Clear();
                _discardUntilLineEnd = true;
                _swallowLf = false;
            }
        }

        public void Reset()
        {
            _buffer.Clear();
            _discardUntilLineEnd = false;
            _swallowLf = false;
        }

        // 판독할 때마다 연결하는 일부 Keyence 구성은 종료문자 없이 TCP를 닫는다.
        // 이 프로필에서만 정상 EOF를 프레임 종료로 사용할 수 있도록 남은 데이터를 반환한다.
        public string Flush(Encoding encoding)
        {
            if (_discardUntilLineEnd)
            {
                Reset();
                return null;
            }
            if (_buffer.Count == 0)
            {
                _swallowLf = false;
                return null;
            }

            if (encoding == null) { encoding = Encoding.UTF8; }
            string frame = encoding.GetString(_buffer.ToArray()).Trim('\0', ' ', '\t');
            Reset();
            return frame == "" ? null : frame;
        }

        private void AddFrame(ICollection<string> frames, Encoding encoding)
        {
            if (_buffer.Count == 0) { return; }

            string frame = encoding.GetString(_buffer.ToArray()).Trim('\0', ' ', '\t');
            _buffer.Clear();
            if (frame != "") { frames.Add(frame); }
        }
    }
}
