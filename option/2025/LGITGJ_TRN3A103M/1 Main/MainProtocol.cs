using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;
using TsmTCP.Standard;

namespace LGITGJ_TRN3A103M
{
    using _3_UI;
    using _4_Message;

    public class MainProtocol
    {
        private ActiveSocket_1vs1 _scannerSocket;
        private ActiveSocket_1vs1 _mesSocket;
        private IRF _irf;
        private StateView _stateView;

        public MainProtocol(IRF irf)
        {
            Debugs.Get.LGITGJ.Info();

            _irf = irf;
            
            
        }

        public void Start()
        {
            Debugs.Get.LGITGJ.Info();

            StartStateView(true);
            StartScannerSocket(true);
            StartMesSocket(true);
        }

        public void Dispose()
        {
            Debugs.Get.LGITGJ.Info();


        }

        private void StartStateView(bool on)
        {
            Debugs.Get.LGITGJ.Info(on);

            if (on)
            {
                if (_stateView == null)
                {

                }
            }
            else
            {
                if (_stateView != null)
                {

                }
            }
        }

        private void StartScannerSocket(bool on)
        {
            Debugs.Get.LGITGJ.Info(on);

            if (on)
            {

            }
            else
            {

            }
        }

        private void StartMesSocket(bool on)
        {
            Debugs.Get.LGITGJ.Info(on);

            if (on)
            {
                if (_mesSocket == null)
                {
                    _mesSocket = new ActiveSocket_1vs1()
                    {
                        IP = SV.Get.MesIP,
                        PORT = SV.Get.MesPort.ToInt(),
                        STX = "",
                        ETX = "",
                        //EncodingType = ,
                    };
                    _mesSocket.Connected        += _mesSocket_Connected;
                    _mesSocket.MessageReceived  += _mesSocket_MessageReceived;
                    _mesSocket.MessageSent      += _mesSocket_MessageSent;
                    _mesSocket.ThrowException   += _mesSocket_ThrowException;
                    _mesSocket.Begin();
                }
            }
            else
            {
                if (_mesSocket != null)
                {
                    _mesSocket.Connected        -= _mesSocket_Connected;
                    _mesSocket.MessageReceived  -= _mesSocket_MessageReceived;
                    _mesSocket.MessageSent      -= _mesSocket_MessageSent;
                    _mesSocket.ThrowException   -= _mesSocket_ThrowException;
                    _mesSocket.Dispose();
                    _mesSocket = null;
                }
            }
        }

        private void _mesSocket_ThrowException(object s, Exception ex)
        {
            Debugs.Get.LGITGJ.Error(ex);
        }

        private void _mesSocket_MessageSent(object s, string msg)
        {
            Debugs.Get.LGITGJ.Info(msg);
        }

        private void _mesSocket_MessageReceived(object s, string msg)
        {
            Debugs.Get.LGITGJ.Info(msg);

            var split = msg.Split('|');

            switch (split[1])
            {
                case "MGSDNM":
                {
                    var mgs = new MGSDNM();
                    if (mgs.ParseMsg(split))
                    {

                    }
                }
                break;

                case "MGS111":
                {
                    var mgs = new MGS111();
                    if (mgs.ParseMsg(split))
                    {

                    }
                }
                break;

                case "MGS112":
                {
                    var mgs = new MGS112();
                    if (mgs.ParseMsg(split))
                    {
                        if (SV.Get.UseRecipeDownload)
                        {
                            SendMGR113();
                        }
                        else
                        {
                            if (!mgs[(int)MGS112.ID.IssueCode].IsNullOrEmpty())
                            {
                                SetAlarm($"{mgs[(int)MGS112.ID.IssueCode]}, {mgs[(int)MGS112.ID.IssueReason]}");
                                return;
                            } 
                        }
                    }
                }
                break;

                case "MGS113":
                {
                    var mgs = new MGS113();
                    if (mgs.ParseMsg(split))
                    {

                    }
                }
                break;

                case "MGS001":
                {
                    var mgs = new MGS001();
                    if (mgs.ParseMsg(split))
                    {

                    }
                }
                break;

                default:
                {
                    Debugs.Get.LGITGJ.Error($"Message ID is invalid. [{split[1]}]");
                }
                break;
            }
        }

        private void _mesSocket_Connected(object s, bool connected)
        {
            //_stateView.ChangeConnected(connected);
        }

        private void SetAlarm(string alarmText)
        {
            _irf.TriggerAlarm(alarmText);
        }

        private void SendMGRDNM()
        {

        }

        private void SendMGR111()
        {

        }

        private void SendMGR112()
        {

        }

        private void SendMGR113()
        {

        }

        private void SendMGR001()
        {
            //var mgr = new MGR001();
            //var msg = mgr.GetMsg();

            //_mesSocket.Send(msg);
        }
    }
}
