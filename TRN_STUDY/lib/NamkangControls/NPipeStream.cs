using System;
using System.Collections.Generic;
using System.Text;
//using System.IO.Pipes;
using System.IO;
using System.Threading;

namespace NamkangControls {
  public class NPipeStream {
    /*

    private const string CONVEYOR_SPEED = "CVS";
    private const string N2_PPM = "PPM";
    private const string TEMP = "TEMP";

    private const string PIPE_NAME_OUT = "TSM_PIPE_OUT";
    private const string PIPE_NAME_IN = "TSM_PIPE_IN";

    private NamedPipeServerStream serverStream;
    private NamedPipeClientStream clienStream;
    private StreamReader streamReader;
    private StreamWriter streamWriter;

    private bool isClose;

    public delegate void PipeReadHandler(string message);
    public event PipeReadHandler PipeRead;
    protected void OnPipeRead(string message) {
      if (PipeRead != null) PipeRead(message);
    }

    public delegate void PipeConnectionHandler(bool b);
    public event PipeConnectionHandler PipeConnection;
    protected void OnPipeConnection(bool b) {
      if (PipeConnection != null) PipeConnection(b);
    }

    public void Start() {
      new Thread(ThreadStartServer).Start();
      new Thread(ThreadStartClient).Start();
    }

    public bool serverwait = false;

    public void ThreadStartServer() {
      try {
        serverStream = new NamedPipeServerStream(PIPE_NAME_OUT);
        Console.WriteLine("Client 연결 기다림");
        serverwait = true;
        serverStream.WaitForConnection();
        serverwait = false;
        Console.WriteLine("Client 연결");
        if (serverStream != null && serverStream.IsConnected) {
          streamWriter = new StreamWriter(serverStream);
          streamWriter.AutoFlush = true;
        }
      } catch (Exception e) {
        Console.WriteLine("eerrrror ; " + e);
      }
    }

    public void ThreadStartClient() {
      using (clienStream = new NamedPipeClientStream(PIPE_NAME_IN)) {
        OnPipeConnection(false);
        try {
          clienStream.Connect(10);
        } catch {
        }
        if (clienStream != null && clienStream.IsConnected && !isClose) {
          OnPipeConnection(true);
          Console.WriteLine("**서버 연결");
          if (serverStream == null) {
            new Thread(ThreadStartServer).Start();
          }
          using (streamReader = new StreamReader(clienStream)) {
            string temp;
            while ((temp = streamReader.ReadLine()) != null) {
              OnPipeRead(temp);
              if (temp.IndexOf("CLOSE") >= 0) {
                if (serverStream != null) {
                  serverStream.Close();
                  serverStream = null;
                }
              }
              //Write("OK");
            }
          }
          Console.WriteLine("**서버 연결 종료");
        }
      }
      if (!isClose) {
        Thread.Sleep(1000);
        new Thread(ThreadStartClient).Start();
      }
    }

    public void WriteCVS(float v) {
      Write(CONVEYOR_SPEED + v.ToString());
    }

    public void WritePPM(int v) {
      Write(N2_PPM + v.ToString());
    }

    public void WriteTemps(string temps) {
      Write(TEMP + temps);
    }

    public void WriteResize() {
      Write("RESIZE");
    }

    public void Write(string s) {
      if (serverStream != null) {
        if (serverStream.IsConnected) {
          if (streamWriter != null) {
            try {
              streamWriter.WriteLine(s);
            } catch (Exception e) {
              //streamWriter.Close();
              serverStream.Close();
              serverStream = null;
            }
          }
        }
      }
      else {
        Console.WriteLine("null");
        if (!isClose) {
          new Thread(ThreadStartServer).Start();
        }
      }
    }

    public void Close() {
      try {
        isClose = true;
        if (serverwait) {
          NamedPipeClientStream cs = new NamedPipeClientStream(PIPE_NAME_OUT);
          cs.Connect();
          cs.Close();
          
          Console.WriteLine("Close : " +1);
        }
        else if (serverStream.IsConnected) {
          Write("CLOSE");
        }
        serverStream.Close();
        serverStream.Dispose();
        serverStream = null;

        Console.WriteLine("Close : " + 2);
        if (clienStream.IsConnected) {
          clienStream.Close();
          Console.WriteLine("Close : " + 3);
        }

        Console.WriteLine("Close");
      } catch (Exception e) {
        Console.WriteLine("check : " + e);
      }
    }
     * */
  }


}
