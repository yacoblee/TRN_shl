using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using NamkangControls;
using System.Runtime.InteropServices;
using System.IO;
using System.Collections;
using RTPM.Controls;
using System.Diagnostics;
using TsmReference;

namespace RTPM
{
    public partial class MainForm
    {
        private bool _mmiWasConnected;

        /// <summary>
        /// MMI(장비 화면)와 RTPM(PC 모니터링 프로그램) 간 소켓 연동 클라이언트를 초기화한다.
        /// </summary>
        /// <param name="showMMI">현재 MMI 실행 여부</param>
        private void InitializeMmiLinker(bool showMMI)
        {
            //프로그램 타입이 DUAL_REAR가 아닐때만 연동
            if (ProgramType != Program.DUAL_REAR_PROGRAMS)
            {
                mmiLinker = new RtpmMmiClient(NSocketUtils.TSM_RTPMS_NAME, showMMI);
                var currentLinker = mmiLinker;

                // MMI -> RTPM 방향(수신) 처리 핸들러 연결
                // 수신 데이터 파싱/상태 업데이트는 uiTcSensorDataView가 담당하는 구조
                currentLinker.SessionRead += (session, message) => MmiLinker_ClientRead(currentLinker, session, message);

                // 연결/해제 등 "연동 상태 변경"을 UI에 알리기 위한 이벤트 연결
                // 2026-09-16 ssy : 연결 콜백은 작업 스레드이므로 UI 통지는 메인 화면으로 넘긴다.
                // 이전 연결의 지연된 통지가 새 연결의 속도를 0으로 되돌리지 않도록 현재 소켓 상태를 다시 확인한다.
                currentLinker.ClientConnection += connected => MmiLinker_ClientConnection(currentLinker, connected);

                // 실제 소켓 연결 시작
                mmiLinker.Start();
            }
        }

        /// <summary>
        /// MMI 연동 소켓을 종료한다.
        ///  - 종료 직전에 SpecError(false)를 전송하여 "정상 상태"로 복귀시킨 뒤 Bye/Close를 보내는 패턴.
        ///  - mmiLinker = null 로 참조를 끊어 이후 Tick 재시작/송신을 막는다.
        /// </summary>
        private void DisposeMmiLinker()
        {
            if (mmiLinker != null)
            {
                mmiLinker.SendRTPMSpecError(false);
                //rtpmLog.Info( $"[RTPM -> MMI] {NSocketUtils.RTPM_SPEC_ERROR}0" );
                mmiLinker.SendClose();
                //rtpmLog.Info( $"[RTPM -> MMI] {NSocketUtils.CLIENT_BYE}" );
                mmiLinker = null;
            }
        }

        /// <summary>
        /// MMI 연동 상태를 주기적으로 확인하는 타이머 Tick.
        /// 
        /// - 연결이 끊겨있으면 Start()로 재연결을 시도한다(자동 재연결).
        /// - 연결 상태를 UI(Front/Rear 모두)에 통지하여 "MMI LINK" 표시/버튼 활성화 등에 반영한다.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MmiLinkTimer_Tick(object sender, EventArgs e)
        {
            if (mmiLinker != null)
            {
                // 연결이 끊어졌으면 재연결 시도
                if (!mmiLinker.IsConnected())
                {
                    mmiLinker.Start();
                }
                ApplyMmiLinkState(mmiLinker);
            }
        }

        // 2026-09-16 ssy : 부팅 순서가 달라도 연결이 완료되는 즉시 상태와 Sync 레시피를 갱신한다.
        // UI 핸들이 아직 준비되지 않았으면 기존 연결 확인 타이머에서 다시 처리한다.
        private void MmiLinker_ClientConnection(RtpmMmiClient source, bool connected)
        {
            if (source != mmiLinker || IsDisposed || Disposing || !IsHandleCreated)
                return;

            long session = source.SessionId;
            try
            {
                BeginInvoke(new Action(() =>
                {
                    if (source != mmiLinker || source.SessionId != session || IsDisposed || Disposing)
                        return;

                    // UI 처리가 밀린 사이 끊겼다 다시 연결된 경우에도 현재 Job을 한 번 더 요청한다.
                    if (connected && source.IsConnected() && Cfg.SetAutoChange)
                        isServerConnectionRequestJobName = true;

                    ApplyMmiLinkState(source);
                }));
            }
            catch (InvalidOperationException)
            {
                // 화면 종료 중에는 새 UI 작업을 예약하지 않는다.
            }
        }

        private void MmiLinker_ClientRead(RtpmMmiClient source, long session, string message)
        {
            if (source == null || source != mmiLinker || IsDisposed || Disposing || !IsHandleCreated)
                return;
            try
            {
                BeginInvoke(new Action(() =>
                {
                    if (source != mmiLinker || source.SessionId != session || !source.IsConnected()
                        || IsDisposed || Disposing) return;
                    uiTcSensorDataView.ProcessMmiMessage(message);
                    ApplyMmiLinkState(source);
                }));
            }
            catch (InvalidOperationException) { }
        }

        private void ApplyMmiLinkState(RtpmMmiClient source)
        {
            if (source == null || source != mmiLinker)
                return;

            bool connected = source.IsConnected();
            // 2026-09-16 ssy : 최초 탭 선택 때 MMI가 없었어도 요청을 버리지 않고 재연결 뒤 다시 보낸다.
            if (connected && !_mmiWasConnected && Cfg.SetAutoChange)
                isServerConnectionRequestJobName = true;
            _mmiWasConnected = connected;

            // 현재 연결 상태를 Front(Main) UI에 표시
            uiTcSensorDataView.NotifyMmiLinked(source.HasTelemetry);
            uiTcSensorDataView.NotifyMmiSpeedReceived(source.HasFrontSpeed);

            // 듀얼 구성일 경우 반대쪽 Main(Rear 등) UI에도 동일 상태 반영
            if (GetOtherMain() != null)
            {
                GetOtherMain().UiTcSensorDataView.NotifyMmiLinked(source.HasTelemetry);
                GetOtherMain().UiTcSensorDataView.NotifyMmiSpeedReceived(source.HasRearSpeed);
            }

            if (connected && isServerConnectionRequestJobName)
                Socket_SendRequestJobName();
        }

        /// <summary>
        /// MMI에 "현재 Job Name(레시피 이름)"을 요청한다.
        /// - MMI -> RTPM 수신 핸들러(ClientRead)에서 JOB_NAME 응답을 받아 표시/저장할 것으로 예상.
        /// </summary>
        public void Socket_SendRequestJobName()
        {
            // 2026-09-16 ssy : Sync를 끈 사용자의 현재 레시피는 유지하며, 미연결 요청은 다음 연결까지 보류한다.
            isServerConnectionRequestJobName = Cfg.SetAutoChange;
            var currentLinker = mmiLinker;
            if (!isServerConnectionRequestJobName || currentLinker == null || !currentLinker.IsConnected())
                return;

            currentLinker.Send(NSocketUtils.JOB_NAME);
            // 송신 도중 끊어진 경우에는 pending을 남겨 다음 연결에서 다시 시도한다.
            if (currentLinker == mmiLinker && currentLinker.IsConnected())
                isServerConnectionRequestJobName = false;
            //rtpmLog.Info( $"[RTPM -> MMI] {NSocketUtils.JOB_NAME}" );
        }

        /// <summary>      
        /// MMI와 연동될 경우 소켓 통신으로 RTPM_SPEC_ERROR/1, RTPM_SPEC_ERROR/0 에러를 보낸다.
        /// PLC 사용시 PLC(워드 152)에 "0001/0000" 기록
        /// </summary>
        /// <param name="error"></param>
        public void Socket_SendSpecError(bool error)
        {
            // Extra Sensor PLC 연동이 꺼져 있으면: MMI 소켓으로 직접 전송
            if (!UiSettingPage.ExtraSensorPlcEnabeld)
            {
                if (mmiLinker != null)
                {
                    mmiLinker.SendRTPMSpecError(error);
                    //rtpmLog.Info( $"[RTPM -> MMI] {NSocketUtils.RTPM_SPEC_ERROR + ( error ? "1" : "0" )}" );
                }
            }
            // Extra Sensor PLC 연동이 켜져 있으면: PLC 워드로 기록(장비/설비 신호로 연동)
            else
            {
                if (extraSensorPlcLinker != null)
                {
                    // 워드 152에 "0001"(에러) 또는 "0000"(정상) 기록
                    extraSensorPlcLinker.GetWriteMessage(new int[] { 152 }, new string[] { error ? "0001" : "0000" });
                }
            }
        }

        /// <summary>
        /// SPEC_IN / READY 상태를 PLC(ExtraSensorPlcLinker)로 기록한다.
        /// 
        /// - 워드 150, 151에 각각 READY, SPEC_IN 플래그를 0001/0000으로 기록한다.
        /// </summary>
        /// <param name="spec"></param>
        public void Socket_SendSpecInAndReady(int spec)
        {
            if (ExtraSensorPlcLinker != null)
            {
                ExtraSensorPlcLinker.GetWriteMessage(
                    new int[]
                    {
                        150,
                        151
                    },
                    new string[]
                    {
                        spec == RunProfile.ProfileDataView.READY   ? "0001" : "0000",
                        spec == RunProfile.ProfileDataView.SPEC_IN ? "0001" : "0000"
                    }
                );
            }
        }

        public void Socket_SendMessage_ProfilerInfo(string recipevals, List<double> temps)
        {
            if (mmiLinker != null && temps != null && temps.Count > 0)
            {
                string ret = recipevals + ",";
                for (int i = 0; i < temps.Count; i++)
                {
                    ret += temps[i] + (i != temps.Count - 1 ? "," : "");
                }
                mmiLinker.Send(NSocketUtils.RTPM_PROFILER + ret);

                // 인팩일렉스의 관리항목 전송.
            }
        }

        public void Socket_SendFDC1_RST(string recipevals)
        {
            if (mmiLinker == null)
                return;

            mmiLinker.Send(NSocketUtils.RTPM_FDC_RECIPE + recipevals);
            //rtpmLog.Info( $"[RTPM -> MMI] {NSocketUtils.RTPM_FDC_RECIPE + recipevals}" );
        }

        public void Socket_SendFDC1_SoakDwell(string recipevals)
        {
            if (mmiLinker == null)
                return;

            mmiLinker.Send(NSocketUtils.RTPM_FDC_RECIPE_SoakDwell + recipevals);
            //rtpmLog.Info( $"[RTPM -> MMI] {NSocketUtils.RTPM_FDC_RECIPE_SoakDwell + recipevals}" );
        }

        public void Socket_SendFDC1_RST_4Line(string recipevals)
        {
            if (mmiLinker == null)
                return;

            mmiLinker.Send(NSocketUtils.RTPM_FDC_RECIPE_SSEFLIP + recipevals);
            //rtpmLog.Info( $"[RTPM -> MMI] {NSocketUtils.RTPM_FDC_RECIPE_SSEFLIP + recipevals}" );
        }

        public void Socket_SendFDC1_SEN(string sensorTemps)
        {
            if (mmiLinker == null)
                return;

            mmiLinker.Send(NSocketUtils.RTPM_FDC_SENSOR + sensorTemps);
            //rtpmLog.Info( $"[RTPM -> MMI] {NSocketUtils.RTPM_FDC_SENSOR + sensorTemps}" );
        }

        public void Socket_SendFDC2_RCP(string data)
        {
            if (mmiLinker != null)
            {
                mmiLinker.Send(NSocketUtils.RTPM_FDC2_RCP + data);
                //rtpmLog.Info( $"[FDC2] \t\t RECIPE \t\t {data}" );
            }
        }

        public void Socket_SendFDC2_RST(string data)
        {
            if (mmiLinker != null)
            {
                mmiLinker.Send(NSocketUtils.RTPM_FDC2_RST + data);
                //rtpmLog.Info( $"[FDC2] \t\t RESULTs \t\t {data}" );
            }
        }

        public void Socket_SendFDC2_SEN(string data)
        {
            if (mmiLinker != null)
            {
                mmiLinker.Send(NSocketUtils.RTPM_FDC2_SEN + data);
                //rtpmLog.Info( $"[FDC2] \t\t SENSORs \t\t {data}" );
            }
        }

        public void Socket_SendFDC2_CH_PWI(string data)
        {
            if (mmiLinker != null)
            {
                mmiLinker.Send(NSocketUtils.RTPM_FDC2_CH_PWI + data);
                //rtpmLog.Info( $"[FDC2] \t\t PWIs \t\t {data}" );
            }
        }

        public void Socket_SendFDC2_JobName(string jobName)
        {
            if (mmiLinker != null)
            {
                mmiLinker.Send(NSocketUtils.RTPM_JOB_NAME + jobName);
                //rtpmLog.Info( $"[FDC2] \t\t Job Name \t\t {jobName}" );
            }
        }

        public void Socket_SendRTPM_SEN(string data)
        {
            if (mmiLinker != null)
            {
                mmiLinker.Send(NSocketUtils.RTPM_SEN + data);
            }
        }

        public void Socket_SendRTPM_SVs(string data)
        {
            if (mmiLinker != null)
            {
                mmiLinker.Send(NSocketUtils.RTPM_SVs + data);
            }
        }

        public void Socket_SendRTPM_CHs(string data)
        {
            if (mmiLinker != null)
            {
                mmiLinker.Send(NSocketUtils.RTPM_CHs + data);
            }
        }

        public void Socket_SendRTPM_TCs(string data)
        {
            if (mmiLinker != null)
            {
                mmiLinker.Send(NSocketUtils.RTPM_TCs + data);
            }
        }

    }
}
