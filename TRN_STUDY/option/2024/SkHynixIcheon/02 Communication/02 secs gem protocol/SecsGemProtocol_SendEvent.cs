using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace SkHynixIcheon
{
    partial class SecsGemProtocol
    {
        private void SendS6F1(Ceid ceid)
        {
            SendEventReport((int) ceid);
        }

        private void SendS6F1_EqpStatusChange()
        {
            if (_isAlarmed)
            {
                SendS6F1_EqpStatusChange(EEqpStatus.Down);
            }
            else
            {
                if (_rf.Pv.IsReflowStandby)
                {
                    SendS6F1_EqpStatusChange(EEqpStatus.Run);
                }
                else
                {
                    SendS6F1_EqpStatusChange(EEqpStatus.Idle);
                }
            }
        }

        public void SendS6F1_EqpStatusChange(EEqpStatus eqpStatus)
        {
            if (_eqpStatus != eqpStatus)
            {
                _eqpStatus = eqpStatus;

                SetSvValue(Svid.EqpStatus, _eqpStatus.ToIntStr());
                SetSvValue(Svid.ControlStatus, _controlStatus.ToIntStr());
                SetSvValue(Svid.CurrentRecipeId, _rf.Pv.JobNameNoExt);
                SetSVValue_PcbIDList();

                SendS6F1(Ceid.EqpStatusChange);
            }
        }

        public void SendS6F1_ControlStatusChangeOffline()
        {
            if (_controlStatus != EControlState.Offline)
            {
                _controlStatus = EControlState.Offline;

                SetSvValue(Svid.EqpStatus, _eqpStatus.ToIntStr());
                SetSvValue(Svid.ControlStatus, _controlStatus.ToIntStr());
                SetSvValue(Svid.CurrentRecipeId, _rf.Pv.JobNameNoExt);
                SetSVValue_PcbIDList();

                SendS6F1(Ceid.ControlStatusChangeOffline);
            }
        }

        public void SendS6F1_ControlStatusChangeOnlineLocal()
        {
            if (_controlStatus != EControlState.Local)
            {
                _controlStatus = EControlState.Local;

                SetSvValue(Svid.EqpStatus, _eqpStatus.ToIntStr());
                SetSvValue(Svid.ControlStatus, _controlStatus.ToIntStr());
                SetSvValue(Svid.CurrentRecipeId, _rf.Pv.JobNameNoExt);
                SetSVValue_PcbIDList();

                SendS6F1(Ceid.ControlStatusChangeOnlineLocal);
            }
        }

        public void SendS6F1_ControlStatusChangeOnlineRemote()
        {
            if (_controlStatus != EControlState.Remote)
            {
                _controlStatus = EControlState.Remote;

                SetSvValue(Svid.EqpStatus, _eqpStatus.ToIntStr());
                SetSvValue(Svid.ControlStatus, _controlStatus.ToIntStr());
                SetSvValue(Svid.CurrentRecipeId, _rf.Pv.JobNameNoExt);
                SetSVValue_PcbIDList();

                SendS6F1(Ceid.ControlStatusChangeOnlineRemote);
            }
        }

        public void SendS6F1_AlarmSet(bool alcd, int alid, string altx)
        {
            SetSvValue(Svid.Alcd, alcd ? "134" : "0");
            SetSvValue(Svid.Alid, alid.ToString());
            SetSvValue(Svid.Altx, altx);
            SetSVValue_PcbIDList();

            SendS6F1(Ceid.AlarmSet);
        }

        public void SendS6F1_PcbLoad(int laneNo, string barcode, decimal cvw)
        {
            SetSvValue(Svid.PcbId, barcode);
            SetSvValue(Svid.CurrentRecipeId, _rf.Pv.JobNameNoExt);
            SetSvValue(Svid.RailWidth, cvw.ToString("000.00"));
            SetSvValue(Svid.ControlStatus, _controlStatus.ToIntStr());
            SetSvValue(Svid.LaneNo, laneNo.ToString());

            SendS6F1(Ceid.PcbLoad);
        }

        public void SendS6F1_PcbUnload(int laneNo, string barcode, string lotId, string tactTime, string cycleTime)
        {
            SetSvValue(Svid.PcbId2, barcode);
            SetSvValue(Svid.LaneNo2, laneNo.ToString());
            SetSvValue(Svid.LotId, lotId);
            SetSvValue(Svid.TactTime, tactTime);
            SetSvValue(Svid.CycleTime, cycleTime);

            SendS6F1(Ceid.PcbUnload);
        }

        public void SendS6F1_PPSelect(string recipeName)
        {
            SetSvValue(Svid.CurrentRecipeId, recipeName);

            SendS6F1(Ceid.PpSelect);
        }

        public void SendS6F1_KicUnload(string pcbId, string lotId, string kicDataTime)
        {
            SetSvValue(Svid.PcbId2, pcbId);
            SetSvValue(Svid.LotId, lotId);
            SetSvValue(Svid.KicDataTime, kicDataTime);

            // 1400~1419
            // 1500~1571

            SendS6F1(Ceid.KicUnload);

        }

        public void SendS6F1_RecipeSelect(string fileName)
        {
            SetSvValue(Svid.SoftVer, CFG.Get.SoftRev);
            SetSvValue(Svid.CurrentRecipeId, fileName);

            SendS6F1(Ceid.RecipeSelect);
        }

        public void SendS6F1_RecipeSave(string fileName)
        {
            SetSvValue(Svid.SoftVer, CFG.Get.SoftRev);
            SetSvValue(Svid.CurrentRecipeId, fileName);

            SendS6F1(Ceid.RecipeSave);
        }

        public void SendS6F1_RecipeCreate(string fileName)
        {
            SetSvValue(Svid.SoftVer, CFG.Get.SoftRev);
            SetSvValue(Svid.CurrentRecipeId, fileName);

            SendS6F1(Ceid.RecipeCreate);
        }

        public void SendS6F1_RecipeDelete(string fileName)
        {
            SetSvValue(Svid.CurrentRecipeId, fileName);

            SendS6F1(Ceid.RecipeDelete);
        }

        public void SendS6F1_RecipeRename(string fileName)
        {
            SetSvValue(Svid.CurrentRecipeId, fileName);

            SendS6F1(Ceid.RecipeRename);
        }
    }
}
