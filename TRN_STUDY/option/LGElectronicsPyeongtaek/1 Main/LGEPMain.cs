using LGEPyeongTaek._3_Dialog;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Drawing;

using TsmReference;

using TsmTCP.Standard;

using System.Threading.Tasks;

namespace LGEPyeongTaek
{
    public class LGEPMain
    {
        #region variables
        protected class ReservedRecipeInfo
        {
            public string RecipeName { get; set; }
            public string RequestNo { get; set; }

            public ReservedRecipeInfo(string recipeName, string requestNo)
            {
                RecipeName = recipeName;
                RequestNo = requestNo;
            }
        }

        private ToolStripMenuItem MnuMain;
        private ToolStripMenuItem MnuShowSettings;
        private ToolStripMenuItem MnuShowLogs;
        private StateViewForm FrmStateView;
        private RecipeChangeWaitingForm FrmRecipeChangeWaiting;

        private ActiveSocket_1vs1 _socket;
        private Form _owner;
        private System.Timers.Timer _S6F12_S6F13TimeoutTimer;
        private System.Timers.Timer _S6F13_S6F14TimeoutTimer;
        private System.Timers.Timer _S6F6SendingTimer; 
        private bool _IsS6F12_S6F13TimeoutOccurred;
        private ReservedRecipeInfo _CurrentRecipeInfo;
        private bool _IsSwitchRecipeInProgress;
        private IRF _irf;
        #endregion

        #region Main
        public LGEPMain(IRF irf)
        {
            Debugs.Get.LGEP.Info();

            _irf = irf;
            _irf.JobFileChangedByUser += RF_JobFileChanged;

            _owner = irf.MainForm;

            AddMenus();

            StartS6F12_S6F13TimeoutTimer();

            StartS6F13_S6F14TimeoutTimer();

            ShowStateViewForm();

            StartSocket();
        }

        public void Dispose()
        {
            Debugs.Get.LGEP.Info();

            _irf.WriteD1206_04_SmemaBlock(Lane.All, false);

            RemoveMenus();

            CloseStateViewForm();

            StopS6F12_S6F13TimeoutTimer();
            StopS6F13_S6F14TimeoutTimer();

            StopSocket();
        }

        public void Restart()
        {
            Debugs.Get.LGEP.Info();

            StopSocket();

            ResetS6F12_S6F13TimeoutTimer();

            ResetS6F13_S6F14TimeoutTimer();

            StartSocket();
        } 
        #endregion

        #region FrmStateView
        private void ShowStateViewForm()
        {
            Debugs.Get.LGEP.Info();

            FrmStateView = new StateViewForm();
            FrmStateView.Location = new Point(SV.Get.StateViewFormXPoint, SV.Get.StateViewFormYPoint);
            FrmStateView.Show(_owner);
        }

        private void CloseStateViewForm()
        {
            Debugs.Get.LGEP.Info();

            if (FrmStateView != null)
            {
                SV.Get.StateViewFormXPoint = FrmStateView.Location.X;
                SV.Get.StateViewFormYPoint = FrmStateView.Location.Y;
                SV.Set();

                FrmStateView.Close();
                FrmStateView.Dispose();
                FrmStateView = null;
            }
        }

        private void ChangeStateMessage(string message, Color bgc)
        {
            if (_owner.InvokeRequired)
            {
                _owner.Invoke(new Action(() => ChangeStateMessage(message, bgc)));
                return;
            }

            Debugs.Get.LGEP.Info();

            FrmStateView.SetMessage(message, bgc);
            if (bgc == Color.Maroon || bgc == Color.Goldenrod)
            {
                _irf.ShowAlarmMessageBox(message);
            }

            Logs.Get.LGEPyeongTaek?.Info(message);
        } 
        #endregion

        #region menu
        private void AddMenus()
        {
            Debugs.Get.LGEP.Info();

            if (MnuShowSettings == null)
            {
                MnuShowSettings = new ToolStripMenuItem("Settings");
                MnuShowSettings.Click += MenuShowSettings_Click;
            }

            if (MnuShowLogs == null)
            {
                MnuShowLogs = new ToolStripMenuItem("Logs");
                MnuShowLogs.Click += MenuShowLogs_Click;
            }

            if (MnuMain == null)
            {
                MnuMain = new ToolStripMenuItem("LGE Pyeongtaek");
                MnuMain.DropDownItems.Add(MnuShowSettings);
                MnuMain.DropDownItems.Add(MnuShowLogs);
                _irf.AddMenu(MnuMain);
            }
        }

        private void RemoveMenus()
        {
            Debugs.Get.LGEP.Info();

            if (MnuMain != null)
            {
                _irf.RemoveMenu(MnuMain);
                MnuMain.DropDownItems.Remove(MnuShowSettings);
                MnuMain.DropDownItems.Remove(MnuShowLogs);
                MnuMain.Dispose();
                MnuMain = null;
            }
            if (MnuShowSettings != null)
            {
                MnuShowSettings.Click -= MenuShowSettings_Click;
                MnuShowSettings.Dispose();
                MnuShowSettings = null;
            }
            if (MnuShowLogs != null)
            {
                MnuShowLogs.Click -= MenuShowLogs_Click;
                MnuShowLogs.Dispose();
                MnuShowLogs = null;
            }
        }

        private void MenuShowLogs_Click(object sender, EventArgs e)
        {
            if (_owner.InvokeRequired)
            {
                _owner.Invoke(new Action(() => MenuShowLogs_Click(sender, e)));
                return;
            }

            Debugs.Get.LGEP.Info(Logs.Get.LGEPyeongTaek.GetLogFilePath());

            if (File.Exists(Logs.Get.LGEPyeongTaek.GetLogFilePath()))
            {
                System.Diagnostics.Process.Start("baretail.exe", Logs.Get.LGEPyeongTaek.GetLogFilePath());
            }
            else
            {
                MessageBox.Show("Log file is NOT exist.", "TSM", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MenuShowSettings_Click(object sender, EventArgs e)
        {
            if (_owner.InvokeRequired)
            {
                _owner.Invoke(new Action(() => MenuShowSettings_Click(sender, e)));
                return;
            }

            Debugs.Get.LGEP.Info();

            var dlg = new SettingDialog();
            dlg.ShowDialog(_owner);
            dlg.Dispose();
            dlg = null;

            Logs.Get.LGEPyeongTaek?.Info($"설정이 다음과 같이 변경되었습니다. 통신을 재시작합니다.\r\n{JSON.ToJson(SV.Get)}");

            Restart();

        }
        #endregion

        #region S6F6SendingTimer : 250512
        private void StartS6F6SendingTimer()
        {
            Debugs.Get.LGEP.Info($"{SV.Get.CommunicationCheckIntervalSeconds}");

            if (_S6F6SendingTimer == null)
            {
                _S6F6SendingTimer = new System.Timers.Timer();
                _S6F6SendingTimer.AutoReset = true;
                _S6F6SendingTimer.Interval = (int)SV.Get.CommunicationCheckIntervalSeconds * 1000;
                _S6F6SendingTimer.Elapsed += S6F6SendingTimer_Elapsed;
                _S6F6SendingTimer.Start();
            }
        }

        private void StopS6F6SendingTimer()
        {
            Debugs.Get.LGEP.Info();

            if (_S6F6SendingTimer != null)
            {
                _S6F6SendingTimer.Stop();
                _S6F6SendingTimer.Elapsed -= S6F6SendingTimer_Elapsed;
                _S6F6SendingTimer.Dispose();
                _S6F6SendingTimer = null;
            }
        }

        private void S6F6SendingTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            Debugs.Get.LGEP.Info();

            var requestNo = $"{DateTime.Now:yyyyMMddHHmmssff}";

            ReplyS6F6_RecipeCheck(requestNo, _irf.Pv.JobNameNoExt, "OK", "communication check");

            ChangeStateMessage("[S6F5, RECIPE CHECK] OK." +
                $"\r\nRequest No = {requestNo}" +
                $"\r\nRecipe Name = {_irf.Pv.JobNameNoExt}", Color.DarkGreen);
        }
        #endregion

            #region socket
        private void StartSocket()
        {
            Debugs.Get.LGEP.Info($"{SV.Get.IP}:{SV.Get.Port}");

            _socket = new ActiveSocket_1vs1()
            {
                IP = SV.Get.IP,
                PORT = SV.Get.Port,
                EncodingType = Encoding.GetEncoding("ISO-8859-1"),
                STX = "",
                ETX = "",
            };
            _socket.Connected += _socket_Connected;
            _socket.MessageReceived += _socket_MessageReceived;
            _socket.MessageSent += _socket_MessageSent;
            _socket.ThrowException += _socket_ThrowException;
            _socket.Begin();
        }

        private void StopSocket()
        {
            Debugs.Get.LGEP.Info();

            if (_socket != null)
            {
                _socket.Dispose();
                _socket = null;
            }
        }

        private void _socket_Connected(object s, bool connected)
        {
            Debugs.Get.LGEP.Info($"{connected}");

            Logs.Get.LGEPyeongTaek?.Info(connected ? "연결이 완료되었습니다." : "연결이 해제되었습니다.");

            FrmStateView?.SetComState(connected);
            if (connected)
            {
                _irf.Notice("[LGEP] 연결을 성공했습니다.");

                StartS6F6SendingTimer();
            }
            else
            {
                _irf.Notice("[LGEP] 연결을 실패했습니다.");

                StopS6F6SendingTimer();
            }
        }

        private void _socket_MessageSent(object s, string message)
        {
            Debugs.Get.LGEP.Info(message);

            Logs.Get.LGEPyeongTaek?.Info($"다음 메시지가 발신됐습니다.\r\n{message}");
        }

        private void _socket_ThrowException(object s, Exception error)
        {
            Debugs.Get.LGEP.Error(error);

            Logs.Get.LGEPyeongTaek?.Info($"에러가 발생했습니다.\r\n{error.Message}\r\n{error.StackTrace}");
        }

        private void _socket_MessageReceived(object s, string message)
        {
            Debugs.Get.LGEP.Info(message);

            try
            {
                if (message.IsNullOrEmpty())
                {
                    ChangeStateMessage("빈 메시지가 수신됐습니다.", Color.Maroon);
                    return;
                }

                Logs.Get.LGEPyeongTaek?.Info($"다음 메시지가 수신됐습니다.\r\n{message}");

                if (message.Contains("\"RECIPECHECK\""))
                {
                    ReceiveS6F5_RecipeCheck(message);
                }
                else if (message.Contains("\"SWITCHRECIPE\""))
                {
                    ReceiveS6F11_SwitchRecipe(message);
                }
                else if (message.Contains("\"CHANGEDRECIPE\""))
                {
                    ReceiveS6F14_ChangedRecipe(message);
                }
                else if (message.Contains("\"JUDGEBOARD\""))
                {

                }
            }
            catch (Exception error)
            {
                Debugs.Get.LGEP.Error(error);
                Logs.Get.LGEPyeongTaek?.Info($"에러가 발생했습니다.\r\n{error.Message}\r\n{error.StackTrace}");
            }
        }
        #endregion

        #region recipe check : s6f5-s6f6
        private void ReceiveS6F5_RecipeCheck(string message)
        {
            Debugs.Get.LGEP.Info(message);

            var reply = XML.ToClass<SendRecipeCheck>(message);
            Logs.Get.LGEPyeongTaek?.Info($"[R] {reply?.ToJson()}");
            if (reply == null)
            {
                Debugs.Get.LGEP.Error("reply == null");

                var errMsg = $"[S6F5, SWITCH RECIPE] NG. Message format is invalid.\r\n{message}";
                ChangeStateMessage(errMsg, Color.Maroon);
                return;
            }

            if (_IsSwitchRecipeInProgress)
            {
                Debugs.Get.LGEP.Info("_IsSwitchRecipeInProgress");

                ReplyS6F6_RecipeCheck(reply.REQUESTNO, reply.RECIPENAME, "NG", "RequestNo_S6F14. Missing Message.");
                ChangeStateMessage($"[S6F5, RECIPE CHECK] NG. RequestNo_S6F14. Missing Message." +
                    $"\r\nRequest No = {reply.REQUESTNO}" +
                    $"\r\nRecipe Name = {reply.RECIPENAME}", Color.Maroon);
                _irf.WriteD1246_00_Buzzer(true);
                return;
            }

            if (reply.LINE != SV.Get.Line)
            {
                Debugs.Get.LGEP.Info("reply.LINE != SV.Get.Line");

                ReplyS6F6_RecipeCheck(reply.REQUESTNO, reply.RECIPENAME, "NG", "Line is different.");
                ChangeStateMessage("[S6F5, RECIPE CHECK] NG. Line is different." +
                    $"\r\nRequest No = {reply.REQUESTNO}" +
                    $"\r\nRecipe Name = {reply.RECIPENAME}", Color.Maroon);
                _irf.WriteD1246_00_Buzzer(true);
                return;
            }

            if (reply.LANE != SV.Get.Lane)
            {
                Debugs.Get.LGEP.Info("reply.LANE != SV.Get.Lane");

                ReplyS6F6_RecipeCheck(reply.REQUESTNO, reply.RECIPENAME, "NG", "Lane is different.");
                ChangeStateMessage("[S6F5, RECIPE CHECK] NG. Lane is different." +
                    $"\r\nRequest No = {reply.REQUESTNO}" +
                    $"\r\nRecipe Name = {reply.RECIPENAME}", Color.Maroon);
                _irf.WriteD1246_00_Buzzer(true);
                return;
            }

            if (reply.WORKPLACE != SV.Get.WorkPlace)
            {
                Debugs.Get.LGEP.Info("reply.WORKPLACE != SV.Get.WorkPlace");

                ReplyS6F6_RecipeCheck(reply.REQUESTNO, reply.RECIPENAME, "NG", "WorkPlace is different.");
                ChangeStateMessage("[S6F5, RECIPE CHECK] NG. Work Place is diffent." +
                    $"\r\nRequest No = {reply.REQUESTNO}" +
                    $"\r\nRecipe Name = {reply.RECIPENAME}", Color.Maroon);
                _irf.WriteD1246_00_Buzzer(true);
                return;
            }

            if (string.IsNullOrEmpty(reply.RECIPENAME))
            {
                Debugs.Get.LGEP.Info("string.IsNullOrEmpty(reply.RECIPENAME)");

                ReplyS6F6_RecipeCheck(reply.REQUESTNO, reply.RECIPENAME, "NG", "The recipe name is empty.");
                ChangeStateMessage("[S6F5, RECIPE CHECK] NG. The recipe name is empty." +
                    $"\r\nRequest No = {reply.REQUESTNO}" +
                    $"\r\nRecipe Name = {reply.RECIPENAME}", Color.Maroon);
                _irf.WriteD1246_00_Buzzer(true);
                return;
            }

            if (!RecipeExists(reply.RECIPENAME))
            {
                Debugs.Get.LGEP.Info("!RecipeExists(reply.RECIPENAME)");

                ReplyS6F6_RecipeCheck(reply.REQUESTNO, reply.RECIPENAME, "NG", "The recipe file does not exist.");
                ChangeStateMessage($"[S6F5, RECIPE CHECK] NG. The recipe file does not exist." +
                    $"\r\nRequest No = {reply.REQUESTNO}" +
                    $"\r\nRecipe Name = {reply.RECIPENAME}", Color.Maroon);
                _irf.WriteD1246_00_Buzzer(true);
                return;
            }

            ReplyS6F6_RecipeCheck(reply.REQUESTNO, reply.RECIPENAME, "OK");
            ChangeStateMessage("[S6F5, RECIPE CHECK] OK." +
                $"\r\nRequest No = {reply.REQUESTNO}" +
                $"\r\nRecipe Name = {reply.RECIPENAME}", Color.DarkGreen);
        }

        private void ReplyS6F6_RecipeCheck(string requestNo, string recipeName, string result, string error = " ")
        {
            Debugs.Get.LGEP.Info();

            var message = new ReplyRecipeCheck()
            {
                ID = "S6F6",
                NAME = "RECIPECHECK",
                REQUESTNO = requestNo,
                RECIPENAME = recipeName,
                LINE = SV.Get.Line,
                LANE = SV.Get.Lane,
                WORKPLACE = SV.Get.WorkPlace,
                RESULT = result,
                ERRORMESSAGE = error,
            };
            var msg = XML.ToString(message).Remove("<?", "?>").Trim();
            _socket.Send(msg);

            Debugs.Get.LGEP.Info(msg);
        }
        #endregion

        #region switch recipe : s6f11-s6f12
        private async void ReceiveS6F11_SwitchRecipe(string message)
        {
            Debugs.Get.LGEP.Info();

            var reply = XML.ToClass<SendSwitchRecipe>(message);

            Logs.Get.LGEPyeongTaek?.Info($"[R] {reply?.ToJson()}");
            if (reply == null)
            {
                Debugs.Get.LGEP.Error("if (reply == null)");

                ChangeStateMessage($"[S6F11, SWITCH RECIPE] NG. Message format is invalid." +
                    $"\r\n{message}", Color.Maroon);
                _irf.WriteD1246_00_Buzzer(true);
                return;
            }

            if (_IsSwitchRecipeInProgress)
            {
                Debugs.Get.LGEP.Error("if (_IsSwitchRecipeInProgress)");

                ReplyS6F12_SwitchRecipeResponse(reply.REQUESTNO, reply.RECIPENAME, "NG", "RequestNo_S6F14. Missing Message.");
                ChangeStateMessage("[S6F12, SWITCH RECIPE] NG. RequestNo_S6F14. Missing Message." +
                    $"\r\nRequest No = {reply.REQUESTNO}" +
                    $"\r\nRecipe Name = {reply.RECIPENAME}", Color.Maroon);
                _irf.WriteD1246_00_Buzzer(true);
                return;
            }
            if (reply.LINE != SV.Get.Line)
            {
                Debugs.Get.LGEP.Error("if (reply.LINE != SV.Get.Line)");

                ReplyS6F12_SwitchRecipeResponse(reply.REQUESTNO, reply.RECIPENAME, "NG", "Line is different.");
                ChangeStateMessage("[S6F12, SWITCH RECIPE] NG. Line is different." +
                    $"\r\nRequest No = {reply.REQUESTNO}" +
                    $"\r\nRecipe Name = {reply.RECIPENAME}", Color.Maroon);
                _irf.WriteD1246_00_Buzzer(true);
                return;
            }
            if (reply.LANE != SV.Get.Lane)
            {
                Debugs.Get.LGEP.Error("if (reply.LANE != SV.Get.Lane)");

                ReplyS6F12_SwitchRecipeResponse(reply.REQUESTNO, reply.RECIPENAME, "NG", "Lane is different.");
                ChangeStateMessage("[S6F12, SWITCH RECIPE] NG. Lane is different." +
                    $"\r\nRequest No = {reply.REQUESTNO}" +
                    $"\r\nRecipe Name = {reply.RECIPENAME}", Color.Maroon);
                _irf.WriteD1246_00_Buzzer(true);
                return;
            }
            if (reply.WORKPLACE != SV.Get.WorkPlace)
            {
                Debugs.Get.LGEP.Error("if (reply.WORKPLACE != SV.Get.WorkPlace)");

                ReplyS6F12_SwitchRecipeResponse(reply.REQUESTNO, reply.RECIPENAME, "NG", "WorkPlace is different.");
                ChangeStateMessage("[S6F12, SWITCH RECIPE] NG. WorkPlace is different." +
                    $"\r\nRequest No = {reply.REQUESTNO}" +
                    $"\r\nRecipe Name = {reply.RECIPENAME}", Color.Maroon);
                _irf.WriteD1246_00_Buzzer(true);
                return;
            }
            if (!RecipeExists(reply.RECIPENAME))
            {
                Debugs.Get.LGEP.Error("if (!RecipeExists(reply.RECIPENAME))");

                ReplyS6F12_SwitchRecipeResponse(reply.REQUESTNO, reply.RECIPENAME, "NG", "The recipe file does not exist.");
                ChangeStateMessage($"[S6F12, SWITCH RECIPE] NG. The recipe file does not exist." +
                    $"\r\nRequest No = {reply.REQUESTNO}" +
                    $"\r\nRecipe Name = {reply.RECIPENAME}", Color.Maroon);
                _irf.WriteD1246_00_Buzzer(true);
                return;
            }
            if (!SV.Get.UseJobChange)
            {
                Debugs.Get.LGEP.Error("if (!SV.Get.UseJobChange)");

                ReplyS6F12_SwitchRecipeResponse(reply.REQUESTNO, reply.RECIPENAME, "NG", "The recipe change is disabled.");
                ChangeStateMessage("[S6F12, SWITCH RECIPE] NG. The recipe change is disabled." +
                    $"\r\nRequest No = {reply.REQUESTNO}" +
                    $"\r\nRecipe Name = {reply.RECIPENAME}", Color.Maroon);
                _irf.WriteD1246_00_Buzzer(true);
                return;
            }
            if (reply.RECIPENAME == _irf.Pv.JobNameNoExt)
            {
                Debugs.Get.LGEP.Error("if (reply.RECIPENAME == _irf.Pv.JobNameNoExt)");

                ReplyS6F12_SwitchRecipeResponse(reply.REQUESTNO, reply.RECIPENAME, "OK");
                ChangeStateMessage($"[S6F12, SWITCH RECIPE] OK." +
                    $"\r\nRequest No = {reply.REQUESTNO}" +
                    $"\r\nRecipe Name = {reply.RECIPENAME}", Color.DarkGreen);

                _S6F12_S6F13TimeoutTimer.Stop();
                _CurrentRecipeInfo = new ReservedRecipeInfo(reply.RECIPENAME, reply.REQUESTNO);
                SendS6F13_ChangedRecipe(_CurrentRecipeInfo, true, true);
                _S6F13_S6F14TimeoutTimer.Start();
                ChangeStateMessage($"[S6F13, CHANGED RECIPE] OK. Recipe change completed." +
                $"\r\nRequest No = {reply.REQUESTNO}" +
                $"\r\nRecipe Name = {reply.RECIPENAME}", Color.DarkGreen);

                return;
            }

            ReplyS6F12_SwitchRecipeResponse(reply.REQUESTNO, reply.RECIPENAME, "OK");
            ChangeStateMessage($"[S6F12, SWITCH RECIPE] OK." +
                $"\r\nRequest No = {reply.REQUESTNO}" +
                $"\r\nRecipe Name = {reply.RECIPENAME}", Color.DarkGreen);

            _IsSwitchRecipeInProgress = true;
            _irf.WriteD1206_04_SmemaBlock(Lane.All, true);
            Debugs.Get.LGEP.Info("smema block = true.");

            _CurrentRecipeInfo = new ReservedRecipeInfo(reply.RECIPENAME, reply.REQUESTNO);

            _S6F12_S6F13TimeoutTimer.Stop();
            _S6F12_S6F13TimeoutTimer.Start();

            if (_irf.Pv.PcbExistsAll)
            {
                ShowChangeoverWaitingForm(true);
                while (_irf.Pv.PcbExistsAll && _S6F12_S6F13TimeoutTimer.Enabled)
                {
                    await Task.Delay(1000);
                }
                await Task.Delay(5000);
                ShowChangeoverWaitingForm(false);
            }

            if (_S6F12_S6F13TimeoutTimer.Enabled)
            {
                ChangeStateMessage($"레시피 변경 시작 [{_CurrentRecipeInfo.RecipeName}]", Color.DarkGreen);

                Debugs.Get.LGEP.Info("begin recipe change.");
                _irf.ChangeJob(_CurrentRecipeInfo.RecipeName);
                Debugs.Get.LGEP.Info("end recipe change.");

                _S6F12_S6F13TimeoutTimer.Stop();
                SendS6F13_ChangedRecipe(_CurrentRecipeInfo, true, true);
                _S6F13_S6F14TimeoutTimer.Start();

            }
        }

        private void ReplyS6F12_SwitchRecipeResponse(string requestNo, string recipeName, string result, string error = " ")
        {
            Debugs.Get.LGEP.Info();

            var message = new ReplySwitchRecipe()
            {
                ID = "S6F12",
                NAME = "SWITCHRECIPE",
                REQUESTNO = requestNo,
                RECIPENAME = recipeName,
                LINE = SV.Get.Line,
                LANE = SV.Get.Lane,
                WORKPLACE = SV.Get.WorkPlace,
                RESULT = result,
                ERRORMESSAGE = error,
            };
            var msg = XML.ToString(message).Remove("<?", "?>").Trim();
            _socket.Send(msg);

            Debugs.Get.LGEP.Info(msg);
        }
        #endregion

        #region changed recipe : s6f13-s6f14.
        private void SendS6F13_ChangedRecipe(ReservedRecipeInfo recipeInfo, bool result, bool isAutoChange, string error = " ")
        {
            Debugs.Get.LGEP.Info();

            var message = new SendChangedRecipe()
            {
                ID = "S6F13",
                NAME = "CHANGEDRECIPE",
                REQUESTNO = recipeInfo.RequestNo,
                RECIPENAME = recipeInfo.RecipeName,
                LINE = SV.Get.Line,
                LANE = SV.Get.Lane,
                WORKPLACE = SV.Get.WorkPlace,
                RESULT = result ? "OK" : "NG",
                AUTOCHANGE = isAutoChange ? "Y" : "N",
                ERRORMESSAGE = error,
            };
            var msg = XML.ToString(message).Remove("<?", "?>").Trim();
            _socket.Send(msg);

            Debugs.Get.LGEP.Info(msg);
        }

        private void ReceiveS6F14_ChangedRecipe(string message)
        {
            Debugs.Get.LGEP.Info();

            var reply = XML.ToClass<ReplyChangedRecipe>(message);
            Logs.Get.LGEPyeongTaek?.Info($"[R] {reply?.ToJson()}");

            if (reply == null)
            {
                Debugs.Get.LGEP.Error("if (reply == null)");

                ChangeStateMessage($"[S6F11, SWITCH RECIPE] NG. Message format is invalid." +
                    $"\r\n{message}", Color.Maroon);
                _irf.WriteD1246_00_Buzzer(true);
                return;
            }
            if (reply.LINE != SV.Get.Line)
            {
                Debugs.Get.LGEP.Error("if (reply.LINE != SV.Get.Line)");

                ChangeStateMessage("[S6F14, CHANGED RECIPE] NG. Line is different." +
                    $"\r\nRequest No = {reply.REQUESTNO}" +
                    $"\r\nRecipe Name = {reply.RECIPENAME}", Color.Maroon);
                _irf.WriteD1246_00_Buzzer(true);
                return;
            }
            if (reply.LANE != SV.Get.Lane)
            {
                Debugs.Get.LGEP.Error("if (reply.LANE != SV.Get.Lane)");

                ChangeStateMessage("[S6F14, CHANGED RECIPE] NG. Lane is different." +
                    $"\r\nRequest No = {reply.REQUESTNO}" +
                    $"\r\nRecipe Name = {reply.RECIPENAME}", Color.Maroon);
                _irf.WriteD1246_00_Buzzer(true);
                return;
            }
            if (reply.WORKPLACE != SV.Get.WorkPlace)
            {
                Debugs.Get.LGEP.Error("if (reply.WORKPLACE != SV.Get.WorkPlace)");

                ChangeStateMessage("[S6F14, CHANGED RECIPE] NG. WorkPlace is different." +
                    $"\r\nRequest No = {reply.REQUESTNO}" +
                    $"\r\nRecipe Name = {reply.RECIPENAME}", Color.Maroon);
                _irf.WriteD1246_00_Buzzer(true);
                return;
            }
            if (reply.REQUESTNO != _CurrentRecipeInfo.RequestNo)
            {
                Debugs.Get.LGEP.Error("if (reply.REQUESTNO != _CurrentRecipeInfo.RequestNo)");

                ChangeStateMessage("[S6F14, CHANGED RECIPE] NG. Request Number of S6F14 is different from S6F11~13." +
                    $"\r\nRequest No = {reply.REQUESTNO}" +
                    $"\r\nRecipe Name = {reply.RECIPENAME}", Color.Maroon);
                _irf.WriteD1246_00_Buzzer(true);
                return;
            }
            if (reply.RECIPENAME != _CurrentRecipeInfo.RecipeName)
            {
                Debugs.Get.LGEP.Error("if (reply.RECIPENAME != _CurrentRecipeInfo.RecipeName)");

                ChangeStateMessage("[S6F14, CHANGED RECIPE] NG. Request number of S6F14 is different from S6F11~13." +
                    $"\r\nRequest No = {reply.REQUESTNO}" +
                    $"\r\nRecipe Name = {reply.RECIPENAME}", Color.Maroon);
                _irf.WriteD1246_00_Buzzer(true);
                return;
            }


            if (_IsS6F12_S6F13TimeoutOccurred)
            {
                _IsS6F12_S6F13TimeoutOccurred = false;

                _S6F13_S6F14TimeoutTimer.Stop();
                _IsSwitchRecipeInProgress = false;
                _irf.WriteD1206_04_SmemaBlock(Lane.All, false);
                Debugs.Get.LGEP.Info("smemam block = false.");

                ChangeStateMessage("[S6F14, CHANGED RECIPE] NG. Recipe Change Timeout." +
                    $"\r\nRequest No = {reply.REQUESTNO}" +
                    $"\r\nRecipe Name = {reply.RECIPENAME}", Color.Maroon);
                _irf.WriteD1246_00_Buzzer(true);

                return;
            }

            _S6F13_S6F14TimeoutTimer.Stop();
            _IsSwitchRecipeInProgress = false;
            _irf.WriteD1206_04_SmemaBlock(Lane.All, false);
            Debugs.Get.LGEP.Info("smemam block = false.");

            ChangeStateMessage($"[S6F14, CHANGED RECIPE] OK. Recipe change completed." +
                $"\r\nRequest No = {reply.REQUESTNO}" +
                $"\r\nRecipe Name = {reply.RECIPENAME}", Color.DarkGreen);
        }
        #endregion

        #region s6F12-s6f13 timeout timer.
        private void StartS6F12_S6F13TimeoutTimer()
        {
            Debugs.Get.LGEP.Info($"{SV.Get.S6F12_S6F13Timeout}");

            _S6F12_S6F13TimeoutTimer = new System.Timers.Timer();
            _S6F12_S6F13TimeoutTimer.AutoReset = false;
            _S6F12_S6F13TimeoutTimer.Interval = SV.Get.S6F12_S6F13Timeout * 1000;
            _S6F12_S6F13TimeoutTimer.Elapsed += S6F12_S6F13TimeoutTimer_Elapsed;
        }

        private void StopS6F12_S6F13TimeoutTimer()
        {
            Debugs.Get.LGEP.Info();

            if (_S6F12_S6F13TimeoutTimer != null)
            {
                _S6F12_S6F13TimeoutTimer.Stop();
                _S6F12_S6F13TimeoutTimer.Elapsed -= S6F12_S6F13TimeoutTimer_Elapsed;
                _S6F12_S6F13TimeoutTimer.Dispose();
                _S6F12_S6F13TimeoutTimer = null;
            }
        }

        private void ResetS6F12_S6F13TimeoutTimer()
        {
            Debugs.Get.LGEP.Info();

            _S6F12_S6F13TimeoutTimer.Stop();
            _S6F12_S6F13TimeoutTimer.Interval = SV.Get.S6F12_S6F13Timeout * 1000;
        }

        private void S6F12_S6F13TimeoutTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            Debugs.Get.LGEP.Info();

            _IsS6F12_S6F13TimeoutOccurred = true;

            SendS6F13_ChangedRecipe(_CurrentRecipeInfo, false, true, "Recipe Change Timeout.");
            _S6F13_S6F14TimeoutTimer.Start();

            ChangeStateMessage($"[S6F13, CHANGED RECIPE] NG. Recipe Change Timeout." +
                $"\r\nRecipe Name = {_CurrentRecipeInfo.RecipeName}" +
                $"\r\nRequest No. = {_CurrentRecipeInfo.RequestNo}", Color.Maroon);
            _irf.WriteD1246_00_Buzzer(true);
        } 
        #endregion

        #region s6f13-s6f14 timeout timer.
        private void StartS6F13_S6F14TimeoutTimer()
        {
            Debugs.Get.LGEP.Info();

            _S6F13_S6F14TimeoutTimer = new System.Timers.Timer();
            _S6F13_S6F14TimeoutTimer.AutoReset = false;
            _S6F13_S6F14TimeoutTimer.Interval = SV.Get.S6F13_S6F14Timeout * 1000;
            _S6F13_S6F14TimeoutTimer.Elapsed += S6F13_S6F14TimeoutTimer_Elapsed;
        }

        private void StopS6F13_S6F14TimeoutTimer()
        {
            Debugs.Get.LGEP.Info();

            if (_S6F13_S6F14TimeoutTimer != null)
            {
                _S6F13_S6F14TimeoutTimer.Stop();
                _S6F13_S6F14TimeoutTimer.Elapsed -= S6F13_S6F14TimeoutTimer_Elapsed;
                _S6F13_S6F14TimeoutTimer.Dispose();
                _S6F13_S6F14TimeoutTimer = null;
            }
        }
        
        private void ResetS6F13_S6F14TimeoutTimer()
        {
            Debugs.Get.LGEP.Info();

            _S6F13_S6F14TimeoutTimer.Stop();
            _S6F13_S6F14TimeoutTimer.Interval = SV.Get.S6F13_S6F14Timeout * 1000;
        }

        private void S6F13_S6F14TimeoutTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            Debugs.Get.LGEP.Info();

            _IsSwitchRecipeInProgress = false;
            _irf.WriteD1206_04_SmemaBlock(Lane.All, false);

            ChangeStateMessage($"[S6F14, CHANGED RECIPE] NG. S6F14 Unreceived Timeout." +
                $"\r\nRequest No = " +
                $"\r\nRecipe Name = {_CurrentRecipeInfo.RecipeName}", Color.Maroon);
            _irf.WriteD1246_00_Buzzer(true);
        }
        #endregion

        #region recipe change.
        private void RF_JobFileChanged(object s, string filePath)
        {
            Debugs.Get.LGEP.Info();

            var jobName = filePath.GetFileNameNoExt();

            _CurrentRecipeInfo = new ReservedRecipeInfo(jobName, $"{DateTime.Now:yyyyMMddHHmmssff}");

            SendS6F13_ChangedRecipe(_CurrentRecipeInfo, true, false);
            _S6F13_S6F14TimeoutTimer.Start();

            ChangeStateMessage($"[S6F13, CHANGED RECIPE] OK. Operator Recipe Change." +
                $"\r\nRecipe Name = {_CurrentRecipeInfo.RecipeName}" +
                $"\r\nRequest No. = {_CurrentRecipeInfo.RequestNo}", Color.DarkGreen);
        }

        private void ShowChangeoverWaitingForm(bool show)
        {
            if (_owner.InvokeRequired)
            {
                _owner.Invoke(new Action(() => ShowChangeoverWaitingForm(show)));
                return;
            }

            Debugs.Get.LGEP.Info($"{show}");

            if (show)
            {
                if (FrmRecipeChangeWaiting == null)
                {
                    FrmRecipeChangeWaiting = new RecipeChangeWaitingForm();
                    FrmRecipeChangeWaiting.StartPosition = FormStartPosition.CenterParent;
                }
                if (!FrmRecipeChangeWaiting.Visible)
                    FrmRecipeChangeWaiting.Show(_owner);
                Logs.Get.LGEPyeongTaek?.Info($"레시피 변경 대기 시작!!!");
            }
            else
            {
                if (FrmRecipeChangeWaiting != null)
                {
                    FrmRecipeChangeWaiting.Close();
                    FrmRecipeChangeWaiting.Dispose();
                    FrmRecipeChangeWaiting = null;
                }
                Logs.Get.LGEPyeongTaek?.Info($"레시피 변경 대기 끝!!!");
            }
        }

        private bool RecipeExists(string recipeName)
        {
            Debugs.Get.LGEP.Info();

            return _irf.Pv.JobNames.Contains($"{recipeName}.tsm");
        }
        #endregion
    }
}
