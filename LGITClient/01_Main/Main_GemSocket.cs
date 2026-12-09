using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Windows.Forms;

using TsmReference;

namespace LgitClient
{
    public partial class Main
    {
        public GEM2.ControlState GemSocketControlState => _gemSocket?.ControlState ?? GEM2.ControlState.Offline;

        private LgitGem _gemSocket;
        //private MessageForm _terminalMessage;


        public bool _gemSocketInitialized;


        public void InitializeGemSocket()
        {
            Debugs.Get.LgitGm.Info();

            if (_gemSocket == null)
            {
                _gemSocket = new LgitGem(this);
                _gemSocket.CommunicatedChanged += _gemSocket_CommunicatedChanged;
                _gemSocket.ConnectedChanged    += _gemSocket_ConnectedChanged;
                _gemSocket.ControlStateChanged += _gemSocket_ControlStateChanged;
                _gemSocket.Excepted            += _gemSocket_Excepted;
                _gemSocket.Start(); 
            }
        }

        public void DisposeGemSocket()
        {
            Debugs.Get.LgitGm.Info();
            if (_gemSocket != null)
            {
                _gemSocket.Stop();
                _gemSocket.CommunicatedChanged -= _gemSocket_CommunicatedChanged;
                _gemSocket.ConnectedChanged    -= _gemSocket_ConnectedChanged;
                _gemSocket.ControlStateChanged -= _gemSocket_ControlStateChanged;
                _gemSocket.Excepted            -= _gemSocket_Excepted;
                _gemSocket.Dispose();
                _gemSocket = null; 
            }
        }

        private void _gemSocket_Excepted(Exception ex)
        {
            Debugs.Get.LgitGm?.Error(ex);
        }

        private void _gemSocket_ControlStateChanged(object s, GEM2.ControlState controlState)
        {
            if (InvokeRequired)
            {
                Invoke(new TEvent<GEM2.ControlState>(_gemSocket_ControlStateChanged), s, controlState);
            }
            else
            {
                Debugs.Get.LgitGm.Info(new { controlState });
                switch (controlState)
                {
                    case GEM2.ControlState.Offline:
                        sttControlState.ChangeState(0, "OFFLINE");
                        break;
                    case GEM2.ControlState.Local:
                        sttControlState.ChangeState(2, "LOCAL");
                        break;
                    case GEM2.ControlState.Remote:
                        sttControlState.ChangeState(3, "REMOTE");
                        break;
                }
            }
        }

        private void _gemSocket_ConnectedChanged(object s, bool connected)
        {
            if (InvokeRequired)
            {
                Invoke(new TEvent<bool>(_gemSocket_ConnectedChanged), s, connected);
            }
            else
            {
                Debugs.Get.LgitGm.Info(new { connected });
                if (connected)
                {
                    lblConnected.ChangeState(3, "CONNECTED");
                }
                else
                {
                    lblConnected.ChangeState(0, "DISCONNECTED");
                }
            }
        }

        // 260730 jdh
        public bool InitializeFinished { get; set; } = false;

        private void _gemSocket_CommunicatedChanged(object s, bool communicated)
        {
            if (InvokeRequired)
            {
                Invoke(new TEvent<bool>(_gemSocket_CommunicatedChanged), s, communicated);
            }
            else
            {
                Debugs.Get.LgitGm.Info(new { communicated });
                if (communicated)
                {
                    lblCommunicated.ChangeState(3, "COMMUNICATED");
                    // 260730 jdh
                    InitializeFinished = true;
                }
                else
                {
                    lblCommunicated.ChangeState(0, "NOT COMMUNICATED");
                }
            }
        }
    }
}
