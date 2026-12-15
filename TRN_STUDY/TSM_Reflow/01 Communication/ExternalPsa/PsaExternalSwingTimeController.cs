using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace TSM_Reflow.ExternalPsa
{
    /// <summary>
    /// Reflow 레거시 PSA 옵션에서 외부 LS PSA PLC로 SwingTime 설정을 전송하는 단일 진입점입니다.
    ///
    /// 기본 경로는 HMI/PLC가 실제 설정값으로 보는 D1000~D1004 직접 쓰기입니다.
    /// 필요 시 D3010~D3014 상위 수신 영역 미러링과 M0772/M0770 pulse도 함께 사용할 수 있습니다.
    /// </summary>
    public sealed class PsaExternalSwingTimeController
    {
        private readonly PsaExternalSwingTimeSettings _settings;
        private int _busy;

        public PsaExternalSwingTimeController(PsaExternalSwingTimeSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException("settings");
            }

            _settings = settings;
        }

        public Task<PsaExternalSwingTimeResult> ApplySwingTimeAsync(
            int swingTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec)
        {
            return Task.Run(delegate
            {
                return ApplySwingTime(swingTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec);
            });
        }

        public Task<PsaExternalSwingTimeResult> ApplySwingTimeAsync(
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec)
        {
            return Task.Run(delegate
            {
                return ApplySwingTime(swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec);
            });
        }

        public PsaExternalSwingTimeResult ApplySwingTime(
            int swingTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec)
        {
            int ventTimeSec = swingTimeSec - ventDelayTimeSec - eqTimeSec - swingDelayTimeSec;
            if (ventTimeSec < 0)
            {
                ventTimeSec = 0;
            }

            return ApplySwingTime(swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec);
        }

        public PsaExternalSwingTimeResult ApplySwingTime(
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec)
        {
            int scale = _settings == null || _settings.TimingValueScale <= 0 ? 1 : _settings.TimingValueScale;
            return ApplySwingTime(swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec, scale);
        }

        public PsaExternalSwingTimeResult ApplySwingTime(
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec,
            int timingValueScale)
        {
            Stopwatch sw = Stopwatch.StartNew();

            if (!_settings.Enabled)
            {
                return PsaExternalSwingTimeResult.Fail(
                    "DISABLED",
                    "External PSA option is disabled.",
                    swingTimeSec,
                    ventTimeSec,
                    ventDelayTimeSec,
                    eqTimeSec,
                    swingDelayTimeSec,
                    sw.Elapsed);
            }

            if (Interlocked.Exchange(ref _busy, 1) == 1)
            {
                return PsaExternalSwingTimeResult.Fail(
                    "BUSY",
                    "Previous external PSA command is still running.",
                    swingTimeSec,
                    ventTimeSec,
                    ventDelayTimeSec,
                    eqTimeSec,
                    swingDelayTimeSec,
                    sw.Elapsed);
            }

            try
            {
                if (ventTimeSec < 0)
                {
                    ventTimeSec = 0;
                }

                int retryCount = Math.Max(0, _settings.RetryCount);
                Exception lastException = null;

                for (int attempt = 0; attempt <= retryCount; attempt++)
                {
                    try
                    {
                        using (PsaExternalLsCnetClient client = new PsaExternalLsCnetClient(_settings))
                        {
                            client.Open();

                            // 1) ESP_CSharp PSA 의 "상위 통신 ON" 시퀀스 재현.
                            //    실장비에서 PLC 가 값을 실제로 받아들이는 검증된 경로입니다.
                            //    UseUpperCommunicationSequence=true 일 때 이 경로를 사용하고,
                            //    그렇지 않으면 기존 D1000~ 직쓰기 경로(UseActualTimingWrite) 만 사용합니다.
                            if (_settings.UseUpperCommunicationSequence)
                            {
                                ApplyUpperCommunicationSequence(client, swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec);
                            }

                            if (_settings.UseActualTimingWrite)
                            {
                                WriteActualTimingWords(client, swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec);
                            }

                            if (_settings.UseUpperTimingWrite)
                            {
                                WriteUpperTimingWords(client, swingTimeSec, ventTimeSec, ventDelayTimeSec, eqTimeSec, swingDelayTimeSec);

                                if (_settings.UpperSwingSettingAddress > 0)
                                {
                                    client.WriteDWord(_settings.UpperSwingSettingAddress, ToWord(swingTimeSec));
                                }
                            }

                            // 상위 통신 시퀀스 경로가 D0961/D0070 명령까지 보냈으므로,
                            // 그 경로를 사용 중이면 여기서 별도 명령 펄스는 보내지 않습니다.
                            if (!_settings.UseUpperCommunicationSequence
                                && _settings.UseUpperCommandWord && _settings.UpperCommandWordAddress > 0)
                            {
                                client.WriteDWord(_settings.UpperCommandWordAddress, _settings.UpperSwingCommandValue);
                                Thread.Sleep(Math.Max(50, _settings.CommandPulseMs));
                                client.WriteDWord(_settings.UpperCommandWordAddress, 0);
                            }

                            if (_settings.UseMBitCommandPulse)
                            {
                                if (_settings.UseDataTransferBitPulse && _settings.DataTransferCommandBitAddress > 0)
                                {
                                    client.PulseMBit(_settings.DataTransferCommandBitAddress, Math.Max(50, _settings.CommandPulseMs));
                                }

                                if (_settings.SwingCommandBitAddress > 0)
                                {
                                    client.PulseMBit(_settings.SwingCommandBitAddress, Math.Max(50, _settings.CommandPulseMs));
                                }
                            }

                            int? readBack = null;
                            if (_settings.SwingReadBackAddress > 0)
                            {
                                try
                                {
                                    ushort[] readWords = client.ReadDWords(_settings.SwingReadBackAddress, 1);
                                    if (readWords != null && readWords.Length > 0)
                                    {
                                        int raw = readWords[0];
                                        int scale = _settings.TimingValueScale <= 0 ? 1 : _settings.TimingValueScale;
                                        readBack = _settings.ReadBackIsScaledRaw ? (int)Math.Round(raw / (double)scale, MidpointRounding.AwayFromZero) : raw;
                                    }
                                }
                                catch
                                {
                                    // Read-back 실패는 현장 PLC 갱신 타이밍 문제일 수 있으므로 명령 실패와 분리합니다.
                                }
                            }

                            return PsaExternalSwingTimeResult.Ok(
                                swingTimeSec,
                                ventTimeSec,
                                ventDelayTimeSec,
                                eqTimeSec,
                                swingDelayTimeSec,
                                readBack,
                                sw.Elapsed);
                        }
                    }
                    catch (UnauthorizedAccessException ex)
                    {
                        return PsaExternalSwingTimeResult.Fail(
                            "PORT_OCCUPIED",
                            "External PSA COM port is already in use. " + ex.Message,
                            swingTimeSec,
                            ventTimeSec,
                            ventDelayTimeSec,
                            eqTimeSec,
                            swingDelayTimeSec,
                            sw.Elapsed);
                    }
                    catch (Exception ex)
                    {
                        lastException = ex;
                        if (attempt < retryCount)
                        {
                            Thread.Sleep(200);
                        }
                    }
                }

                string code = lastException == null ? "UNKNOWN" : lastException.GetType().Name;
                string message = lastException == null ? "External PSA command failed." : lastException.Message;

                return PsaExternalSwingTimeResult.Fail(
                    code,
                    message,
                    swingTimeSec,
                    ventTimeSec,
                    ventDelayTimeSec,
                    eqTimeSec,
                    swingDelayTimeSec,
                    sw.Elapsed);
            }
            finally
            {
                Interlocked.Exchange(ref _busy, 0);
            }
        }

        /// <summary>
        /// ESP_CSharp PSA 의 "상위 통신 ON" 시퀀스를 재현합니다.
        /// (참조: ESP_Series_PSA_Winform/LsPlcSerialClient.WriteUpperCommunicationOn)
        ///
        /// 시퀀스:
        ///   1) D0920~D0924 설정 블록에 [Swing*10, Vent*10, VentDelay*10, EQ*10, SwingDelay*10] 쓰기.
        ///   2) (옵션) D3010~D3014 미러링.
        ///   3) (옵션) D0958/D0959 상위 swing/flow setpoint (D0958 = SwingTime*10).
        ///   4) (옵션) D0961 = ExternalPsaTransferCommandValue ("데이터 전송" 트리거).
        ///   5) D0961 = UpperCommunicationEnableValue (보통 2).
        ///   6) D0070 = PcCommandUpperCommunicationValue (보통 5).
        ///
        /// 단위 정책 (실장비 HMI 표시 비율 기반):
        ///   화면 입력 65초 → HMI 표시 6.5 초로 확인되었으므로, PLC WORD 는 raw×10 으로 들어가야 합니다.
        ///   즉 화면이 "65초" 의도이면 PLC D0920 = 650 으로 써야 PLC ladder 내부에서 ÷10 한 65.0초로 동작합니다.
        ///   ESP_CSharp 의 PsaParameterSettings.SwingTime 은 이미 raw 값(65)이라 그대로 보냈지만,
        ///   Reflow 사용자는 초 단위 입력이므로 우리는 ×10 후 보냅니다.
        ///   SwingDelay 도 동일하게 ×10.
        ///   사용자가 이 정책을 끄려면 ScaleAllTimingsByTimingValueScale=false 로 설정해도 되지만,
        ///   현장 PLC 가 raw×10 을 요구하므로 기본은 true 입니다.
        /// </summary>
        private void ApplyUpperCommunicationSequence(
            PsaExternalLsCnetClient client,
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec)
        {
            int scale = _settings.TimingValueScale <= 0 ? 1 : _settings.TimingValueScale;
            bool scaleAll = _settings.ScaleAllTimingsByTimingValueScale;

            // 단위 정책:
            //   scaleAll=true (Reflow 기본): 모든 시간을 raw×TimingValueScale(=10) 로 보냄.
            //     예: 화면 65초 → PLC D0920 = 650. PLC ladder 가 ÷10 해서 65.0초로 동작.
            //   scaleAll=false (ESP_CSharp HMI 원본 호환): swing/vent/ventDelay/eq 는 그대로, SwingDelay 만 ×10.
            //     이 경우 사용자 화면 입력값이 이미 PLC raw 값(예: 65 = 6.5초)이라는 가정.
            ushort swing = scaleAll ? ToScaledWord(swingTimeSec, scale) : ToWord(swingTimeSec);
            ushort vent = scaleAll ? ToScaledWord(ventTimeSec, scale) : ToWord(ventTimeSec);
            ushort ventDelay = scaleAll ? ToScaledWord(ventDelayTimeSec, scale) : ToWord(ventDelayTimeSec);
            ushort eq = scaleAll ? ToScaledWord(eqTimeSec, scale) : ToWord(eqTimeSec);
            ushort swingDelay = ToScaledWord(swingDelayTimeSec, scale);

            // 1) D0920~D0924 설정 블록.
            if (_settings.SettingBlockAddress > 0)
            {
                if (_settings.UseSettingBlockBlockWrite)
                {
                    client.WriteDWords(_settings.SettingBlockAddress, new ushort[]
                    {
                        swing, vent, ventDelay, eq, swingDelay
                    });
                }
                else
                {
                    client.WriteDWord(_settings.SettingBlockAddress + 0, swing);
                    client.WriteDWord(_settings.SettingBlockAddress + 1, vent);
                    client.WriteDWord(_settings.SettingBlockAddress + 2, ventDelay);
                    client.WriteDWord(_settings.SettingBlockAddress + 3, eq);
                    client.WriteDWord(_settings.SettingBlockAddress + 4, swingDelay);
                }
            }

            // 2) (옵션) D3010~D3014 HMI 미러링.
            if (_settings.WriteExternalPsaHmiSetpointsBeforeUpperOn
                && _settings.SwingTimeAddress > 0
                && _settings.VentTimeAddress == _settings.SwingTimeAddress + 1
                && _settings.VentDelayAddress == _settings.SwingTimeAddress + 2
                && _settings.EqTimeAddress == _settings.SwingTimeAddress + 3
                && _settings.SwingDelayAddress == _settings.SwingTimeAddress + 4)
            {
                client.WriteDWords(_settings.SwingTimeAddress, new ushort[]
                {
                    swing, vent, ventDelay, eq, swingDelay
                });
            }

            // 3) (옵션) D0958/D0959 상위 setpoint.
            //    FlowSet 정보가 Reflow 측 호출 인자에는 없으므로 D0959 는 건드리지 않고
            //    D0958 = swing (위에서 단위 정책이 적용된 값) 만 보냅니다.
            //    D0920 과 같은 raw 단위로 맞춰야 PLC ladder 가 일관되게 동작합니다.
            if (_settings.WriteUpperSetpointsBeforeUpperOn && _settings.UpperSwingSettingAddress > 0)
            {
                client.WriteDWord(_settings.UpperSwingSettingAddress, swing);
            }

            if (!_settings.SendUpperCommunicationCommandAfterSettingWrite)
            {
                // Auto/Reflow 운전 중 설정 재전송은 여기서 끝냅니다.
                // 아래 D0961/D0070 상태 변경 명령을 다시 쓰면 실물 PSA의 운전 상태 bit가 해제될 수 있습니다.
                return;
            }

            // 4) (옵션) "데이터 전송" 명령. ESP_CSharp 에서는 보통 false.
            if (_settings.WriteExternalPsaTransferCommandBeforeUpperOn
                && _settings.UpperCommunicationAddress > 0)
            {
                client.WriteDWord(_settings.UpperCommunicationAddress, _settings.ExternalPsaTransferCommandValue);
                Thread.Sleep(Math.Max(30, _settings.CommandPulseMs / 3));
            }

            // 5) D0961 = UpperCommunicationEnableValue. 상위 통신 ON.
            if (_settings.UpperCommunicationAddress > 0)
            {
                client.WriteDWord(_settings.UpperCommunicationAddress, _settings.UpperCommunicationEnableValue);
            }

            // 6) D0070 = PcCommandUpperCommunicationValue. 상위통신/Reflow control 명령.
            if (_settings.PcCommandAddress > 0)
            {
                client.WriteDWord(_settings.PcCommandAddress, _settings.PcCommandUpperCommunicationValue);

                // 7) Reflow AutoRun과 함께 Moving PSA도 자동운전 상태로 붙입니다.
                //    실제 AutoRun 진입이 필요하고 현재 PSA가 Auto/Reflow가 아닐 때만 전송합니다.
                if (_settings.SendAutomaticCommandAfterUpperCommunicationOn)
                {
                    Thread.Sleep(Math.Max(30, _settings.AutomaticCommandDelayMs));
                    client.WriteDWord(_settings.PcCommandAddress, _settings.PcCommandAutomaticValue);
                }
            }
        }

        /// <summary>seconds 를 PLC WORD 그대로 (clamped) 변환합니다. (단위 변환 없음)</summary>
        private static ushort ToScaledWord(int seconds, int timingValueScale)
        {
            int scale = timingValueScale <= 0 ? 1 : timingValueScale;
            long raw = (long)seconds * scale;
            if (raw < 0) return 0;
            if (raw > ushort.MaxValue) return ushort.MaxValue;
            return (ushort)raw;
        }

        private void WriteActualTimingWords(
            PsaExternalLsCnetClient client,
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec)
        {
            WriteTimingWords(
                client,
                _settings.ActualSwingTimeAddress,
                _settings.ActualVentTimeAddress,
                _settings.ActualVentDelayTimeAddress,
                _settings.ActualEqTimeAddress,
                _settings.ActualSwingDelayTimeAddress,
                swingTimeSec,
                ventTimeSec,
                ventDelayTimeSec,
                eqTimeSec,
                swingDelayTimeSec,
                _settings.TimingValueScale);
        }

        private void WriteUpperTimingWords(
            PsaExternalLsCnetClient client,
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec)
        {
            WriteTimingWords(
                client,
                _settings.SwingTimeAddress,
                _settings.VentTimeAddress,
                _settings.VentDelayAddress,
                _settings.EqTimeAddress,
                _settings.SwingDelayAddress,
                swingTimeSec,
                ventTimeSec,
                ventDelayTimeSec,
                eqTimeSec,
                swingDelayTimeSec,
                _settings.TimingValueScale);
        }

        private static void WriteTimingWords(
            PsaExternalLsCnetClient client,
            int swingAddress,
            int ventAddress,
            int ventDelayAddress,
            int eqAddress,
            int swingDelayAddress,
            int swingTimeSec,
            int ventTimeSec,
            int ventDelayTimeSec,
            int eqTimeSec,
            int swingDelayTimeSec,
            int timingValueScale)
        {
            if (ventAddress == swingAddress + 1 &&
                ventDelayAddress == swingAddress + 2 &&
                eqAddress == swingAddress + 3 &&
                swingDelayAddress == swingAddress + 4)
            {
                client.WriteDWords(swingAddress, new ushort[]
                {
                    ToPlcTimingWord(swingTimeSec, timingValueScale),
                    ToPlcTimingWord(ventTimeSec, timingValueScale),
                    ToPlcTimingWord(ventDelayTimeSec, timingValueScale),
                    ToPlcTimingWord(eqTimeSec, timingValueScale),
                    ToPlcTimingWord(swingDelayTimeSec, timingValueScale)
                });
            }
            else
            {
                client.WriteDWord(swingAddress, ToPlcTimingWord(swingTimeSec, timingValueScale));
                client.WriteDWord(ventAddress, ToPlcTimingWord(ventTimeSec, timingValueScale));
                client.WriteDWord(ventDelayAddress, ToPlcTimingWord(ventDelayTimeSec, timingValueScale));
                client.WriteDWord(eqAddress, ToPlcTimingWord(eqTimeSec, timingValueScale));
                client.WriteDWord(swingDelayAddress, ToPlcTimingWord(swingDelayTimeSec, timingValueScale));
            }
        }

        private static ushort ToPlcTimingWord(int seconds, int timingValueScale)
        {
            int scale = timingValueScale <= 0 ? 1 : timingValueScale;
            long raw = (long)seconds * scale;
            if (raw < 0)
            {
                return 0;
            }
            if (raw > ushort.MaxValue)
            {
                return ushort.MaxValue;
            }
            return (ushort)raw;
        }

        private static ushort ToWord(int value)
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
    }
}
