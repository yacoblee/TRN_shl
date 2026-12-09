using System;
using System.Diagnostics;

namespace TSM_Reflow.ExternalPsa
{
    /// <summary>
    /// PSA 변환 앱이 없을 때 Reflow가 PSA PLC COM 포트로 직접 운전 데이터 로그 값을 읽습니다.
    /// DATA 요청과 같은 필드 구조로 반환합니다.
    /// </summary>
    public sealed class PsaExternalDataReadController
    {
        private readonly PsaExternalSwingTimeSettings _settings;

        public PsaExternalDataReadController(PsaExternalSwingTimeSettings settings)
        {
            if (settings == null) throw new ArgumentNullException("settings");
            _settings = settings;
        }

        public PsaExternalDataSnapshot ReadData()
        {
            Stopwatch sw = Stopwatch.StartNew();
            if (!_settings.Enabled)
            {
                return PsaExternalDataSnapshot.Fail("DISABLED", "Moving PSA option is disabled.", sw.Elapsed);
            }

            try
            {
                using (PsaExternalLsCnetClient client = new PsaExternalLsCnetClient(_settings))
                {
                    client.Open();

                    ushort[] words = client.ReadDWords(0, 29); // D0000~D0028 LabVIEW 최신 버퍼
                    ushort upper = 0;
                    try
                    {
                        if (_settings.UpperCommunicationAddress > 0)
                        {
                            ushort[] upperWords = client.ReadDWords(_settings.UpperCommunicationAddress, 1);
                            if (upperWords != null && upperWords.Length > 0) upper = upperWords[0];
                        }
                    }
                    catch
                    {
                        upper = 0;
                    }

                    int statusWord = GetWord(words, 11);
                    bool auto = IsBitOn(statusWord, 1);
                    bool standby = IsBitOn(statusWord, 5);
                    bool reflowControl = upper != 0 || IsBitOn(statusWord, 6);
                    string mode = auto ? "AUTO" : (standby ? "STANDBY" : (IsBitOn(statusWord, 9) ? "STOP" : string.Empty));

                    return PsaExternalDataSnapshot.Ok(
                        mode,
                        string.Empty,
                        DateTime.Now,
                        GetWord(words, 0),
                        GetWord(words, 5),
                        GetWord(words, 1),
                        GetWord(words, 2) / 100.0,
                        GetWord(words, 4) / 100.0,
                        GetWord(words, 6) / 10.0,
                        GetWord(words, 18),
                        GetWord(words, 15),
                        GetWord(words, 10),
                        statusWord,
                        auto,
                        standby,
                        reflowControl,
                        sw.Elapsed);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                return PsaExternalDataSnapshot.Fail("PORT_OCCUPIED", "Moving PSA COM port is already in use. " + ex.Message, sw.Elapsed);
            }
            catch (Exception ex)
            {
                return PsaExternalDataSnapshot.Fail(ex.GetType().Name, ex.Message, sw.Elapsed);
            }
        }

        private static int GetWord(ushort[] words, int index)
        {
            if (words == null || index < 0 || index >= words.Length) return 0;
            return words[index];
        }

        private static bool IsBitOn(int word, int bit)
        {
            return bit >= 0 && bit <= 15 && (word & (1 << bit)) != 0;
        }
    }
}
