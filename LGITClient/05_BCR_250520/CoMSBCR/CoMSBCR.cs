using LgitClient._06_BCR_250520.CoMSBCR;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

using TsmReference;

namespace LgitClient.BCR_250520
{
    public class CoMSBCR : IBCR
    {
        public bool BCRUSed => CoMSBCRCfg.Get.UseBCR;

        public bool Connected { get; set; }
        public string Barcode { get; set; }
        public Point StateViewLocation => FrmStateView?.Location ?? new Point(0, 0);

        public event TEvent<string> BarcodeChanged;
        public event TEvent<bool> ConnectedChanged;
        public event TEvent<bool> BCRUsedChanged;

        private MitsubishiPLC.MCProtocol _plcSocket;
        private bool _R3780_BcdStandby;
        private bool _IsBcdProcessed;
        private ComsBcrStateViewer FrmStateView;

        private IMain _iMain;

        public CoMSBCR(IMain iMain)
        {
            Debugs.Get.LgitGmBCR.Info();

            _iMain = iMain;

            if (FrmStateView == null)
            {
                FrmStateView = new ComsBcrStateViewer();
                FrmStateView.Location = LocationCfg.Get.BCRStateViewLocation;
                FrmStateView.Show(_iMain.This); 
            }

            OnBCRUsedChanged(CoMSBCRCfg.Get.UseBCR);
        }
        public void Dispose()
        {
            Debugs.Get.LgitGmBCR.Info();

            if (FrmStateView != null)
            {
                LocationCfg.Get.BCRStateViewLocation = FrmStateView.Location;
                LocationCfg.Set();

                FrmStateView.Close();
                FrmStateView.Dispose();
                FrmStateView = null;
            }

            StopPlcSocket();
        }
        public void Start()
        {
            Debugs.Get.LgitGmBCR.Info();
            StartPlcSocket();
        }
        public void Stop()
        {
            Debugs.Get.LgitGmBCR.Info();
            StopPlcSocket();
        }
        public void ShowDialog_Settings()
        {
            Debugs.Get.LgitGmBCR.Info();

            var dlg = new ComsBcrSettingDialog();
            dlg.ShowDialog(_iMain.This);
            dlg.Dispose();

            WriteR3795_BCRUsed(CoMSBCRCfg.Get.UseBCR);

            OnBCRUsedChanged(CoMSBCRCfg.Get.UseBCR);
        }

        public void SetSMEMA(bool on)
        {
            FrmStateView?.SetSMEMA(on);
        }

        public void SetTrigger(bool on) { }

        protected bool OnConnectedChanged(bool connected)
        {
            var changed = false;
            if (Connected != connected)
            {
                changed = true;
                Debugs.Get.LgitGmBCR.Info(new {connected});
                Connected = connected;
                ConnectedChanged?.Invoke(this, connected);

                FrmStateView?.SetConnected(connected);
            }
            return changed;
        }
        protected void OnBarcodeChanged(string bcd)
        {
            if (!CoMSBCRCfg.Get.UseBCR)
            {
                bcd = "BCROFF";
            }

            Debugs.Get.LgitGmBCR.Info(new {bcd});
            Barcode = bcd;
            BarcodeChanged?.Invoke(this, bcd);
        }

        private void StartPlcSocket()
        {
            Debugs.Get.LgitGmBCR.Info(new {CoMSBCRCfg.Get.IPAddress, CoMSBCRCfg.Get.PortNo});

            if (_plcSocket == null)
            {
                _plcSocket = new MitsubishiPLC.MCProtocol();
                _plcSocket.IP = CoMSBCRCfg.Get.IPAddress;
                _plcSocket.Port = CoMSBCRCfg.Get.PortNo;
                _plcSocket.NetworkNo = CoMSBCRCfg.Get.NetworkNo;
                _plcSocket.PlcNo = CoMSBCRCfg.Get.PlcNo;
                _plcSocket.CpuTime = CoMSBCRCfg.Get.CpuTime;

                // BCR 사용 : 정상 : XXXXX, NG: FAIL, 미사용: BCROFF
                _plcSocket.AddMonitoringReadWordMessage("R*", 3760, 20);
                // 부착기->REFLOW DATA 전송 준비(0:미준비 / 1:준비완료)
                _plcSocket.AddMonitoringReadWordMessage("R*", 3780, 1);
                // 부착기->REFLOW BCR 사용 유무(0:미사용, 1: 사용)
                _plcSocket.AddMonitoringReadWordMessage("R*", 3785, 1);
                // R3790: REFLOW->부착기 DATA 전송 완료(0:미완료 / 1:완료)
                _plcSocket.AddMonitoringReadWordMessage("R*", 3790, 1);
                // R3795: REFLOW->부착기 BCR 사용 유무(0:미사용, 1: 사용)
                _plcSocket.AddMonitoringReadWordMessage("R*", 3795, 1);

                _plcSocket.ConnectedChanged += _plcSocket_ConnectedChanged;
                _plcSocket.DataReceived += _plcSocket_DataReceived;

                _plcSocket.Start();
            }
        }
        private void StopPlcSocket()
        {
            Debugs.Get.LgitGmBCR.Info();

            if (_plcSocket != null)
            {
                _plcSocket.Dispose();
                _plcSocket = null;
            }
        }
        private void _plcSocket_ConnectedChanged(object s, bool connected)
        {
            Debugs.Get.LgitGmBCR.Info(new{connected});

            OnConnectedChanged(connected);

            if (connected)
            {
                WriteR3795_BCRUsed(CoMSBCRCfg.Get.UseBCR);
            }
        }
        private void _plcSocket_DataReceived(object s, string code, int address, string value)
        {
            Debugs.Get.LgitGmBCR.Info(new {code, address, value});

            switch (address)
            {
                case 3760:
                    {
                        //BCR 사용 : 정상: XXXXX, NG: FAIL, 미사용: BCROFF
                        var bcd = "";
                        if (CoMSBCRCfg.Get.UseBCR)
                        {
                            bcd = value.AsciiWordToSwapString();
                            bcd = bcd.Replace("\0", "");
                            if (_R3780_BcdStandby)
                            {
                                if (!_IsBcdProcessed)
                                {
                                    _IsBcdProcessed = true;

                                    OnBarcodeChanged(bcd);
                                    WriteR3790_BCDReadCompleted(true);
                                    if (bcd == "FAIL")
                                    {
                                        MsgBox2.Show(_iMain.This, "BCD FAIL", "Barcode Reading NG!!!", TsmLangs.OK);
                                    }
                                }
                            }
                        }
                        
                        FrmStateView?.SetR3760_BCD(bcd);
                    }
                    break;

                case 3780:
                    {
                        // 부착기->REFLOW DATA 전송 준비(0:미준비 / 1:준비완료)
                        var isStandby = value.HexToInt() == 1;
                        if (_R3780_BcdStandby != isStandby)
                        {
                            _R3780_BcdStandby = isStandby;
                            if (_R3780_BcdStandby)
                            {
                                _IsBcdProcessed = false;
                            }
                            FrmStateView?.SetR3780(value == "0001");

                            if (!isStandby)
                            {
                                WriteR3790_BCDReadCompleted(false);
                            }
                        }
                    }
                    break;

                case 3785:
                    {
                        // 부착기->REFLOW BCR 사용 유무(0:미사용, 1: 사용)
                        FrmStateView?.SetR3785(value == "0001");
                    }
                    break;

                case 3790:
                    {
                        // REFLOW->부착기 DATA 전송 완료(0:미완료 / 1:완료)
                        FrmStateView?.SetR3790(value == "0001");
                    }
                    break;

                case 3795:
                    {
                        // REFLOW->부착기 BCR 사용 유무(0:미사용, 1: 사용)
                        FrmStateView?.SetR3795(value == "0001");
                    }
                    break;

                default:
                    break;
            }

        }
        private void WriteR3790_BCDReadCompleted(bool completed)
        {
            Debugs.Get.LgitGmBCR.Info(new {completed});
            _plcSocket.AddWriteWordMessage(MitsubishiPLC.MCProtocol.WR.WD, "R*", 3790, 1, completed.ToInt().ToHex());
        }
        private void WriteR3795_BCRUsed(bool used)
        {
            Debugs.Get.LgitGmBCR.Info(new {used});
            _plcSocket.AddWriteWordMessage(MitsubishiPLC.MCProtocol.WR.WD, "R*", 3795, 1, used.ToInt().ToHex());
        }


        protected virtual void OnBCRUsedChanged(bool used)
        {
            BCRUsedChanged?.Invoke(this, used);
        }
    }
}
