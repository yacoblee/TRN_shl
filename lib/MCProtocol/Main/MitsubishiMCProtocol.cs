using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace MCProtocol
{
    /// <summary>
    /// plc = new MCProtocol.MCProtocol();
    /// plc.AddReadWordMessage("D*", 1000, 13);
    /// plc.StartNew();
    /// 
    /// plc.Dispose();
    /// plc = null;
    /// </summary>
    public class MitsubishiMCProtocol
    {
        private NLogger6 logger = new NLogger6(@"Logs\PLC", "PLC");

        private ActiveSocket_1vs1 socket;

        private System.Timers.Timer sendTimeoutTimer;
        private System.Timers.Timer sendDelayTimer;

        private List<ReadMsg> readMessages;
        private int readCount;

        private string preSendMessage;
        private string preReceiveMessage;

        public MitsubishiMCProtocol()
        {
            logger.Info("[Start]");

            readCount = 0;
            readMessages = new List<ReadMsg>();
        }

        public void Dispose()
        {
            if (sendDelayTimer != null)
            {
                sendDelayTimer.Dispose();
                sendDelayTimer = null;
            }

            if (sendTimeoutTimer != null)
            {
                sendTimeoutTimer.Dispose();
                sendTimeoutTimer = null;
            }

            if (socket != null)
            {
                socket.Dispose();
                socket = null;
            }

            logger.Info("[End]");
        }

        public void AddReadWordMessage(string type = "D*", int address = 0, int count = 0)
        {
            if (readMessages == null)
            {
                readMessages = new List<ReadMsg>();
            }
            readMessages.Add(new ReadMsg()
            {
                SubCommand = "0000",
                DeviceCode = type,
                DeviceAddress = address.ToString("000000"),
                DeviceCount = count.ToHex(),
            });
        }

        public void StartNew()
        {
            logger?.Info("[Start New]");

            if (sendDelayTimer != null)
            {
                sendDelayTimer.Dispose();
                sendDelayTimer = null;
            }
            sendDelayTimer = new System.Timers.Timer(100);
            sendDelayTimer.AutoReset = false;
            sendDelayTimer.Elapsed += SendDelayTimer_Elapsed;

            if (sendTimeoutTimer != null)
            {
                sendTimeoutTimer.Dispose();
                sendTimeoutTimer = null;
            }
            sendTimeoutTimer = new System.Timers.Timer(300);
            sendTimeoutTimer.AutoReset = false;
            sendTimeoutTimer.Elapsed += SendTimeoutTimer_Elapsed;

            if (socket != null)
            {
                socket.Dispose();
                socket = null;
            }
            socket = new ActiveSocket_1vs1();
            socket.EncodingType = Encoding.ASCII;
            socket.IP = SV.Get.IP;
            socket.PORT = SV.Get.Port;
            socket.STX = "";
            socket.ETX = "";
            socket.Connected += Socket_Connected;
            socket.MessageReceived += Socket_MessageReceived;
            socket.MessageSent += Socket_MessageSent;
            socket.ThrowException += Socket_ThrowException;
            socket.Start();
        }

        private void Socket_Connected(object s, bool connected)
        {
            if (PV.Get.Connected == connected)
                return;

            PV.Get.Connected = connected;

            if (connected)
            {
                logger?.Info("[Connected]");

                Array.Clear(PV.Get.DM, 0, PV.Get.DM.Length);
                preSendMessage = null;
                preReceiveMessage = null;

                sendDelayTimer?.Start();
            }
            else
            {
                logger?.Info("[Disconnected]");
                sendTimeoutTimer?.Stop();
                sendDelayTimer?.Stop();
            }
        }

        private void SendDelayTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            SendReadMessage();
        }

        private void SendReadMessage()
        {
            if (readMessages != null && readMessages.Count != 0)
            {
                if (readCount >= readMessages.Count)
                {
                    readCount = 0;
                }

                var sendMessage = readMessages[readCount].Get();
                socket?.Send(sendMessage);

                if (preSendMessage != sendMessage)
                {
                    preSendMessage = sendMessage;
                    logger?.Info($"[S]\r\n{readMessages[readCount].ToJson()}");
                }
            }
        }

        private void Socket_MessageSent(object s, string message)
        {
            sendTimeoutTimer?.Start();
        }

        private void SendTimeoutTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            sendDelayTimer?.Start();
        }

        private void Socket_MessageReceived(object s, string message)
        {
            sendTimeoutTimer?.Stop();

            var sentMessage = readMessages[readCount];
            var reply = new ReadWord(message);

            if (preReceiveMessage != message)
            {
                preReceiveMessage = message;
                logger.Info($"[R]\r\n{reply.ToJson()}");
            }

            if (sentMessage.SubCommand == "0000")
            {
                if (reply.EndCode == "0000")
                {
                    // success
                    var address = sentMessage.DeviceAddress.ToInt();
                    var count = sentMessage.DeviceCount.HexToInt();

                    var words = reply.GetWords();

                    if (count == words.Count)
                    {
                        for (int i = 0; i < count; i++, address++)
                        {
                            UpdateData(address, words[i]);
                        }

                        readCount++;
                        sendDelayTimer?.Start();
                    }
                    else
                    {
                        sendDelayTimer?.Start();
                    }
                }
                else
                {
                    logger.Info($"[ERROR MESSAGE] End Code = {reply.EndCode}");
                    // error
                    sendDelayTimer?.Start();
                }
            }
        }

        private void UpdateData(int address, int value)
        {
            if (PV.Get.DM[address] != value)
            {
                logger?.Info($"[D{address}] {PV.Get.DM[address]} => {value}");
                PV.Get.DM[address] = value;
            }
        }

        private void Socket_ThrowException(object s, Exception e1)
        {
            logger.Info($"[ERROR] {e1.Message}\r\n{e1.StackTrace}");
        }
    }
}
