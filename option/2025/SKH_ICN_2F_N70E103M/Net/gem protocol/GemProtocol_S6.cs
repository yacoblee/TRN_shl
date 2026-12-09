using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace SKH_ICN_2F_N70E103M
{
    partial class GemProtocol
    {
        private void SendS6F11(Ceid ceid)
        {
            Debugs.Get.SKHICN2.Info(new { ceid });
            SendEventReport((int)ceid);
        }

        private void SendS6F11_EqpStatusChange()
        {
            Debugs.Get.SKHICN2.Info();

            if (_isAlarmed)
            {
                SendS6F11_EqpStatusChange(EEquipmentState.Down);
            }
            else
            {
                if (_rf.Pv.IsReflowStandby)
                {
                    SendS6F11_EqpStatusChange(EEquipmentState.Run);
                }
                else
                {
                    SendS6F11_EqpStatusChange(EEquipmentState.Idle);
                }
            }
        }

        public void SendS6F11_EqpStatusChange(EEquipmentState eqpStatus)
        {
            Debugs.Get.SKHICN2.Info(new { eqpStatus });

            if (_eqpStatus != eqpStatus)
            {
                _eqpStatus = eqpStatus;

                SetSvValue(Svid.EqpStatus, _eqpStatus.ToIntStr());
                SetSvValue(Svid.ControlStatus, _controlStatus.ToIntStr());
                SetSvValue(Svid.CurrentRecipeId, _rf.Pv.JobNameNoExt);
                SetSVValue_PcbIDList();

                SendS6F11(Ceid.EqpStatusChange);
            }
        }

        public void SendS6F11_ControlStatusChangeOffline()
        {
            Debugs.Get.SKHICN2.Info();
            if (_controlStatus != EControlState.Offline)
            {
                _controlStatus = EControlState.Offline;

                SetSvValue(Svid.EqpStatus, _eqpStatus.ToIntStr());
                SetSvValue(Svid.ControlStatus, _controlStatus.ToIntStr());
                SetSvValue(Svid.CurrentRecipeId, _rf.Pv.JobNameNoExt);
                SetSVValue_PcbIDList();

                SendS6F11(Ceid.ControlStatusChangeOffline);
            }
        }

        public void SendS6F11_ControlStatusChangeOnlineLocal()
        {
            Debugs.Get.SKHICN2.Info();
            if (_controlStatus != EControlState.Local)
            {
                _controlStatus = EControlState.Local;

                SetSvValue(Svid.EqpStatus, _eqpStatus.ToIntStr());
                SetSvValue(Svid.ControlStatus, _controlStatus.ToIntStr());
                SetSvValue(Svid.CurrentRecipeId, _rf.Pv.JobNameNoExt);
                SetSVValue_PcbIDList();

                SendS6F11(Ceid.ControlStatusChangeOnlineLocal);
            }
        }

        public void SendS6F11_ControlStatusChangeOnlineRemote()
        {
            Debugs.Get.SKHICN2.Info();
            if (_controlStatus != EControlState.Remote)
            {
                _controlStatus = EControlState.Remote;

                SetSvValue(Svid.EqpStatus, _eqpStatus.ToIntStr());
                SetSvValue(Svid.ControlStatus, _controlStatus.ToIntStr());
                SetSvValue(Svid.CurrentRecipeId, _rf.Pv.JobNameNoExt);
                SetSVValue_PcbIDList();

                SendS6F11(Ceid.ControlStatusChangeOnlineRemote);
            }
        }

        public void SendS6F11_AlarmSet(bool alcd, int alid, string altx)
        {
            Debugs.Get.SKHICN2.Info(new { alcd, alid, altx });

            SetSvValue(Svid.Alcd, alcd ? "134" : "0");
            SetSvValue(Svid.Alid, alid.ToString());
            SetSvValue(Svid.Altx, altx);
            SetSVValue_PcbIDList();

            SendS6F11(Ceid.AlarmSet);
        }

        public void SendS6F11_PcbLoad(int laneNo, string barcode, decimal cvw)
        {
            Debugs.Get.SKHICN2.Info(new { laneNo, barcode, cvw });
            

            SetSvValue(Svid.PcbId, barcode);
            SetSvValue(Svid.CurrentRecipeId, _rf.Pv.JobNameNoExt);
            SetSvValue(Svid.RailWidth, cvw.ToString("000.00"));
            SetSvValue(Svid.ControlStatus, _controlStatus.ToIntStr());
            SetSvValue(Svid.LaneNo, laneNo.ToString());

            SendS6F11(Ceid.PcbLoad);
        }

        public void SendS6F11_PcbUnload(int laneNo, string barcode, string lotId, string tactTime, string cycleTime)
        {
            Debugs.Get.SKHICN2.Info(new { laneNo, barcode, lotId, tactTime, cycleTime });

            SetSvValue(Svid.PcbId2, barcode);
            SetSvValue(Svid.LaneNo2, laneNo.ToString());
            SetSvValue(Svid.LotId, lotId);
            SetSvValue(Svid.TactTime, tactTime);
            SetSvValue(Svid.CycleTime, cycleTime);

            SendS6F11(Ceid.PcbUnload);
        }

        public void SendS6F11_PPSelect(string recipeName)
        {
            Debugs.Get.SKHICN2.Info(new { recipeName });
            SetSvValue(Svid.CurrentRecipeId, recipeName);

            SendS6F11(Ceid.PpSelect);
        }

        public void SendS6F11_KicUnload(string pcbId, string lotId, string kicDataTime)
        {
            Debugs.Get.SKHICN2.Info(new { pcbId, lotId, kicDataTime });

            SetSvValue(Svid.PcbId2, pcbId);
            SetSvValue(Svid.LotId, lotId);
            SetSvValue(Svid.KicDataTime, kicDataTime);

            // 1400~1419
            // 1500~1571

            SendS6F11(Ceid.KicUnload);
        }

        public void SendS6F11_RecipeSelect(string fileName)
        {
            Debugs.Get.SKHICN2.Info(new { fileName });

            SetSvValue(Svid.CurrentRecipeId, fileName);
            SetSvValue(Svid.SoftVer, CFG.Get.SoftRev);

            SendS6F11(Ceid.RecipeSelect);
        }

        public void SendS6F11_RecipeSave(string fileName)
        {
            Debugs.Get.SKHICN2.Info(new { fileName });

            SetSvValue(Svid.CurrentRecipeId, fileName);
            SetSvValue(Svid.SoftVer, CFG.Get.SoftRev);

            SendS6F11(Ceid.RecipeSave);
        }

        public void SendS6F11_RecipeCreate(string fileName)
        {
            Debugs.Get.SKHICN2.Info(new { fileName });

            SetSvValue(Svid.CurrentRecipeId, fileName);

            SendS6F11(Ceid.RecipeCreate);
        }

        public void SendS6F11_RecipeDelete(string fileName)
        {
            Debugs.Get.SKHICN2.Info(new { fileName });

            SetSvValue(Svid.CurrentRecipeId, fileName);

            SendS6F11(Ceid.RecipeDelete);
        }

        public void SendS6F11_RecipeRename(string fileName)
        {
            Debugs.Get.SKHICN2.Info(new { fileName });
            SetSvValue(Svid.CurrentRecipeId, fileName);

            SendS6F11(Ceid.RecipeRename);
        }
    }
}
