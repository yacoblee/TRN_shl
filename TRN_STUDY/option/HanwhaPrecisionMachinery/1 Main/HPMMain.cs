using HanwhaPrecisionMachinery._3_Dialogs;
using HanwhaPrecisionMachinery._4_Messages;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

using TsmReference;
using TsmReference.UserDialogs;

using TsmTCP.Standard;

namespace HanwhaPrecisionMachinery
{
    public class HPMMain
    {
        public event TEvent<string> JobChangeReceived;

        //private NLogger6 logger = new NLogger6("Logs\\HanwhaPMLog", "HanwhaPM");

        private PassiveSocket_1vs1 socket;

        private IPV pv;
        private IRF ev;

        public HPMMain(IPV pv, IRF ev)
        {
            Logs.Get.HanwhaPM.Info("[Start]");

            this.pv = pv;
            this.ev = ev;

            this.ev.JobFileChangedByComm += Ev_JobFileAutoChangingCompleted;

            //var timer = new System.Timers.Timer(1000);
            //timer.Elapsed += (s, e) => {
            //    logger.Info("AAA");

            //};
            //timer.Enabled = true;
        }

        private void Ev_JobFileAutoChangingCompleted(object s, string jobName)
        {
            SendRecipeChangeStatusEvent(jobName, false, "");
        }

        public void Dispose()
        {
            this.ev.JobFileChangedByComm -= Ev_JobFileAutoChangingCompleted;

            DisposeSocket();
            Logs.Get.HanwhaPM.Info("[END]");
        }

        public void Start()
        {
            StartNewSocket();
        }

        public void Stop()
        {
            DisposeSocket();
        }

        public void ShowSettingDialog(Form owner)
        {
            if (owner.InvokeRequired)
            {
                owner.Invoke(new Action(() => ShowSettingDialog(owner)));
            }
            else
            {
                var dialog = new SettingDialog();
                dialog.ShowDialog(owner);

                Logs.Get.HanwhaPM.Info("Show setting dialog.");
                if (dialog.IsSettingsChanged)
                {
                    Logs.Get.HanwhaPM.Info($"The settings have been changed. The connection will restart.");

                    DisposeSocket();

                    StartNewSocket();
                }
                dialog.Dispose();
                dialog = null;
            }
        }

        public void ShowLogDialog(Form owner)
        {
            if (owner.InvokeRequired)
            {
                owner.Invoke(new Action(() => ShowLogDialog(owner)));
            }
            else
            {
                var dialog = new LogViewDialog2(Logs.Get.HanwhaPM.GetLogFilePath());

                Logs.Get.HanwhaPM.Info("Show log dialog.");
                dialog.ShowDialog(owner);

                dialog.Dispose();
                dialog = null;
            }
        }

        #region socket
        private void StartNewSocket()
        {
            Logs.Get.HanwhaPM?.Info("[START]");
            if (socket == null)
            {
                socket = new PassiveSocket_1vs1();
                socket.PORT = SV.Get.Port;
                socket.EncodingType = Encoding.UTF8;
                socket.STX = "\x02";
                socket.ETX = "\x03";

                socket.Connected += Socket_Connected;
                socket.MessageReceived += Socket_MessageReceived;
                socket.MessageSent += Socket_MessageSent;
                socket.ThrowException += Socket_ThrowException;

                socket.Begin();
            }
        }

        private void DisposeSocket()
        {
            if (socket != null)
            {
                socket.Dispose();
                socket = null;
            }
            Logs.Get.HanwhaPM?.Info("[END");
        }

        private void Socket_Connected(object s, bool connected)
        {
            Logs.Get.HanwhaPM.Info($"[CONNECTED] {connected}");
        }

        private void Socket_ThrowException(object s, Exception ex)
        {
            Logs.Get.HanwhaPM.Info($"[ERROR] {ex.Message} \r\n {ex.StackTrace}");
        }

        private void Socket_MessageSent(object s, string message)
        {
            Logs.Get.HanwhaPM.Info($"[SENT] {message}");
        }

        private void Socket_MessageReceived(object s, string message)
        {
            try
            {
                Logs.Get.HanwhaPM.Info($"[RECEIVED] {message}");

                var header = message.FrJson<Header>();
                switch (header.MSG.ToEnum<MsgType>())
                {
                    case MsgType.CONNECTION_LOGIN:
                        ReceiveConnectionLoginReq(message);
                        break;

                    case MsgType.EQP_INFO:
                        ReceiveEqpInfoReq(message);
                        break;

                    case MsgType.CONNECTION_CHECK:
                        ReceiveConnectionCheckReq(message);
                        break;

                    case MsgType.EQP_STATUS:
                        ReceiveEqpStatusReq(message);
                        break;

                    case MsgType.RECIPE_LIST:
                        ReceiveRecipeListReq(message);
                        break;

                    case MsgType.RECIPE_CHANGE:
                        ReceiveRecipeChangeReq(message);
                        break;

                    case MsgType.RECIPE_CHANGE_STATUS:
                        ReceiveRecipeChangeStatusAck(message);
                        break;

                    case MsgType.BARCODE_READ:
                        ReceiveBarcodeReadAck(message);
                        break;

                }
            }
            catch (Exception ex)
            {
                Logs.Get.HanwhaPM?.Info($"[ERROR] {ex.Message}\r\n{ex.StackTrace}");
            }
        }
        #endregion

        #region Message

        private void ReceiveConnectionLoginReq(string message)
        {
            var data = message.FrJson<ConnectionLoginReq>();
            if (data.LAYER.ToUpper().Trim() == "PNPLAYER")
            {
                SendConnectionLoginRes(data, false);
            }
            else
            {
                SendConnectionLoginRes(data, true);
            }
        }
        private void SendConnectionLoginRes(ConnectionLoginReq data, bool error)
        {
            var msg = new ConnectionLoginRes()
            {
                KEYID = data.KEYID,
                COMMANDTYPE = "RES",
                MSG = data.MSG,
                RESULT = error ? 0 : 1,
                PROTOCOLVER = SV.Get.ProtocolVersion,
                SWVERSION = SV.Get.SWVersion,
            };
            socket.Send(msg.ToJson());
        }


        private void ReceiveEqpInfoReq(string message)
        {
            var data = message.FrJson<EqpInfoReq>();
            SV.Get.EqNo = data.EQPNO;
            SV.Set();
            SendEqpInfoRes(data, false);
        }
        private void SendEqpInfoRes(EqpInfoReq data, bool error)
        {
            var msg = new EqpInfoRes()
            {
                KEYID = data.KEYID,
                COMMANDTYPE = "RES",
                MSG = data.MSG,
                RESULT = error ? 0 : 1,
                PROTOCOLVER = SV.Get.ProtocolVersion,
                SWVERSION = SV.Get.SWVersion,
                MODELNAME = SV.Get.ModelName,
                ISDUAL = SV.Get.IsTwin ? 1 : 0,
            };
            socket.Send(msg.ToJson());
        }


        private void ReceiveConnectionCheckReq(string message)
        {
            var data = message.FrJson<ConnectionCheckReq>();
            SendConnectionCheckRes(data, false);
        }
        private void SendConnectionCheckRes(ConnectionCheckReq data, bool error)
        {
            var msg = new ConnectionCheckRes()
            {
                KEYID = data.KEYID,
                COMMANDTYPE = "RES",
                MSG = data.MSG,
                RESULT = error ? 0 : 1,
                PROTOCOLVER = SV.Get.ProtocolVersion,
            };
            socket.Send(msg.ToJson());
        }


        private void ReceiveEqpStatusReq(string message)
        {
            var data = message.FrJson<EqpStatusReq>();
            SendEqpStatusRes(data, false);
        }
        private void SendEqpStatusRes(EqpStatusReq data, bool error)
        {
            var msg = new EqpStatusRes()
            {
                KEYID = data.KEYID,
                COMMANDTYPE = "RES",
                MSG = data.MSG,
                RESULT = error ? 0 : 1,
                RECIPEID = new string[] { Path.GetFileName(pv.JobFileName) },
                LOTID = new string[] { SV.Get.LotID },
                CUMAULATIVEQTY = new int[] { pv.GetOCnt(0) + pv.GetOCnt(1) },
                STATUS = new string[] { GetRunType().ToString() },
                LANE = new int[] { (int)SV.Get.Lane },
                PROJECTREGNO = new int[] { SV.Get.ProjectRegNo },
                ISDUAL = SV.Get.IsTwin ? 1 : 0,
            };
            socket.Send(msg.ToJson());
        }


        private void ReceiveRecipeListReq(string message)
        {
            var data = message.FrJson<RecipeListReq>();
            SendRecipeListRes(data, false);
        }
        private void SendRecipeListRes(RecipeListReq data, bool error)
        {
            var recipeList = GetJobList();

            var msg = new RecipeListRes()
            {
                KEYID = data.KEYID,
                COMMANDTYPE = "RES",
                MSG = data.MSG,
                RESULT = error ? 0 : 1,
                RECIPECOUNT = recipeList.Length,
                RECIPE = recipeList,
            };
            socket?.Send(msg.ToJson());

            SendBarcodeReadEvent("AAAAAA");
        }


        private void ReceiveRecipeChangeReq(string message)
        {
            var data = message.FrJson<RecipeChangeReq>();
            SV.Get.LotID = data.LOTID;
            SV.Get.ProjectRegNo = data.PROJECTREGNO;
            SV.Get.BoardSizeX = data.BOARDSIZEX;
            SV.Get.BoardSizeY = data.BOARDSIZEY;
            SV.Get.PlanQty = data.PLANQTY;
            SV.Set();

            JobChangeReceived?.Invoke(this, data.RECIPEID.GetFileNameNoExt());

            SendRecipeChangeRes(data, false);

        }
        private void SendRecipeChangeRes(RecipeChangeReq data, bool error, string reason = default)
        {
            var msg = new RecipeChangeRes()
            {
                KEYID = data.KEYID,
                COMMANDTYPE = "RES",
                MSG = data.MSG,
                LANE = SV.Get.Lane.ToInt(),
                PROJECTREGNO = data.PROJECTREGNO,
                RESULT = error ? 0 : 1,
                REASON = reason,
                RECIPEID = data.RECIPEID,
                LOTID = data.LOTID,
                BOARDSIZEX = data.BOARDSIZEX,
                BOARDSIZEY = data.BOARDSIZEY,
                PLANQTY = data.PLANQTY,

            };
            socket?.Send(msg.ToJson());
        }


        private void SendRecipeChangeStatusEvent(string jobname, bool error, string reason)
        {
            var msg = new RecipeChangeStatusEvent()
            {
                KEYID = $"EQP{SV.Get.EqNo}_{DateTime.Now:MMddHHmmssfff}",
                COMMANDTYPE = "EVENT",
                MSG = "RECIPE_CHANGE_STATUS",
                LANE = SV.Get.Lane.ToInt(),
                PROJECTREGNO = SV.Get.ProjectRegNo,
                RECIPEID = jobname.GetFileName(),
                LOTID = SV.Get.LotID,
                BOARDSIZEX = SV.Get.BoardSizeX,
                BOARDSIZEY = SV.Get.BoardSizeY,
                PLANQTY = SV.Get.PlanQty,
                RESULT = error ? 0 : 1,
                REASON = reason,
            };
            socket?.Send(msg.ToJson());
        }
        private void ReceiveRecipeChangeStatusAck(string message)
        {
            var received = message.FrJson<RecipeChangeStatusAck>();
        }


        // 현재 사양에서는 사용하지 않음. 스캐너를 사용하지 않는다. 변경 시 협의 필요.
        private void SendBarcodeReadEvent(string barcode)
        {
            var msg = new BarcodeReadEvent()
            {
                KEYID = $"EQP{SV.Get.EqNo}_{DateTime.Now:MMddHHmmssfff}",
                COMMANDTYPE = "EVENT",
                MSG = "BARCODE_READ",
                LANE = SV.Get.Lane.ToInt(),
                BARCODENAME = barcode,
            };
            socket?.Send(msg.ToJson());
        }
        private void ReceiveBarcodeReadAck(string message)
        {
            var received = message.FrJson<BarcodeReadAck>();

            if(received.RESULT == 0)
            {
                // ERROR
            }
            else if(received.RESULT == 1)
            {
                // continue production
            }
            else
            {
                // wait to change
            }
        }

        #endregion



        private RunType GetRunType()
        {
            if (pv.PcbExistsAll)
            {
                return RunType.RUN;
            }
            else if (pv.IsReflowStandby)
            {
                return RunType.IDLE;
            }
            else
            {
                return RunType.STOP;
            }
        }

        private string[] GetJobList()
        {
            if (string.IsNullOrEmpty(pv.JobFilePath))
                return default;

            var dirPath = pv.JobFilePath.GetDirName();
            if (!Directory.Exists(dirPath))
                return default;

            var recipeFiles = dirPath.GetFileNames();
            if (recipeFiles == null || recipeFiles.Length == 0)
                return default;

            return recipeFiles.Select(x => x.GetFileName()).ToArray();
        }


    }
}
