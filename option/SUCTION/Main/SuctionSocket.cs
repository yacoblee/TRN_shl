using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace RTSMProtocol
{
    public class RTsmSocket
    {
        private TsmTCP.Standard.PassiveSocket_1vs1 Sock;
        private float[] pvs = new float[16];
        private float[] svs = new float[16];

        public event TEvent<bool> Connected;
        public event TEvent AlarmOccurred;
        public event TEvent<float[]> PvChanged;
        public event TEvent<float[]> SvChanged;

        public event TEvent<int, decimal> VALChanged;
        public event TEvent<int, decimal> SETChanged;

        public int Port { get; set; }

        public RTsmSocket()
        {
            Debugs.Get.RTSMSocket.Info();
        }

        public void Dispose()
        {
            Debugs.Get.RTSMSocket.Info();
            StopSocket();
        }

        public void Start()
        {
            Debugs.Get.RTSMSocket.Info();
            StartSocket();
        }

        public void SendRecipe(string recipeFilePath, Recipe.MODE mode)
        {
            Debugs.Get.RTSMSocket.Info($"{recipeFilePath} | {mode}");
            try
            {
                Recipe data = new Recipe();
                data.Mode = mode;
                data.Name = System.IO.Path.GetFileNameWithoutExtension(recipeFilePath);

                Send(data.ToJson());
            }
            catch (Exception ex)
            {
                Debugs.Get.RTSMSocket?.Error(ex);
            }
        }

        private void Send(string msg)
        {
            Debugs.Get.RTSMSocket.Info(msg);
            try
            {
                Sock?.Send(msg);
            }
            catch (Exception ex)
            {
                Debugs.Get.RTSMSocket?.Error(ex);
            }
        }

        private void StartSocket()
        {
            Debugs.Get.RTSMSocket.Info();
            if (Sock == null)
            {
                Sock = new TsmTCP.Standard.PassiveSocket_1vs1(Encoding.UTF8);

                Sock.EncodingType = Encoding.UTF8;
                Sock.PORT = Port;
                Sock.STX = ((char)0x0002).ToString();
                Sock.ETX = ((char)0x0003).ToString();

                Sock.Connected += Sock_Connected;
                Sock.MessageReceived += Sock_MessageReceived;
                Sock.MessageSent += Sock_MessageSent;

                Sock.Begin();
            }
        }

        private void StopSocket()
        {
            Debugs.Get.RTSMSocket.Info();
            if (Sock != null)
            {
                Sock.Dispose();
                Sock = null;
            }
        }

        private void Sock_Connected(object s, bool connected)
        {
            Debugs.Get.RTSMSocket.Info($"{connected}");
            OnConnected(connected);
        }

        private void Sock_MessageSent(object s, string message)
        {
            Debugs.Get.RTSMSocket.Info($"{message}");
        }

        private void Sock_MessageReceived(object s, string message)
        {
            Debugs.Get.RTSMSocket.Info($"{message}");
            try
            {
                var msg = message;
                var splits = msg.SplitString("{", "}");

                for (int i = 0; i < splits.Length; i++)
                {
                    var head = JSON.FrJson<Header>(splits[i]);

                    switch (head.Head)
                    {
                        case "Alarm":
                        {
                            OnAlarmOccurred(JSON.FrJson<Alarm>(splits[i]));
                            break;
                        }
                        case "Recipe":
                        {
                            break;
                        }
                        case "PV":
                        {
                            OnPvChanged(JSON.FrJson<PV>(splits[i]));
                            break;
                        }
                        case "SV":
                        {
                            OnSvChanged(JSON.FrJson<SV>(splits[i]));
                            break;
                        }
                        case "ChangedVAL":
                        {
                            var data = JSON.FrJson<ChangedVAL>(splits[i]);
                            OnVALChanged(data.ID, data.VAL);
                            break;
                        }
                        case "ChangedSET":
                        {
                            var data = JSON.FrJson<ChangedSET>(splits[i]);
                            OnSETChanged(data.ID, data.SET);
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.RTSMSocket?.Error(ex);
            }
        }

        private void OnConnected(bool connected)
        {
            Debugs.Get.RTSMSocket?.Info($"{connected}");
            Connected?.Invoke(this, connected);
        }

        private void OnAlarmOccurred(Alarm data)
        {
            Debugs.Get.RTSMSocket.Info(data?.ToJson(false));
            if (data.ALCD == AlarmCode.AL001.GetEnumStringValue())
            {
                AlarmOccurred?.BeginInvoke(this, null, new AsyncCallback(AlarmOccurredCallback), null);

            }
        }

        private void AlarmOccurredCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as System.Runtime.Remoting.Messaging.AsyncResult;
                var caller = result?.AsyncDelegate as TEvent;
                caller?.EndInvoke(ar);
            }
            catch (Exception ex)
            {
                Debugs.Get.RTSMSocket?.Error(ex);
            }
        }

        private void OnSvChanged(SV data)
        {
            Debugs.Get.RTSMSocket?.Info($"[R:SV] {data?.ToJson()}");

            for (int i = 0; i < data.SVs.Count; i++)
            {
                svs[i] = data.SVs[i];
            }
            SvChanged?.Invoke(this, svs);

        }

        private void OnPvChanged(PV data)
        {
            Debugs.Get.RTSMSocket?.Info($"[R:PV] {data?.ToJson()}");

            for (int i = 0; i < data.PVs.Count; i++)
            {
                pvs[i] = data.PVs[i];
            }
            PvChanged?.Invoke(this, pvs);

        }

        private void OnVALChanged(int i, decimal val)
        {
            VALChanged?.Invoke(this, i, val);
        }

        private void OnSETChanged(int i, decimal set)
        {
            SETChanged?.Invoke(this, i, set);
        }
    }
}
