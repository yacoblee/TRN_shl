using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace LgitClient
{
    public partial class Main
    {
        private BarcodViewForm DlgBarcodeView;
        private IBCR _iBCR;

        #region SECS/GEM

        private PanelProcessingInfo GetPanelProcessingInfo(int inputCount, string panelID)
        {
            if (Pv.Get.CurrentLotInfo == null)
            {
                return new PanelProcessingInfo()
                {
                    SlotInfos = new List<SlotInfo>()
                    {
                        new SlotInfo()
                        {
                            SlotSeq = (byte)inputCount,
                            PanelID = panelID
                        }
                    }
                };
            }

            var info = new PanelProcessingInfo()
            {
                LotID = Pv.Get.CurrentLotInfo.LotId,
                LotRunningType = Pv.Get.CurrentLotInfo.LotRunningType,
                ProductID = Pv.Get.CurrentLotInfo.ProductId,
                RecipeID = Pv.Get.CurrentLotInfo.RecipeId,
                ProcessID = Pv.Get.CurrentLotInfo.ProcessId,
                ProcessSeq = Pv.Get.CurrentLotInfo.ProcessSeq,
                TotalQty = Pv.Get.CurrentLotInfo.TotalQty,
                ProcessingQty = Pv.Get.CurrentLotInfo.ProcessingQty,
                StartOrder = Pv.Get.CurrentLotInfo.StartOrder,
                StartFlag = Pv.Get.CurrentLotInfo.StartFlag,
                UserLotConfirmedResult = Pv.Get.CurrentLotInfo.UserLotConfirmedResult,
                EndFlag = Pv.Get.CurrentLotInfo.EndFlag,
            };

            info.SlotInfos.Add(new SlotInfo()
            {
                SlotSeq = (byte)inputCount,
                PanelID = panelID,
            });

            return info;
        }

        #endregion

        private void StartBCR()
        {
            Debugs.Get.LgitGm.Info();
            if (_iBCR == null)
            {
                if (Cfg.Get.BcrType == BCRTYPE.EUNIL)
                {
                    _iBCR = new BCR_250520.EunilBCR(this);
                }
                else
                {
                    _iBCR = new BCR_250520.CoMSBCR(this);
                }

                _iBCR.ConnectedChanged += _iBCR_ConnectedChanged;
                _iBCR.BarcodeChanged   += _iBCR_BarcodeChanged;
                _iBCR.BCRUsedChanged   += _iBCR_BCRUsedChanged;

                _iBCR.Start();
            }
        }

        private void StopBCR()
        {
            Debugs.Get.LgitGm.Info();
            if (_iBCR != null)
            {
                _iBCR.Stop();

                _iBCR.ConnectedChanged   -= _iBCR_ConnectedChanged;
                _iBCR.BarcodeChanged     -= _iBCR_BarcodeChanged;
                _iBCR.BCRUsedChanged     -= _iBCR_BCRUsedChanged;

                _iBCR.Dispose();
                _iBCR = null;
            }

            CloseDlgBarcodeView();
        }

        public void RestartBCR()
        {
            StopBCR();
            StartBCR();
        }

        private void OnBCRBarcodeChanged(string barcode)
        {
            Debugs.Get.LgitGm.Info(new { barcode });

            _LatestBcd = barcode;

            _LocalSocket?.Send(new LocalPacket(LocalPacketType.BarcodeChanged, barcode));

            ShowDlgBarcodeView(barcode);
        }

        private void SendBCRUsedChanged(bool used)
        {
            Debugs.Get.LgitGm.Info(new { used });
            _LocalSocket?.Send(new LocalPacket(LocalPacketType.BCRUsed, used));
        }

        public void ShowDialog_BcrSettings(BCRTYPE bcrType)
        {
            _iBCR?.ShowDialog_Settings();
        }

        private void ShowDlgBarcodeView(string barcode)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ShowDlgBarcodeView(barcode)));
                return;
            }

            Debugs.Get.LgitGm.Info(new { barcode });

            if (DlgBarcodeView == null)
            {
                DlgBarcodeView = new BarcodViewForm(true);
            }

            DlgBarcodeView.ChangeBarcode(barcode);

            if (!DlgBarcodeView.Visible)
            {
                DlgBarcodeView.Show(this);
            }
        }

        private void CloseDlgBarcodeView()
        {
            Debugs.Get.LgitGm.Info();

            if (DlgBarcodeView != null)
            {
                DlgBarcodeView.Close();
                DlgBarcodeView.Dispose();
                DlgBarcodeView = null;
            }
        }

        private void _iBCR_BarcodeChanged(object s, string barcode)
        {
            Debugs.Get.LgitGm.Info(new { barcode });
            OnBCRBarcodeChanged(barcode);
        }

        private void _iBCR_ConnectedChanged(object s, bool connected)
        {
            Debugs.Get.LgitGm.Info(new { connected });
        }

        private void _iBCR_BCRUsedChanged(object s, bool used)
        {
            Debugs.Get.LgitGm.Info(new { used });
            SendBCRUsedChanged(used);
        }
    }
}
