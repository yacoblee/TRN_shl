using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Collections.Specialized;
using System.Net;
using System.Xml;
using System.Xml.Serialization;
using System.IO;
using System.Net.NetworkInformation;

namespace INFAC
{
    public class Socket : IDisposable
    {
        public event EventHandler<SocketEventArgs> ReceivedReflowState;
        private void OnReceivedReflowState(string responseString)
        {
            if (ReceivedReflowState == null) return;
            ReceivedReflowState(this, new SocketEventArgs(responseString));
        }

        public event EventHandler<SocketEventArgs> ReceivedPreCheck;
        private void OnReceivedPreCheck(string responseString)
        {
            if (ReceivedPreCheck == null) return;
            ReceivedPreCheck(this, new SocketEventArgs(responseString));
        }

        private bool _disposed = false;

        public Socket()
        {
            ReceivedReflowState = null;
        }

        ~Socket()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) return;

            if (disposing)
            {
                // Free managed resources.
            }
            // Free unmanaged resources.

            _disposed = true;
        }

        private bool CheckNetwork()
        {
            string ret = "";

            var networks = NetworkInterface.GetAllNetworkInterfaces();
            foreach (NetworkInterface net in networks)
            {
                if (net.Name.StartsWith("로컬"))
                {
                    ret = net.OperationalStatus.ToString();
                    break;
                }
            }
            switch (ret)
            {
                case "Down":
                    return false;
                case "Up":
                    return true;
                default:
                    return false;
            }
        }

        public void Send_ReflowData(string message)
        {
            if (!CheckNetwork()) return;

            const string url = "http://150.1.1.8:6434/smd_interface_reflow.asp";

            try
            {
                using (WebClient client = new WebClient())
                {
                    byte[] response = client.UploadValues(url, new NameValueCollection { { "result", message } });
                    string result = System.Text.Encoding.UTF8.GetString(response);
                    OnReceivedReflowState(result);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(">>>>>>>>>>>> Exception <<<<<<<<<<<<<<<");
                Console.WriteLine(ex.Message);
            }
        }

        // 260225 jdh
        // Send_ReflowData 비동기
        public void Send_ReflowDataAsync(string message)
        {
            if (!CheckNetwork()) return;

            const string url = "http://150.1.1.8:6434/smd_interface_reflow.asp";

            WebClient client = new WebClient();

            client.UploadValuesCompleted += (s, e) =>
            {
                try
                {
                    if (e.Error != null)
                    {
                        Console.WriteLine(e.Error.Message);
                        return;
                    }

                    if (e.Cancelled) { return; }

                    string result = Encoding.UTF8.GetString(e.Result);
                    OnReceivedReflowState(result);
                }
                finally
                {
                    client.Dispose();
                }
            };

            try
            {
                client.UploadValuesAsync(new Uri(url), new NameValueCollection { { "result", message } });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                client.Dispose();
            }
        }

        public void Send_Barcode(string xmlMessage)
        {
            if (!CheckNetwork()) return;
            const string url = "http://150.1.1.8:6434/Check_PCB.asp";

            try
            {
                using (WebClient client = new WebClient())
                {
                    byte[] response = client.UploadValues(url, new NameValueCollection { { "result", xmlMessage } });
                    string result = System.Text.Encoding.UTF8.GetString(response);
                    OnReceivedPreCheck(result);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(">>>>>>>>>>>> Exception <<<<<<<<<<<<<<<");
                Console.WriteLine(ex.Message);
            }
        }
    }

    public class SocketEventArgs : EventArgs
    {
        public string Response { get; set; }

        public SocketEventArgs(string s)
        {
            Response = s;
        }
    }
}
