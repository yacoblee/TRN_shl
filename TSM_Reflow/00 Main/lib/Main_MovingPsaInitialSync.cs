using System;
using System.Threading.Tasks;
using TSM_Reflow.ExternalPsa;
using TsmReference;

namespace TSM_Reflow
{
    public partial class Main
    {
        /// <summary>
        /// Moving PSA가 켜져 있으면 시작 시 저장된 연결 설정으로 현재 PSA 설정/운전 상태를 읽어
        /// 메뉴, 메인화면, Sol Valve 표시, 로그 값을 초기 동기화합니다.
        /// READ/DATA는 ESP_CSharp 쪽에서 쓰기 경로와 분리되어 있으므로 설정값을 덮지 않습니다.
        /// </summary>
        public void BeginSynchronizeMovingPsaInitialValues(string trigger)
        {
            Task.Run(delegate
            {
                try
                {
                    PsaExternalTimingSnapshot timing = ReadMovingPsaInitialTimingNow(trigger);
                    if (timing != null && timing.Success)
                    {
                        ApplyMovingPsaTimingSnapshotToUi(timing, trigger, true);
                        Debugs.Get.MMI.Info("[Moving PSA] Initial READ succeeded. Swing=" + timing.SwingTimeSec + ", Auto=" + timing.AutoMode + ", Standby=" + timing.StandbyMode + ", ReflowCtrl=" + timing.ReflowUnderControl);
                    }
                    else if (timing != null)
                    {
                        Debugs.Get.MMI.Info("[Moving PSA] Initial READ failed. " + timing.Code + ": " + timing.Message);
                    }

                    PsaExternalDataSnapshot data = ReadMovingPsaCurrentDataByPreferredRoute(trigger + " DATA");
                    if (data != null && data.Success)
                    {
                        ApplyMovingPsaDataSnapshotToUi(data, trigger + " DATA");
                        AppendMovingPsaLog(trigger + " DATA", "OK", data.Code, data.Message, BuildMovingPsaTimingFromPreferences(), (long)data.Elapsed.TotalMilliseconds, data);
                    }
                    else if (data != null)
                    {
                        AppendMovingPsaLog(trigger + " DATA", "FAIL", data.Code, data.Message, BuildMovingPsaTimingFromPreferences(), (long)data.Elapsed.TotalMilliseconds);
                    }
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                    AppendMovingPsaLog(trigger, "FAIL", ex.GetType().Name, ex.Message, BuildMovingPsaTimingFromPreferences(), 0);
                }
            });
        }

        public PsaExternalTimingSnapshot ReadMovingPsaInitialTimingNow(string trigger)
        {
            return ReadMovingPsaCurrentTimingByPreferredRoute(trigger);
        }
    }
}
