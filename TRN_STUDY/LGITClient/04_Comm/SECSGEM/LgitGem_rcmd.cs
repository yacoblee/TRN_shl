using TsmReference;

namespace LgitClient
{
    public partial class LgitGem
    {
        private void InitializeRCMD()
        {
            try
            {
                ResetRCMD();

                AddRCMD("CTRLSTATE_CHG_REQ");
                AddRCMD("PP-SELECT");
                AddRCMD("START");
                AddRCMD("CANCEL");
                AddRCMD("PAUSE");
                AddRCMD("ABORT");
                AddRCMD("OP_CALL");
                AddRCMD("SETCODE_OFFLINE_REASON");
                AddRCMD("SETCODE_IDLE_REASON");
                AddRCMD("SETCODE_CANCEL_REASON");
                AddRCMD("SETCODE_PAUSE_REASON");
                AddRCMD("SETCODE_ABORT_REASON");

                AddRCMD("LOT_DELETE");
                AddRCMD("PQ_CHANGE");

                AddRCMD("IDLE_REASON_INPUT_REQUEST");

                RegisterRCMD();
            }
            catch (System.Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

    }
}
