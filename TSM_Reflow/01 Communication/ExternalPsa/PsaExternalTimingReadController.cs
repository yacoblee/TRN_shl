using System;
using System.Diagnostics;

namespace TSM_Reflow.ExternalPsa
{
    /// <summary>
    /// Reflow가 외부 PSA PLC에 직접 COM으로 붙어 있을 때 현재 시간 설정값을 읽습니다.
    /// O2 PPM 주소는 아직 확정되지 않았으므로 Direct COM에서는 O2Ppm=0으로 반환합니다.
    /// </summary>
    public sealed class PsaExternalTimingReadController
    {
        private readonly PsaExternalSwingTimeSettings _settings;

        public PsaExternalTimingReadController(PsaExternalSwingTimeSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException("settings");
            }
            _settings = settings;
        }

        public PsaExternalTimingSnapshot ReadCurrentTiming()
        {
            Stopwatch sw = Stopwatch.StartNew();

            if (!_settings.Enabled)
            {
                return PsaExternalTimingSnapshot.Fail("DISABLED", "Moving PSA option is disabled.", sw.Elapsed);
            }

            try
            {
                using (PsaExternalLsCnetClient client = new PsaExternalLsCnetClient(_settings))
                {
                    client.Open();

                    int startAddress = ResolveReadStartAddress();
                    if (startAddress <= 0)
                    {
                        return PsaExternalTimingSnapshot.Fail("READ_ADDRESS_NOT_SET", "Moving PSA read address is not configured.", sw.Elapsed);
                    }

                    ushort[] words = client.ReadDWords(startAddress, 5);
                    if (words == null || words.Length < 5)
                    {
                        return PsaExternalTimingSnapshot.Fail("READ_DATA_SHORT", "Moving PSA timing block read data is too short.", sw.Elapsed);
                    }

                    int swing = FromPlcTimingWord(words[0]);
                    int vent = FromPlcTimingWord(words[1]);
                    int ventDelay = FromPlcTimingWord(words[2]);
                    int eq = FromPlcTimingWord(words[3]);
                    int swingDelay = FromPlcTimingWord(words[4]);

                    if (swing <= 0)
                    {
                        return PsaExternalTimingSnapshot.Fail("INVALID_SWING", "Moving PSA read Swing value is invalid.", sw.Elapsed);
                    }

                    int valveWord = 0;
                    int statusWord = 0;
                    bool reflowUnderControl = false;

                    try
                    {
                        ushort[] valveWords = client.ReadDWords(10, 1);
                        if (valveWords != null && valveWords.Length > 0) valveWord = valveWords[0];
                    }
                    catch
                    {
                        valveWord = 0;
                    }

                    try
                    {
                        ushort[] statusWords = client.ReadDWords(11, 1);
                        if (statusWords != null && statusWords.Length > 0) statusWord = statusWords[0];
                    }
                    catch
                    {
                        statusWord = 0;
                    }

                    try
                    {
                        if (_settings.UpperCommunicationAddress > 0)
                        {
                            ushort[] upperWords = client.ReadDWords(_settings.UpperCommunicationAddress, 1);
                            if (upperWords != null && upperWords.Length > 0) reflowUnderControl = upperWords[0] != 0;
                        }
                    }
                    catch
                    {
                        reflowUnderControl = false;
                    }

                    bool auto = IsBitOn(statusWord, 1);
                    bool standby = IsBitOn(statusWord, 5);
                    reflowUnderControl = reflowUnderControl || IsBitOn(statusWord, 6);

                    return PsaExternalTimingSnapshot.Ok(
                        swing,
                        vent,
                        ventDelay,
                        eq,
                        swingDelay,
                        0,
                        valveWord,
                        -1,
                        reflowUnderControl,
                        statusWord,
                        auto,
                        standby,
                        sw.Elapsed);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                return PsaExternalTimingSnapshot.Fail("PORT_OCCUPIED", "Moving PSA COM port is already in use. " + ex.Message, sw.Elapsed);
            }
            catch (Exception ex)
            {
                return PsaExternalTimingSnapshot.Fail(ex.GetType().Name, ex.Message, sw.Elapsed);
            }
        }

        private static bool IsBitOn(int word, int bit)
        {
            return bit >= 0 && bit <= 15 && (word & (1 << bit)) != 0;
        }

        private int ResolveReadStartAddress()
        {
            // 실제 적용 영역 D1000~D1004가 있으면 우선 사용합니다.
            if (_settings.UseActualTimingWrite && _settings.ActualSwingTimeAddress > 0)
            {
                return _settings.ActualSwingTimeAddress;
            }

            // 상위 통신 설정 블록 D0920~D0924.
            if (_settings.SettingBlockAddress > 0)
            {
                return _settings.SettingBlockAddress;
            }

            // HMI 미러링 D3010~D3014.
            if (_settings.SwingTimeAddress > 0)
            {
                return _settings.SwingTimeAddress;
            }

            return _settings.SwingReadBackAddress;
        }

        private int FromPlcTimingWord(ushort raw)
        {
            if (!_settings.ReadBackIsScaledRaw)
            {
                return raw;
            }

            int scale = _settings.TimingValueScale <= 0 ? 1 : _settings.TimingValueScale;
            return (int)Math.Round(raw / (double)scale, MidpointRounding.AwayFromZero);
        }
    }
}
