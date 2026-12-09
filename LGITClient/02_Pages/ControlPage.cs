using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using TsmReference;

namespace LgitClient
{
    public partial class ControlPage : UserControl
    {
        public event Action<string> NotifyMessage;

        protected virtual void OnNotifyMessage(string msg)
        {
            NotifyMessage?.Invoke(msg);
        }

        private Main _main;

        /// <summary>
        /// 버튼 연속 실행 방지용
        /// 0 = stop | 1 = start
        /// </summary>
        public bool? _gemStarted { get; set; }

        /// <summary>
        /// 버튼 연속 실행 방지용
        /// 0 = offline | 1 = local | 2 = remote
        /// </summary>
        public int _controlState { get; set; } = -1;

        private IMain _iMain;

        public ControlPage(Main main)
        {
            InitializeComponent();

            _main = main;
            _iMain = main;

            Visible = false;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (_gemStarted != true)
                {
                    OnNotifyMessage("Start 버튼을 눌렀습니다.");
                    OnNotifyMessage("섹잼 통신을 시작 합니다.");
                    _iMain.InitializeGemSocket();

                    _gemStarted = true;
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            try
            {
                if (_gemStarted != false)
                {
                    var dlg = new MsgBox("", "통신 연결을 중단하시겠습니까?", "예", "아니요");
                    var res = dlg.ShowDialog();
                    if (res == MsgBoxResult.B1)
                    {
                        OnNotifyMessage("섹잼 통신을 중단 합니다.");
                        _iMain.DisposeGemSocket();
                    }

                    _gemStarted = false;
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void btnOffline_Click(object sender, EventArgs e)
        {
            if (_controlState != 0)
            {
                _controlState = 0;
                OnNotifyMessage("OFFLINE 버튼을 눌렀습니다.");
                _main.StartOfflineRequestByOperator();
            } 
        }

        private void btnLocal_CheckedChanged(object sender, EventArgs e)
        {
            if(_controlState != 1)
            {
                _controlState = 1;
                OnNotifyMessage("ONLINE/LOCAL 버튼을 눌렀습니다.");
                _main.StartOnlineChangeByOperator(GEM2.ControlState.Local);
            }
        }

        private void btnRemote_CheckedChanged(object sender, EventArgs e)
        {
            if (_controlState != 2)
            {
                _controlState = 2;
                OnNotifyMessage("ONLINE/REMOTE 버튼을 눌렀습니다.");
                _main.StartOnlineChangeByOperator(GEM2.ControlState.Remote);
            }
        }

        private void btnLotId_Click(object sender, EventArgs e)
        {
            OnNotifyMessage("LOT ID 입력 버튼을 눌렀습니다.");
            _main.StartLotIdReading();
        }

        private void btnDownloadRecipe_Click(object sender, EventArgs e)
        {
            OnNotifyMessage("레시피 다운로드 버튼을 눌렀습니다.");
            _main.StartRecipeDownloadRequestByOperator();
        }

        private void btnUploadRecipe_Click(object sender, EventArgs e)
        {
            OnNotifyMessage("레시피 업로드 버튼을 눌렀습니다.");
            _main.StartUploadRecipeParamsByOperator();
        }

        private void btnTerminalMessageSend_Click(object sender, EventArgs e)
        {
            OnNotifyMessage("터미널 메시지 보내기 버튼을 눌렀습니다.");
            _main.StartTerminalMessageDisplayByOperator();
        }

        private void BtnTimeSyncRequest_Click(object sender, EventArgs e)
        {
            OnNotifyMessage("시간 동기화 요청 버튼을 눌렀습니다.");
            _main.StartTimeSyncRequestByOperator();
        }
    }
}
