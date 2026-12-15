using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Threading;

namespace TsmReference
{
    public class FileWriter
    {
        private FileStream _fileStream;
        private StreamWriter _streamWriter;
        private string _filePath;
        private Thread _thread;
        private Queue<string[]> _contentsBuffer;
        private bool _exitThread;
        private readonly object _locker = new object();

        public Encoding Encoding { get; set; } = Encoding.Default;


        public FileWriter()
        {
            _contentsBuffer = new Queue<string[]>();

            _thread = new Thread(new ThreadStart(WriteLine));
            //_thread.IsBackground = true;
            _thread.Start();
        }
        
        public void Dispose()
        {
            _exitThread = true;
        }
        
        public void AppendLine(string filePath, string content)
        {
            lock (_locker)
            {
                _contentsBuffer?.Enqueue(new string[] { filePath, content });
            }
        }

        
        private void DisposeStreamWriter()
        {
            if (_streamWriter != null)
            {
                _streamWriter.Close();
                _streamWriter.Dispose();
                _streamWriter = null;
            }
        }
        
        private void DisposeFileStream()
        {
            if (_fileStream != null)
            {
                _fileStream.Close();
                _fileStream.Dispose();
                _fileStream = null;
            }
        }
        
        private void WriteLine()
        {
            while (_exitThread == false || _contentsBuffer.Count > 0)
            {
                string[] buffer;

                if (_contentsBuffer.Count <= 0)
                    continue;

                lock (_locker)
                {
                    buffer = _contentsBuffer?.Dequeue();
                }
                if (buffer == null)
                    continue;

                var filePath = buffer[0];
                var content = buffer[1];

                if (filePath.TryGet() == null || content.TryGet() == null)
                    continue;

                var dir = Path.GetDirectoryName(filePath);

                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                if (_fileStream == null || _streamWriter == null || _filePath != filePath)
                {
                    _filePath = filePath;

                    DisposeStreamWriter();
                    DisposeFileStream();

                    _fileStream = new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
                    _streamWriter = new StreamWriter(_fileStream, Encoding);
                    _streamWriter.AutoFlush = true;
                }

                //System.Diagnostics.Debug.WriteLine(content);
                _streamWriter.WriteLine(content);
                _streamWriter.Flush();
            }

            DisposeStreamWriter();
            DisposeFileStream();
        }
    }
}
