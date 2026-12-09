using System;
using System.Globalization;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;
using TSM_Reflow.ExternalPsa;
using TsmReference;

namespace TSM_Reflow
{
    public partial class Main
    {
        private int _externalPsaBusy;

        private sealed class PsaSwingTiming
        {
            public int SettingIndex;
            public string Reason;

            public int SwingTimeSec;
            public int VentTimeSec;
            public int VentDelayTimeSec;
            public int EqTimeSec;
            public int SwingDelayTimeSec;

            public int SwingTimeRaw10;
            public int VentTimeRaw10;
            public int VentDelayTimeRaw10;
            public int EqTimeRaw10;
            public int SwingDelayTimeRaw10;

            // Eco PSA O2Level. 0 이하이면 TCP 패킷에 싣지 않고 Moving PSA의 기존 PPM 설정을 유지합니다.
            public int O2Ppm;
        }

        /// <summary>
        /// 기존 Main.cs의 WritePLC_PSASettings() 본문에서 호출할 공통 처리입니다.
        /// 내장 PSA(D234)와 Moving PSA(별도 LS PLC/별도 COM)를 같은 설정값 기준으로 분기합니다.
        /// </summary>
        /// <summary>
        /// 기존 Main.cs의 WritePLC_PSASettings() 본문에서 호출할 공통 처리입니다.
        /// 내장 PSA(D234)와 Moving PSA(TCP bridge/별도 COM)를 분리해서 처리합니다.
        ///
        /// 중요:
        /// - 내장 PSA는 기존 AirError fallback 정책을 유지할 수 있습니다.
        /// - Moving PSA는 현재 선택된 Eco PSA 값을 따라야 하므로 AirError fallback으로 9번 설정을 강제하지 않습니다.
        /// </summary>
        private void WritePLC_PSASettings_Core()
        {
            try
            {
                // 1. 내장 PSA: 기존 ChkUsePSA/PREF.Get().UsePSA 옵션이 켜진 경우에만 D234를 씁니다.
                PsaSwingTiming builtInTiming;
                if (PREF.Get().UsePSA && TryResolvePsaSwingTiming(out builtInTiming, true))
                {
                    WriteBuiltInPsaD234(builtInTiming);
                }

                // 2. Moving PSA: 별도 옵션이 켜진 경우에만 TCP bridge/별도 COM으로 전송합니다.
                //    Moving PSA는 선택된 Eco PSA 값을 그대로 적용해야 하므로 AirErrorFallback을 적용하지 않습니다.
                PsaSwingTiming movingPsaTiming;
                if (IsExternalPsaIntegrationEnabled() && TryResolvePsaSwingTiming(out movingPsaTiming, false))
                {
                    RequestExternalPsaSwingTimeApply(movingPsaTiming, "WritePLC_PSASettings");
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        /// <summary>
        /// 자동/수동 운전 전환이나 AirError 변경 시 PSA 설정 전송을 수행할지 판단합니다.
        /// 내장 PSA와 Moving PSA는 별도 옵션이며 동시에 사용할 수 있습니다.
        /// </summary>
        private bool ShouldApplyPsaSettingOnRunMode()
        {
            return PREF.Get().UsePSA || IsExternalPsaIntegrationEnabled();
        }

        /// <summary>
        /// Moving PSA 활성화 여부입니다.
        /// 이전 패치 호환을 위해 UseExternalPSA alias도 같은 backing field를 사용합니다.
        /// </summary>
        private bool IsExternalPsaIntegrationEnabled()
        {
            try
            {
                return PREF2.Get.UseMovingPSA;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Reflow의 PSA 설정값을 Swing/Vent/VentDelay/EQ/SwingDelay로 계산합니다.
        /// 내장 PSA는 기존 UsePSA 조건을 따르고,
        /// Moving PSA는 PREF2.Get.UseMovingPSA가 켜져 있으면 Eco PSA 체크에 묶이지 않습니다.
        /// </summary>
        /// <summary>
        /// 기존 호출부 호환용 overload 입니다.
        /// 기본값은 기존 동작과 동일하게 AirError fallback을 허용합니다.
        /// </summary>
        private bool TryResolvePsaSwingTiming(out PsaSwingTiming timing)
        {
            return TryResolvePsaSwingTiming(out timing, true);
        }

        /// <summary>
        /// Reflow의 PSA 설정값을 Swing/Vent/VentDelay/EQ/SwingDelay로 계산합니다.
        ///
        /// allowAirErrorFallback=true  : 내장 PSA용. AirError 시 기존 9번 fallback 허용.
        /// allowAirErrorFallback=false : Moving PSA용. 현재 선택된 Eco PSA 값을 그대로 사용.
        /// </summary>
        private bool TryResolvePsaSwingTiming(out PsaSwingTiming timing, bool allowAirErrorFallback)
        {
            timing = null;

            bool externalMode = IsExternalPsaIntegrationEnabled();

            if (PREF.Get().SetAirMode)
            {
                Debugs.Get.MMI.Info("[PSA] Skip timing resolve: SetAirMode=true.");
                return false;
            }

            if (!PREF.Get().UsePSA && !externalMode)
            {
                Debugs.Get.MMI.Info("[PSA] Skip timing resolve: built-in PSA=false and Moving PSA=false.");
                return false;
            }

            // 내장 PSA에서는 기존처럼 UsePSASettings를 요구한다.
            // 외장 PSA에서는 PSASettings 배열만 있으면 설정값을 읽어 전송할 수 있게 한다.
            if (!PREF.Get().UsePSASettings && !externalMode)
            {
                Debugs.Get.MMI.Info("[PSA] Skip timing resolve: UsePSASettings=false and Moving PSA=false.");
                return false;
            }

            if (!IsReflowN2ModeFromD39())
            {
                Debugs.Get.MMI.Info("[PSA] Skip timing resolve: D39Readonly[9] N2 mode is false.");
                return false;
            }

            var settings = PREF.Get().PSASettings;
            if (settings == null || settings.Length == 0)
            {
                Debugs.Get.MMI.Info("[PSA] Skip timing resolve: PSASettings is empty.");
                return false;
            }

            int selectedIndex = allowAirErrorFallback ? PREF.Get().PSASettingIndex : PREF2.Get.MovingPSASettingIndex;
            if (!allowAirErrorFallback && (selectedIndex < 0 || selectedIndex >= settings.Length))
            {
                selectedIndex = PREF.Get().PSASettingIndex;
            }
            int effectiveIndex = selectedIndex;
            string reason = "SelectedPSASetting";

            // 핵심 수정:
            // Moving PSA 전송에서는 allowAirErrorFallback=false로 호출하므로
            // AirError 때문에 9번 Eco PSA 설정으로 강제 덮이지 않습니다.
            if (allowAirErrorFallback && PV.Get.IsAirError && settings.Length > 9)
            {
                effectiveIndex = 9;
                reason = "AirErrorFallback";
            }

            if (effectiveIndex < 0 || effectiveIndex >= settings.Length)
            {
                Debugs.Get.MMI.Info(
                    "[PSA] Skip timing resolve: PSASettingIndex is out of range. " +
                    "SelectedIndex=" + selectedIndex + ", " +
                    "EffectiveIndex=" + effectiveIndex + ", " +
                    "Count=" + settings.Length);
                return false;
            }

            var selectedSetting = settings[effectiveIndex];

            int swingSec = selectedSetting.SwingTimeD234;
            if (swingSec <= 0)
            {
                Debugs.Get.MMI.Info("[PSA] Skip timing resolve: SwingTimeSec <= 0.");
                return false;
            }

            int o2Ppm = allowAirErrorFallback ? ToNonNegativeIntForExternalPsa(selectedSetting.O2Level) : 0;

            int ventDelayRaw10;
            int eqRaw10;
            int swingDelayRaw10;
            int ventDelaySec;
            int eqSec;
            int swingDelaySec;

            if (allowAirErrorFallback)
            {
                ventDelayRaw10 = GetBuiltInPsaRawOrDefault(2, PREF2.Get.ExternalPSAVentDelayTimeSec * 10);
                eqRaw10 = GetBuiltInPsaRawOrDefault(3, PREF2.Get.ExternalPSAEqTimeSec * 10);
                swingDelayRaw10 = GetBuiltInPsaRawOrDefault(4, PREF2.Get.ExternalPSASwingDelayTimeSec * 10);

                ventDelaySec = Raw10ToSeconds(ventDelayRaw10);
                eqSec = Raw10ToSeconds(eqRaw10);
                swingDelaySec = Raw10ToSeconds(swingDelayRaw10);
            }
            else
            {
                if (PREF2.Get.MovingPSASwingTimeSec > 0)
                {
                    swingSec = PREF2.Get.MovingPSASwingTimeSec;
                }
                o2Ppm = 0;

                ventDelaySec = PREF2.Get.MovingPSAVentDelayTimeSec;
                eqSec = PREF2.Get.MovingPSAEqTimeSec;
                swingDelaySec = PREF2.Get.MovingPSASwingDelayTimeSec;

                if (ventDelaySec < 0) ventDelaySec = 0;
                if (eqSec < 0) eqSec = 0;
                if (swingDelaySec < 0) swingDelaySec = 0;

                ventDelayRaw10 = ventDelaySec * 10;
                eqRaw10 = eqSec * 10;
                swingDelayRaw10 = swingDelaySec * 10;
            }

            int ventSec;
            if (!allowAirErrorFallback && !PREF2.Get.MovingPSAAutoCalculateVentTime)
            {
                ventSec = PREF2.Get.MovingPSAVentTimeSec;
            }
            else
            {
                ventSec = swingSec - ventDelaySec - eqSec - swingDelaySec;
            }
            if (ventSec < 0)
            {
                ventSec = 0;
            }

            timing = new PsaSwingTiming
            {
                SettingIndex = effectiveIndex,
                Reason = reason,

                SwingTimeSec = swingSec,
                VentTimeSec = ventSec,
                VentDelayTimeSec = ventDelaySec,
                EqTimeSec = eqSec,
                SwingDelayTimeSec = swingDelaySec,

                SwingTimeRaw10 = swingSec * 10,
                VentTimeRaw10 = ventSec * 10,
                VentDelayTimeRaw10 = ventDelayRaw10,
                EqTimeRaw10 = eqRaw10,
                SwingDelayTimeRaw10 = swingDelayRaw10,

                O2Ppm = o2Ppm
            };

            Debugs.Get.MMI.Info(
                "[PSA] Timing resolved. " +
                "External=" + externalMode + ", " +
                "AllowAirErrorFallback=" + allowAirErrorFallback + ", " +
                "SelectedIndex=" + selectedIndex + ", " +
                "EffectiveIndex=" + timing.SettingIndex + ", " +
                "Reason=" + timing.Reason + ", " +
                "IsAirError=" + PV.Get.IsAirError + ", " +
                "Swing=" + timing.SwingTimeSec + ", " +
                "Vent=" + timing.VentTimeSec + ", " +
                "VentDelay=" + timing.VentDelayTimeSec + ", " +
                "EQ=" + timing.EqTimeSec + ", " +
                "SwingDelay=" + timing.SwingDelayTimeSec);

            return true;
        }

        /// <summary>
        /// Eco PSA O2Level 값을 Moving PSA TCP 전송용 PPM 정수값으로 변환합니다.
        /// 0 이하는 미설정으로 보고 전송하지 않습니다.
        /// </summary>
        private static int ToNonNegativeIntForExternalPsa(object value)
        {
            try
            {
                if (value == null)
                {
                    return 0;
                }

                double d = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                if (double.IsNaN(d) || double.IsInfinity(d))
                {
                    return 0;
                }

                int v = (int)Math.Round(d, MidpointRounding.AwayFromZero);
                return v < 0 ? 0 : v;
            }
            catch
            {
                return 0;
            }
        }

        private bool IsReflowN2ModeFromD39()
        {
            try
            {
                return PV.Get.D39Readonly != null && PV.Get.D39Readonly.Length > 9 && PV.Get.D39Readonly[9];
            }
            catch
            {
                return false;
            }
        }

        private int GetBuiltInPsaRawOrDefault(int index, int defaultRaw10)
        {
            try
            {
                if (_D234_PSASwingTimes != null && _D234_PSASwingTimes.Length > index && _D234_PSASwingTimes[index] > 0)
                {
                    return _D234_PSASwingTimes[index];
                }
            }
            catch
            {
            }

            return defaultRaw10 < 0 ? 0 : defaultRaw10;
        }

        private static int Raw10ToSeconds(int raw10)
        {
            if (raw10 <= 0)
            {
                return 0;
            }

            return (int)Math.Round(raw10 * 0.1, MidpointRounding.AwayFromZero);
        }

        private void WriteBuiltInPsaD234(PsaSwingTiming timing)
        {
            if (timing == null)
            {
                return;
            }

            if (!PREF.Get().UsePSA)
            {
                return;
            }

            if (!_d42.IsBitOn(4))
            {
                return;
            }

            if (_plcPort == null)
            {
                return;
            }

            string d234_5Ch = string.Empty;
            d234_5Ch += timing.SwingTimeRaw10.ToHex();
            d234_5Ch += timing.VentTimeRaw10.ToHex();
            d234_5Ch += timing.VentDelayTimeRaw10.ToHex();
            d234_5Ch += timing.EqTimeRaw10.ToHex();
            d234_5Ch += timing.SwingDelayTimeRaw10.ToHex();

            _plcPort.Write(DM.D234_5CH_SV_PSASwingTime, d234_5Ch);

            Debugs.Get.MMI.Info(
                "[BuiltIn PSA] D234 write. " +
                "Index=" + timing.SettingIndex + ", " +
                "Reason=" + timing.Reason + ", " +
                "Swing=" + timing.SwingTimeSec + ", " +
                "Vent=" + timing.VentTimeSec + ", " +
                "VentDelay=" + timing.VentDelayTimeSec + ", " +
                "EQ=" + timing.EqTimeSec + ", " +
                "SwingDelay=" + timing.SwingDelayTimeSec);
        }

        private static bool IsMovingPsaAutoRunTrigger(string trigger)
        {
            // 이 함수의 의미는 "D0961/D0070 상태 진입 명령을 보낼 수 있는 트리거인가" 입니다.
            // 상태 명령은 호출 트리거만으로 바로 전송하지 않고, 호출 직전 READ 결과를 한 번 더 봅니다.
            //   - 현재 PSA가 Auto/Reflow 이면: 설정값만 전송하고 D0961/D0070은 절대 재전송하지 않음.
            //   - 현재 PSA가 Auto/Reflow 가 아니면: 설정 전송 후 D0961/D0070 진입 명령 전송.
            //
            // 이전 패치에서는 WritePLC_PSASettings 를 설정 전용으로 완전히 제외해서
            // Auto/Reflow 가 아닌 상태에서도 상태 bit 진입 명령이 막혔습니다.
            // 현장 요구는 "Auto/Reflow 중 재설정만 상태 명령 제외" 이므로 설정 전송도 후보에 포함합니다.
            return string.Equals(trigger, "AutoRun", StringComparison.OrdinalIgnoreCase)
                   || string.Equals(trigger, "ChangeAutoRun", StringComparison.OrdinalIgnoreCase)
                   || string.Equals(trigger, "WritePLC_PSASettings", StringComparison.OrdinalIgnoreCase)
                   || string.Equals(trigger, "Moving PSA Send", StringComparison.OrdinalIgnoreCase)
                   || string.Equals(trigger, "Moving PSA Confirm", StringComparison.OrdinalIgnoreCase);
        }

        private void RequestExternalPsaSwingTimeApply(PsaSwingTiming timing, string trigger)
        {
            if (timing == null)
            {
                return;
            }

            if (!IsExternalPsaIntegrationEnabled())
            {
                Debugs.Get.MMI.Info("[Moving PSA] Disabled. Skip Moving PSA write.");
                return;
            }

            // 자동운전 진입 시에는 Moving PSA 설정을 무조건 덮어씁니다.
            // ExternalPSAAutoSendOnPsaSettingChange 는 설정 변경 이벤트용 옵션이지,
            // Reflow AutoRun 때의 안전한 동기화까지 막으면 안 됩니다.
            bool isRunModeApply = IsMovingPsaAutoRunTrigger(trigger);

            if (!isRunModeApply && !PREF2.Get.ExternalPSAAutoSendOnPsaSettingChange)
            {
                Debugs.Get.MMI.Info("[Moving PSA] Auto send is disabled for non-run trigger. Skip background PSA setting write. Trigger=" + trigger);
                return;
            }

            if (Interlocked.Exchange(ref _externalPsaBusy, 1) == 1)
            {
                Debugs.Get.MMI.Info("[Moving PSA] Previous command is still running. Skip duplicated request.");
                return;
            }

            MovingPsa_UpdateTopLabels(timing.SwingTimeSec, 0);
            MovingPsa_NotifyCommandStarted(trigger);

            Task.Run(delegate
            {
                try
                {
                    PsaExternalSwingTimeResult result = ApplyExternalPsaSwingTimeByPreferredRoute(
                        timing.SwingTimeSec,
                        timing.VentTimeSec,
                        timing.VentDelayTimeSec,
                        timing.EqTimeSec,
                        timing.SwingDelayTimeSec,
                        0,
                        trigger);

                    string readBack = result.ReadBackSwingTimeSec.HasValue
                        ? result.ReadBackSwingTimeSec.Value.ToString()
                        : "NA";

                    MovingPsa_NotifyCommandCompleted(result);

                    Debugs.Get.MMI.Info(
                        "[Moving PSA] " +
                        "Trigger=" + trigger + ", " +
                        "Success=" + result.Success + ", " +
                        "Code=" + result.Code + ", " +
                        "Index=" + timing.SettingIndex + ", " +
                        "Reason=" + timing.Reason + ", " +
                        "Swing=" + timing.SwingTimeSec + ", " +
                        "Vent=" + timing.VentTimeSec + ", " +
                        "VentDelay=" + timing.VentDelayTimeSec + ", " +
                        "EQ=" + timing.EqTimeSec + ", " +
                        "SwingDelay=" + timing.SwingDelayTimeSec + ", " +
                        "ReadBack=" + readBack + ", " +
                        "ElapsedMs=" + result.Elapsed.TotalMilliseconds.ToString("0") + ", " +
                        "Message=" + result.Message);
                }
                catch (Exception ex)
                {
                    MovingPsa_NotifyCommandFailed(ex.Message);
                    Debugs.Get.MMI.Error(ex);
                }
                finally
                {
                    Interlocked.Exchange(ref _externalPsaBusy, 0);
                }
            });
        }

        public PsaExternalSwingTimeResult ApplyExternalPsaSwingTimeNow(
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec,
            string trigger)
        {
            return ApplyExternalPsaSwingTimeNow(
                swingTimeSec,
                ventTimeSec,
                ventDelayTimeSec,
                eqTimeSec,
                swingDelayTimeSec,
                0,
                trigger,
                null);
        }

        public PsaExternalSwingTimeResult ApplyExternalPsaSwingTimeNow(
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec,
            string trigger,
            bool? forceStatusCommand)
        {
            return ApplyExternalPsaSwingTimeNow(
                swingTimeSec,
                ventTimeSec,
                ventDelayTimeSec,
                eqTimeSec,
                swingDelayTimeSec,
                0,
                trigger,
                forceStatusCommand);
        }

        public PsaExternalSwingTimeResult ApplyExternalPsaSwingTimeNow(
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec,
            int o2Ppm,
            string trigger)
        {
            return ApplyExternalPsaSwingTimeNow(
                swingTimeSec,
                ventTimeSec,
                ventDelayTimeSec,
                eqTimeSec,
                swingDelayTimeSec,
                o2Ppm,
                trigger,
                null);
        }

        public PsaExternalSwingTimeResult ApplyExternalPsaSwingTimeNow(
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec,
            int o2Ppm,
            string trigger,
            bool? forceStatusCommand)
        {
            try
            {
                MovingPsa_UpdateTopLabels(swingTimeSec, o2Ppm);
                MovingPsa_NotifyCommandStarted(trigger);

                if (!IsExternalPsaIntegrationEnabled())
                {
                    PsaExternalSwingTimeResult disabledResult = PsaExternalSwingTimeResult.Fail(
                        "DISABLED",
                        "Moving PSA option is disabled.",
                        swingTimeSec,
                        ventTimeSec,
                        ventDelayTimeSec,
                        eqTimeSec,
                        swingDelayTimeSec,
                        TimeSpan.Zero);
                    MovingPsa_NotifyCommandCompleted(disabledResult);
                    return disabledResult;
                }

                PsaExternalSwingTimeResult result = ApplyExternalPsaSwingTimeByPreferredRoute(
                    swingTimeSec,
                    ventTimeSec,
                    ventDelayTimeSec,
                    eqTimeSec,
                    swingDelayTimeSec,
                    o2Ppm,
                    trigger,
                    forceStatusCommand);

                string readBack = result.ReadBackSwingTimeSec.HasValue
                    ? result.ReadBackSwingTimeSec.Value.ToString()
                    : "NA";

                MovingPsa_NotifyCommandCompleted(result);

                Debugs.Get.MMI.Info(
                    "[Moving PSA][Manual] " +
                    "Trigger=" + (trigger ?? "Manual") + ", " +
                    "Success=" + result.Success + ", " +
                    "Code=" + result.Code + ", " +
                    "Swing=" + swingTimeSec + ", " +
                    "Vent=" + ventTimeSec + ", " +
                    "VentDelay=" + ventDelayTimeSec + ", " +
                    "EQ=" + eqTimeSec + ", " +
                    "SwingDelay=" + swingDelayTimeSec + ", " +
                    "ReadBack=" + readBack + ", " +
                    "Message=" + result.Message);

                return result;
            }
            catch (Exception ex)
            {
                MovingPsa_NotifyCommandFailed(ex.Message);
                Debugs.Get.MMI.Error(ex);
                return PsaExternalSwingTimeResult.Fail(
                    ex.GetType().Name,
                    ex.Message,
                    swingTimeSec,
                    ventTimeSec,
                    ventDelayTimeSec,
                    eqTimeSec,
                    swingDelayTimeSec,
                    TimeSpan.Zero);
            }
        }

        private PsaExternalSwingTimeResult ApplyExternalPsaSwingTimeByPreferredRoute(
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec,
            int o2Ppm,
            string trigger)
        {
            return ApplyExternalPsaSwingTimeByPreferredRoute(
                swingTimeSec,
                ventTimeSec,
                ventDelayTimeSec,
                eqTimeSec,
                swingDelayTimeSec,
                o2Ppm,
                trigger,
                null);
        }

        private PsaExternalSwingTimeResult ApplyExternalPsaSwingTimeByPreferredRoute(
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec,
            int o2Ppm,
            string trigger,
            bool? forceStatusCommand)
        {
            int route = NormalizeExternalPsaTransferRoute(PREF2.Get.ExternalPSATransferRoute);

            // 기존 설정 파일 호환: 옛 빌드에서 route 가 0(Bridge only)으로 저장되어 있고
            // ExternalPSABridgeFirst=false 인 경우, 사용자가 직접 COM 전송을 의도한 것으로 보고 1(Direct COM only) 로 해석합니다.
            // 새 빌드는 기본 route=2(Bridge first + Direct COM fallback)로 저장되며,
            // 사용자는 PSA 탭의 콤보에서 명시적으로 선택할 수 있습니다.
            if (route == 0 && !PREF2.Get.ExternalPSABridgeFirst)
            {
                route = 1;
            }

            if (route == 0)
            {
                // TCP 선택 상태: ESP PSA bridge 를 우선 사용합니다.
                // bridge 가 끊긴 경우에는 저장된 COM 포트를 다시 열어 Direct COM으로 fallback 합니다.
                PsaExternalSwingTimeResult bridgeOnlyResult = ApplyExternalPsaSwingTimeBridgeOnly(
                    swingTimeSec,
                    ventTimeSec,
                    ventDelayTimeSec,
                    eqTimeSec,
                    swingDelayTimeSec,
                    o2Ppm,
                    trigger,
                    forceStatusCommand);

                if (bridgeOnlyResult != null && (bridgeOnlyResult.Success || !IsBridgeUnavailable(bridgeOnlyResult)))
                {
                    return bridgeOnlyResult;
                }

                Debugs.Get.MMI.Info(
                    "[Moving PSA] Route=TCP: bridge unavailable. Fallback to saved COM " +
                    (string.IsNullOrWhiteSpace(ResolveExternalPsaSelectedPortName()) ? "<not selected>" : ResolveExternalPsaSelectedPortName()) + ". " +
                    "Code=" + (bridgeOnlyResult == null ? "NULL" : bridgeOnlyResult.Code) + ", Message=" + (bridgeOnlyResult == null ? string.Empty : bridgeOnlyResult.Message));

                PsaExternalSwingTimeResult directFallbackResult = ApplyExternalPsaSwingTimeDirectCom(
                    swingTimeSec,
                    ventTimeSec,
                    ventDelayTimeSec,
                    eqTimeSec,
                    swingDelayTimeSec,
                    o2Ppm,
                    trigger,
                    forceStatusCommand);
                if (directFallbackResult != null && directFallbackResult.Success)
                {
                    SaveExternalPsaTransferRouteForAutoSwitch(1, "TCP bridge disconnected; direct COM fallback succeeded.");
                }
                return directFallbackResult;
            }

            if (route == 1)
            {
                // Direct COM 선택 상태: COM 포트가 다른 PSA 앱에 점유되어 있으면 TCP bridge로 자동 전환합니다.
                PsaExternalSwingTimeResult directResult = ApplyExternalPsaSwingTimeDirectCom(
                    swingTimeSec,
                    ventTimeSec,
                    ventDelayTimeSec,
                    eqTimeSec,
                    swingDelayTimeSec,
                    o2Ppm,
                    trigger,
                    forceStatusCommand);

                if (directResult != null && (directResult.Success || !ShouldTryBridgeAfterDirectComFailure(directResult)))
                {
                    return directResult;
                }

                Debugs.Get.MMI.Info(
                    "[Moving PSA] Route=Direct COM: COM unavailable, fallback to TCP bridge. " +
                    "Code=" + (directResult == null ? "NULL" : directResult.Code) + ", Message=" + (directResult == null ? string.Empty : directResult.Message));

                PsaExternalSwingTimeResult bridgeFallbackResult = ApplyExternalPsaSwingTimeBridgeOnly(
                    swingTimeSec,
                    ventTimeSec,
                    ventDelayTimeSec,
                    eqTimeSec,
                    swingDelayTimeSec,
                    o2Ppm,
                    trigger,
                    forceStatusCommand);
                if (bridgeFallbackResult != null && bridgeFallbackResult.Success)
                {
                    SaveExternalPsaTransferRouteForAutoSwitch(0, "Direct COM occupied; TCP bridge fallback succeeded.");
                }
                return bridgeFallbackResult;
            }

            // route == 2: Bridge first, then selected COM fallback only.
            //   RS-485 1선 환경에서 ESP_CSharp PSA 프로그램이 켜져 있으면 그쪽 TCP bridge 로 전송,
            //   꺼져 있으면 Reflow 가 직접 COM 을 열어 시간값만 전송합니다.
            PsaExternalSwingTimeResult bridgeResult = ApplyExternalPsaSwingTimeBridgeOnly(
                swingTimeSec,
                ventTimeSec,
                ventDelayTimeSec,
                eqTimeSec,
                swingDelayTimeSec,
                o2Ppm,
                trigger,
                forceStatusCommand);

            if (bridgeResult != null && bridgeResult.Success)
            {
                Debugs.Get.MMI.Info("[Moving PSA] Route=BridgeFirst: bridge succeeded. Trigger=" + trigger);
                return bridgeResult;
            }

            // Bridge 가 연결되어 통신했는데 실패 (예: PLC NAK / 내부 오류) 인 경우는 fallback 하지 않습니다.
            // 이유: Bridge 가 살아있다는 건 ESP_CSharp 가 COM 을 점유 중이므로 Direct COM fallback 은 PORT_OCCUPIED 가 됩니다.
            if (!IsBridgeUnavailable(bridgeResult))
            {
                Debugs.Get.MMI.Info(
                    "[Moving PSA] Route=BridgeFirst: bridge is running but request failed. Skip direct COM fallback (would collide on COM). " +
                    "Code=" + bridgeResult.Code + ", Message=" + bridgeResult.Message);
                return bridgeResult;
            }

            Debugs.Get.MMI.Info(
                "[Moving PSA] Route=BridgeFirst: bridge not running (" + (bridgeResult == null ? string.Empty : bridgeResult.Message) + "). " +
                "Fallback to direct COM on " + (string.IsNullOrWhiteSpace(ResolveExternalPsaSelectedPortName()) ? "<not selected>" : ResolveExternalPsaSelectedPortName()) + ".");
            PsaExternalSwingTimeResult bridgeFirstDirectResult = ApplyExternalPsaSwingTimeDirectCom(
                swingTimeSec,
                ventTimeSec,
                ventDelayTimeSec,
                eqTimeSec,
                swingDelayTimeSec,
                o2Ppm,
                trigger,
                forceStatusCommand);
            if (bridgeFirstDirectResult != null && bridgeFirstDirectResult.Success)
            {
                SaveExternalPsaTransferRouteForAutoSwitch(1, "Bridge-first TCP disconnected; direct COM fallback succeeded.");
            }
            return bridgeFirstDirectResult;
        }

        private void SaveExternalPsaTransferRouteForAutoSwitch(int route, string reason)
        {
            try
            {
                int normalized = NormalizeExternalPsaTransferRoute(route);
                if (PREF2.Get.ExternalPSATransferRoute == normalized)
                {
                    return;
                }

                PREF2.Get.ExternalPSATransferRoute = normalized;
                PREF2.Get.ExternalPSABridgeFirst = normalized != 1;
                PREF2.Set();
                Debugs.Get.MMI.Info("[Moving PSA] Auto-switched transfer route to " + normalized + ". " + reason);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private PsaExternalSwingTimeResult ApplyExternalPsaSwingTimeBridgeOnly(
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec,
            int o2Ppm,
            string trigger,
            bool? forceStatusCommand)
        {
            // 2026-05-19 변경: 옛 NamedPipe 클라이언트(ExternalPsaBridgeClient) 대신
            // TCP 클라이언트(ExternalPsaTcpBridgeClient) 를 사용합니다. 127.0.0.1 루프백 + 28765 기본 포트.
            // 사유: NamedPipe 가 디버거/세션/권한 이슈로 hang 잦았음.
            ExternalPsaTcpBridgeClient bridge = new ExternalPsaTcpBridgeClient(
                PREF2.Get.ExternalPSABridgeTcpPort,
                PREF2.Get.ExternalPSABridgeTimeoutMs);

            bool isAutoRunTrigger = IsMovingPsaAutoRunTrigger(trigger);
            bool requestAutoRunMode = false;

            if (forceStatusCommand.HasValue)
            {
                requestAutoRunMode = forceStatusCommand.Value;
                Debugs.Get.MMI.Info(
                    "[Moving PSA] Bridge apply mode decision. " +
                    "Trigger=" + trigger + ", ForceStatusCommand=" + forceStatusCommand.Value +
                    ", SendStatusCommand=" + requestAutoRunMode);
            }
            else if (isAutoRunTrigger)
            {
                PsaExternalTimingSnapshot beforeSnapshot = ReadMovingPsaBridgeTimingSnapshot(trigger);
                if (beforeSnapshot != null && beforeSnapshot.Success)
                {
                    bool alreadyAutoReflowCommandState = beforeSnapshot.AutoMode && beforeSnapshot.ReflowUnderControl;
                    requestAutoRunMode = !alreadyAutoReflowCommandState;
                    ApplyMovingPsaTimingSnapshotToUi(beforeSnapshot, trigger + " Before Apply", false);

                    Debugs.Get.MMI.Info(
                        "[Moving PSA] Bridge apply mode decision. " +
                        "Trigger=" + trigger + ", AutoRunTrigger=" + isAutoRunTrigger +
                        ", AlreadyAutoReflow=" + alreadyAutoReflowCommandState +
                        ", SendStatusCommand=" + requestAutoRunMode);
                }
                else
                {
                    Debugs.Get.MMI.Info(
                        "[Moving PSA] Bridge apply mode decision. " +
                        "Trigger=" + trigger + ", AutoRunTrigger=" + isAutoRunTrigger +
                        ", BeforeRead=FAIL, SendStatusCommand=False");
                }
            }
            else
            {
                Debugs.Get.MMI.Info(
                    "[Moving PSA] Bridge settings-only apply. Trigger=" + trigger +
                    ", SendStatusCommand=False");
            }

            PsaExternalSwingTimeResult bridgeResult = bridge.ApplySwingTime(
                swingTimeSec,
                ventTimeSec,
                ventDelayTimeSec,
                eqTimeSec,
                swingDelayTimeSec,
                o2Ppm,
                requestAutoRunMode);

            if (bridgeResult.Success)
            {
                Debugs.Get.MMI.Info("[Moving PSA] Sent through ESP_CSharp bridge. Trigger=" + trigger);
                RefreshMovingPsaDataAfterApply(trigger + " After Apply");
            }
            else
            {
                Debugs.Get.MMI.Info("[Moving PSA] Bridge send failed. Code=" + bridgeResult.Code + ", Message=" + bridgeResult.Message);
            }

            return bridgeResult;
        }

        private PsaExternalSwingTimeResult ApplyExternalPsaSwingTimeDirectCom(
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec,
            int o2Ppm,
            string trigger,
            bool? forceStatusCommand)
        {
            string portName = ResolveExternalPsaSelectedPortName();

            if (string.IsNullOrWhiteSpace(portName))
            {
                return PsaExternalSwingTimeResult.Fail(
                    "PORT_NOT_SELECTED",
                    "Moving PSA direct COM route is selected, but no valid selected COM port was found. Auto scan is disabled for safety.",
                    swingTimeSec,
                    ventTimeSec,
                    ventDelayTimeSec,
                    eqTimeSec,
                    swingDelayTimeSec,
                    TimeSpan.Zero);
            }

            PsaExternalSwingTimeSettings settings = CreateExternalPsaSettingsFromPref2(true, portName);
            bool isAutoRunTrigger = IsMovingPsaAutoRunTrigger(trigger);
            bool hasReliableBeforeState = false;
            bool alreadyAutoReflowCommandState = false;
            bool sendStatusCommand = false;

            if (forceStatusCommand.HasValue)
            {
                sendStatusCommand = forceStatusCommand.Value;
            }
            else if (isAutoRunTrigger)
            {
                PsaExternalTimingSnapshot beforeSnapshot = TryReadMovingPsaTimingForDirectApply(settings, trigger);
                if (beforeSnapshot != null && beforeSnapshot.Success)
                {
                    hasReliableBeforeState = true;
                    alreadyAutoReflowCommandState = beforeSnapshot.AutoMode && beforeSnapshot.ReflowUnderControl;
                    sendStatusCommand = !alreadyAutoReflowCommandState;
                }
            }

            settings.SendUpperCommunicationCommandAfterSettingWrite = sendStatusCommand;
            settings.SendAutomaticCommandAfterUpperCommunicationOn = sendStatusCommand;
            PsaExternalSwingTimeController controller = new PsaExternalSwingTimeController(settings);

            Debugs.Get.MMI.Info(
                "[Moving PSA] Direct selected COM apply. " +
                "Trigger=" + trigger + ", " +
                "Port=" + settings.PortName + ", " +
                "Station=" + settings.StationNo + ", " +
                "AutoRunTrigger=" + isAutoRunTrigger + ", " +
                "ForceStatusCommand=" + (forceStatusCommand.HasValue ? forceStatusCommand.Value.ToString() : "null") + ", " +
                "BeforeReadOk=" + hasReliableBeforeState + ", " +
                "AlreadyAutoReflow=" + alreadyAutoReflowCommandState + ", " +
                "SendStatusCommand=" + sendStatusCommand);

            PsaExternalSwingTimeResult result = controller.ApplySwingTime(
                swingTimeSec,
                ventTimeSec,
                ventDelayTimeSec,
                eqTimeSec,
                swingDelayTimeSec);
            if (result != null && result.Success)
            {
                RefreshMovingPsaDataAfterApply(trigger + " After Apply");
            }
            return result;
        }

        private PsaExternalTimingSnapshot ReadMovingPsaBridgeTimingSnapshot(string trigger)
        {
            try
            {
                ExternalPsaTcpBridgeReadClient readClient = new ExternalPsaTcpBridgeReadClient(
                    PREF2.Get.ExternalPSABridgeTcpPort,
                    PREF2.Get.ExternalPSABridgeTimeoutMs);

                PsaExternalTimingSnapshot snapshot = readClient.ReadCurrentTiming();
                if (snapshot != null && snapshot.Success)
                {
                    Debugs.Get.MMI.Info(
                        "[Moving PSA] Bridge READ before apply. " +
                        "Trigger=" + trigger + ", Auto=" + snapshot.AutoMode + ", Standby=" + snapshot.StandbyMode +
                        ", ReflowCtrl=" + snapshot.ReflowUnderControl + ", StatusWord=" + snapshot.StatusWord);
                }
                else if (snapshot != null)
                {
                    Debugs.Get.MMI.Info("[Moving PSA] Bridge READ before apply failed. Code=" + snapshot.Code + ", Message=" + snapshot.Message);
                }
                return snapshot;
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
                return PsaExternalTimingSnapshot.Fail(ex.GetType().Name, ex.Message, TimeSpan.Zero);
            }
        }

        private PsaExternalTimingSnapshot TryReadMovingPsaTimingForDirectApply(PsaExternalSwingTimeSettings settings, string trigger)
        {
            try
            {
                PsaExternalTimingReadController reader = new PsaExternalTimingReadController(settings);
                PsaExternalTimingSnapshot snapshot = reader.ReadCurrentTiming();
                if (snapshot != null && snapshot.Success)
                {
                    ApplyMovingPsaTimingSnapshotToUi(snapshot, trigger + " Before Apply", false);
                }
                return snapshot;
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
                return null;
            }
        }

        private PsaExternalDataSnapshot TryReadMovingPsaDataForDirectApply(PsaExternalSwingTimeSettings settings, string trigger)
        {
            try
            {
                PsaExternalDataReadController reader = new PsaExternalDataReadController(settings);
                PsaExternalDataSnapshot data = reader.ReadData();
                if (data != null && data.Success)
                {
                    ApplyMovingPsaDataSnapshotToUi(data, trigger + " Before Apply");
                }
                return data;
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
                return null;
            }
        }

        private static bool IsBridgeUnavailable(PsaExternalSwingTimeResult result)
        {
            return result == null ||
                   string.Equals(result.Code, ExternalPsaTcpBridgeClient.CodeBridgeNotRunning, StringComparison.OrdinalIgnoreCase);
        }

        private static bool ShouldTryBridgeAfterDirectComFailure(PsaExternalSwingTimeResult result)
        {
            if (result == null) return true;
            if (string.Equals(result.Code, "PORT_OCCUPIED", StringComparison.OrdinalIgnoreCase)) return true;
            if (string.Equals(result.Code, "PORT_NOT_SELECTED", StringComparison.OrdinalIgnoreCase)) return true;
            if (string.Equals(result.Code, "UnauthorizedAccessException", StringComparison.OrdinalIgnoreCase)) return true;
            if (string.Equals(result.Code, "IOException", StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        private string ResolveExternalPsaSelectedPortName()
        {
            string configured = PREF2.Get.ExternalPSAPortName;

            if (string.IsNullOrWhiteSpace(configured))
            {
                Debugs.Get.MMI.Info("[Moving PSA] Direct COM route is selected, but ExternalPSAPortName is empty.");
                return string.Empty;
            }

            string[] currentPorts = SerialPort.GetPortNames();
            for (int i = 0; i < currentPorts.Length; i++)
            {
                if (string.Equals(currentPorts[i], configured, StringComparison.OrdinalIgnoreCase))
                {
                    return configured;
                }
            }

            Debugs.Get.MMI.Info("[Moving PSA] Selected COM port is not available: " + configured + ". Auto scan is disabled.");
            return string.Empty;
        }

        private static int NormalizeExternalPsaTransferRoute(int route)
        {
            if (route < 0 || route > 2)
            {
                return 0;
            }
            return route;
        }

        private PsaExternalSwingTimeSettings CreateExternalPsaSettingsFromPref2()
        {
            return CreateExternalPsaSettingsFromPref2(IsExternalPsaIntegrationEnabled(), PREF2.Get.ExternalPSAPortName);
        }

        private PsaExternalSwingTimeSettings CreateExternalPsaSettingsFromPref2(bool enabled, string portName)
        {
            PsaExternalSwingTimeSettings settings = new PsaExternalSwingTimeSettings();

            settings.Enabled = enabled;
            settings.PortName = string.IsNullOrWhiteSpace(portName) ? PREF2.Get.ExternalPSAPortName : portName;
            settings.StationNo = NormalizeExternalPsaStationNo(PREF2.Get.ExternalPSAStationNo);

            // 시리얼 파라미터는 PREF2 에서 읽습니다.
            // 이전 빌드는 19200/8/Even/One 으로 하드코딩되어 있어
            // 현장 PSA PLC 가 None parity 로 세팅된 경우(ESP_CSharp 기본) 응답이 오지 않아
            // 값이 적용되지 않는 문제가 있었습니다.
            settings.BaudRate = ResolveBaudRateFromPref2(PREF2.Get.ExternalPSABaudRate);
            settings.DataBits = ResolveDataBitsFromPref2(PREF2.Get.ExternalPSADataBits);
            settings.Parity = ResolveParityFromPref2(PREF2.Get.ExternalPSAParity);
            settings.StopBits = ResolveStopBitsFromPref2(PREF2.Get.ExternalPSAStopBits);

            settings.TimeoutMs = PREF2.Get.ExternalPSATimeoutMs <= 0 ? 1500 : PREF2.Get.ExternalPSATimeoutMs;
            settings.RetryCount = PREF2.Get.ExternalPSARetryCount < 0 ? 0 : PREF2.Get.ExternalPSARetryCount;
            settings.InterFrameDelayMs = PREF2.Get.ExternalPSAInterFrameDelayMs <= 0 ? 30 : PREF2.Get.ExternalPSAInterFrameDelayMs;
            settings.CommandPulseMs = 150;

            // 상위 수신 영역 D3010~D3014. 기본은 실제 영역 직접 쓰기이므로 미러링은 OFF.
            settings.SwingTimeAddress = PREF2.Get.ExternalPSASwingTimeAddress;
            settings.VentTimeAddress = PREF2.Get.ExternalPSAVentTimeAddress;
            settings.VentDelayTimeAddress = PREF2.Get.ExternalPSAVentDelayTimeAddress;
            settings.EqTimeAddress = PREF2.Get.ExternalPSAEqTimeAddress;
            settings.SwingDelayTimeAddress = PREF2.Get.ExternalPSASwingDelayTimeAddress;

            // ============================================================
            // ESP_CSharp PSA "상위 통신 ON" 시퀀스 재현 (2026-05-18 정책 변경)
            // ============================================================
            // 작동 확인된 5/17 패키지 (LsPlcSerialClient.WriteUpperCommunicationOn) 의 설정 쓰기 범위를 사용합니다.
            //   - D0920~D0924 설정 블록에 sparse write
            //   - D3010~D3014 HMI 표시 영역 동기화
            //   - D0958 상위 Swing SV 후보 동기화
            //   - D0961/D0070 상태 명령은 현재 PSA가 Auto/Reflow가 아닐 때 AutoRun 진입용으로만 사용
            // 이미 Auto/Reflow 상태에서 D0961/D0070을 다시 쓰면 PSA 상태 bit가 풀릴 수 있으므로 기본은 settings-only 입니다.
            settings.UseUpperCommunicationSequence = true;
            settings.SettingBlockAddress = 920;          // D0920
            settings.UseSettingBlockBlockWrite = true;
            settings.UpperCommunicationAddress = 961;    // D0961
            settings.UpperCommunicationEnableValue = 2;
            settings.ExternalPsaTransferCommandValue = 2;
            settings.WriteExternalPsaTransferCommandBeforeUpperOn = false;
            settings.WriteUpperSetpointsBeforeUpperOn = true;        // D0958 = SwingTime
            settings.WriteExternalPsaHmiSetpointsBeforeUpperOn = true;  // D3010~D3014 HMI 표시 영역도 같이 동기화
            settings.PcCommandAddress = 70;              // D0070
            settings.PcCommandUpperCommunicationValue = 5;
            // Reflow가 AutoRun으로 들어갈 때 Moving PSA도 자동운전 상태가 되도록
            // 상위통신 ON 직후 D0070=1(Automatic)을 추가 전송합니다.
            // 설정 전송의 기본은 상태 bit를 건드리지 않는 settings-only 입니다.
            // AutoRun 진입 명령이 필요하고 현재 PSA가 Auto/Reflow가 아닐 때만 호출부에서 true로 바꿉니다.
            settings.SendUpperCommunicationCommandAfterSettingWrite = false;
            settings.SendAutomaticCommandAfterUpperCommunicationOn = false;
            settings.PcCommandAutomaticValue = 1;
            settings.AutomaticCommandDelayMs = 150;

            // 단위 정책: Reflow 사용자 입력은 초 단위이므로 모든 시간을 raw×10 으로 보냅니다.
            // 실장비 확인 결과(HMI 표시 비율):
            //   Swing 65 → 6.5,  Vent 57 → 5.7,  EQ 7 → 0.7,  N2 Upper Delay 10 → 1.0
            // 즉 PLC ladder 가 D0920 값을 ÷10 해서 사용하므로 Reflow 는 ×10 후 보내야 합니다.
            settings.ScaleAllTimingsByTimingValueScale = true;

            // D1000~D1004 직쓰기는 ESP_CSharp 와는 별개 경로(브리지 전용)이므로 기본은 OFF.
            // 위의 UseUpperCommunicationSequence 가 PLC 정식 경로로 값을 적용합니다.
            settings.UseActualTimingWrite = false;
            settings.ActualSwingTimeAddress = 1000;
            settings.ActualVentTimeAddress = 1001;
            settings.ActualVentDelayTimeAddress = 1002;
            settings.ActualEqTimeAddress = 1003;
            settings.ActualSwingDelayTimeAddress = 1004;

            // 상위 영역(D3010~) 별도 쓰기와 M bit pulse 는 사용하지 않습니다.
            settings.UseUpperTimingWrite = false;
            settings.UpperSwingSettingAddress = 958;     // D0958. UpperCommunicationSequence 에서 사용.
            settings.CommandAddress = PREF2.Get.ExternalPSACommandAddress;
            settings.CommandValue = ToUShort(PREF2.Get.ExternalPSACommandValue);
            settings.UseCommandWordPulse = false;
            settings.UseDataTransferBitPulse = false;
            settings.UseMBitCommandPulse = false;
            settings.DataTransferCommandBitAddress = 772;
            settings.SwingCommandBitAddress = 770;
            settings.SwingAckBitAddress = 781;

            // Read-back: D0920 (설정 블록 시작) 을 읽어서 사용자에게 표시.
            // 사용자가 PREF2.ExternalPSASwingReadBackAddress 를 다른 값으로 바꿔 두었다면 그 값을 우선합니다.
            settings.SwingReadBackAddress = PREF2.Get.ExternalPSASwingReadBackAddress <= 0
                ? 920
                : PREF2.Get.ExternalPSASwingReadBackAddress;

            settings.TimingValueScale = 10;
            // D0920 에는 raw×10 값(예: 650) 이 들어있으므로 사용자에게 보여줄 때 ÷10 해서 초로 환산합니다.
            // 실제 PLC TON 내부 동작 시간과 일치합니다.
            settings.ReadBackIsScaledRaw = true;

            return settings;
        }

        private static bool ShouldAutoSendExternalPsaOnPsaSettingChange()
        {
            return PREF2.Get.ExternalPSAAutoSendOnPsaSettingChange;
        }

        private static string NormalizeExternalPsaStationNo(int stationNo)
        {
            if (stationNo < 0)
            {
                stationNo = 0;
            }
            if (stationNo > 99)
            {
                stationNo = 99;
            }
            return stationNo.ToString("D2");
        }

        private static ushort ToUShort(int value)
        {
            if (value < 0)
            {
                return 0;
            }
            if (value > ushort.MaxValue)
            {
                return ushort.MaxValue;
            }
            return (ushort)value;
        }

        /// <summary>
        /// PREF2 의 BaudRate 정수값을 안전하게 정규화합니다. 알 수 없는 값은 기본 19200 으로 fallback.
        /// 일반적인 LS XGT Cnet 지원 baudrate 만 허용합니다.
        /// </summary>
        private static int ResolveBaudRateFromPref2(int baudRate)
        {
            switch (baudRate)
            {
                case 1200:
                case 2400:
                case 4800:
                case 9600:
                case 19200:
                case 38400:
                case 57600:
                case 115200:
                    return baudRate;
                default:
                    return 19200;
            }
        }

        private static int ResolveDataBitsFromPref2(int dataBits)
        {
            if (dataBits < 5 || dataBits > 8) return 8;
            return dataBits;
        }

        /// <summary>
        /// 0=None, 1=Odd, 2=Even, 3=Mark, 4=Space. 알 수 없는 값은 None.
        /// </summary>
        private static Parity ResolveParityFromPref2(int parity)
        {
            switch (parity)
            {
                case 0: return Parity.None;
                case 1: return Parity.Odd;
                case 2: return Parity.Even;
                case 3: return Parity.Mark;
                case 4: return Parity.Space;
                default: return Parity.None;
            }
        }

        /// <summary>
        /// 1=One, 2=Two, 3=OnePointFive. 알 수 없는 값은 One.
        /// 0(None) 은 의미가 없으므로 One 으로 매핑합니다.
        /// </summary>
        private static StopBits ResolveStopBitsFromPref2(int stopBits)
        {
            switch (stopBits)
            {
                case 1: return StopBits.One;
                case 2: return StopBits.Two;
                case 3: return StopBits.OnePointFive;
                default: return StopBits.One;
            }
        }
    }
}
