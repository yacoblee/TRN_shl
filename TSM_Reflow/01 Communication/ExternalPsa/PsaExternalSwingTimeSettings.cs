using System;
using System.IO.Ports;

namespace TSM_Reflow.ExternalPsa
{
    /// <summary>
    /// 외부 LS 산전 PSA PLC로 SwingTime/PSA 시간 설정을 전송하기 위한 설정입니다.
    ///
    /// 주의:
    /// - 기존 Reflow PLC 내장 PSA(D234_5CH_SV_PSASwingTime)와 분리해서 별도 COM 포트로만 사용합니다.
    /// - 이전 패치와 새 Main.ExternalPsa.cs가 섞여도 컴파일되도록
    ///   기존 이름(VentDelayAddress, UpperCommandWordAddress 등)과
    ///   새 이름(VentDelayTimeAddress, CommandAddress 등)을 모두 제공합니다.
    /// </summary>
    public sealed class PsaExternalSwingTimeSettings
    {
        public bool Enabled { get; set; }

        public string PortName { get; set; }
        public string StationNo { get; set; }

        public int BaudRate { get; set; }
        public int DataBits { get; set; }
        public Parity Parity { get; set; }
        public StopBits StopBits { get; set; }

        public int TimeoutMs { get; set; }
        public int RetryCount { get; set; }
        public int InterFrameDelayMs { get; set; }
        public int CommandPulseMs { get; set; }

        /// <summary>D3010: 외부 PSA/HMI Swing Time</summary>
        public int SwingTimeAddress { get; set; }

        /// <summary>D3011: 외부 PSA/HMI Vent Time</summary>
        public int VentTimeAddress { get; set; }

        /// <summary>D3012: 외부 PSA/HMI Vent Delay Time. 기존 패치명.</summary>
        public int VentDelayAddress { get; set; }

        /// <summary>D3012: 외부 PSA/HMI Vent Delay Time. 새 Main.ExternalPsa.cs 호환 alias.</summary>
        public int VentDelayTimeAddress
        {
            get { return VentDelayAddress; }
            set { VentDelayAddress = value; }
        }

        /// <summary>D3013: 외부 PSA/HMI EQ Time</summary>
        public int EqTimeAddress { get; set; }

        /// <summary>D3014: 외부 PSA/HMI Swing Delay Time. 기존 패치명.</summary>
        public int SwingDelayAddress { get; set; }

        /// <summary>D3014: 외부 PSA/HMI Swing Delay Time. 새 Main.ExternalPsa.cs 호환 alias.</summary>
        public int SwingDelayTimeAddress
        {
            get { return SwingDelayAddress; }
            set { SwingDelayAddress = value; }
        }

        /// <summary>
        /// true이면 Reflow가 상위 수신 영역(D3010~)이 아니라 실제 PSA 설정 영역(D1000~)에 직접 값을 씁니다.
        /// HMI가 실제 설정값 D1000~D1004를 보고 있는 경우 이 옵션이 기본 경로입니다.
        /// </summary>
        public bool UseActualTimingWrite { get; set; }

        /// <summary>
        /// true이면 D3010~D3014 상위 수신 영역에도 값을 미러링합니다.
        /// PLC 래더의 상위명령 복사 조건을 검증할 때만 켜는 것을 권장합니다.
        /// </summary>
        public bool UseUpperTimingWrite { get; set; }

        /// <summary>D1000: 실제 PSA Swing Time 설정 주소</summary>
        public int ActualSwingTimeAddress { get; set; }

        /// <summary>D1001: 실제 PSA Vent Time 설정 주소</summary>
        public int ActualVentTimeAddress { get; set; }

        /// <summary>D1002: 실제 PSA Vent Delay Time 설정 주소</summary>
        public int ActualVentDelayTimeAddress { get; set; }

        /// <summary>D1003: 실제 PSA EQ Time 설정 주소</summary>
        public int ActualEqTimeAddress { get; set; }

        /// <summary>D1004: 실제 PSA Swing Delay Time 설정 주소</summary>
        public int ActualSwingDelayTimeAddress { get; set; }

        /// <summary>M0772: 상위 데이터전송 명령 후보.</summary>
        public int DataTransferCommandBitAddress { get; set; }

        /// <summary>M0770/M0772 pulse를 쓸 때 M0772를 먼저 pulse할지 여부.</summary>
        public bool UseDataTransferBitPulse { get; set; }

        /// <summary>D0958: 상위 Swing 설정 후보 주소</summary>
        public int UpperSwingSettingAddress { get; set; }

        /// <summary>D0961: 상위 명령 WORD 후보 주소. 기존 패치명.</summary>
        public int UpperCommandWordAddress { get; set; }

        /// <summary>D0961: 상위/외부 명령 WORD 후보 주소. 새 Main.ExternalPsa.cs 호환 alias.</summary>
        public int CommandAddress
        {
            get { return UpperCommandWordAddress; }
            set { UpperCommandWordAddress = value; }
        }

        /// <summary>D0961에 쓸 명령값. 기존 패치명.</summary>
        public ushort UpperSwingCommandValue { get; set; }

        /// <summary>D0961에 쓸 명령값. 새 Main.ExternalPsa.cs 호환 alias.</summary>
        public ushort CommandValue
        {
            get { return UpperSwingCommandValue; }
            set { UpperSwingCommandValue = value; }
        }

        /// <summary>D1000 권장: Swing read-back 후보 주소</summary>
        public int SwingReadBackAddress { get; set; }

        /// <summary>read-back 주소 alias.</summary>
        public int ReadBackAddress
        {
            get { return SwingReadBackAddress; }
            set { SwingReadBackAddress = value; }
        }

        /// <summary>M0770: 상위 SWING 명령 후보. M bit pulse는 현장 확인 전 기본 OFF 권장.</summary>
        public int SwingCommandBitAddress { get; set; }

        /// <summary>M0781: 상위 SWING 확인 후보.</summary>
        public int SwingAckBitAddress { get; set; }

        /// <summary>D0961 command word를 pulse로 쓸지 여부. 기존 패치명.</summary>
        public bool UseUpperCommandWord { get; set; }

        /// <summary>D0961 command word를 pulse로 쓸지 여부. 새 Main.ExternalPsa.cs 호환 alias.</summary>
        public bool UseCommandWordPulse
        {
            get { return UseUpperCommandWord; }
            set { UseUpperCommandWord = value; }
        }

        /// <summary>M bit pulse 사용 여부. 기본 false.</summary>
        public bool UseMBitCommandPulse { get; set; }

        /// <summary>
        /// PSA PLC의 TON 설정 단위입니다. LS PLC TON이 D1000=650을 65.0초로 사용하는 구조라면 10을 사용합니다.
        /// 화면 입력값은 초(sec)이지만 PLC D1000~D1004에는 초*10 raw 값을 씁니다.
        /// </summary>
        public int TimingValueScale { get; set; }

        /// <summary>
        /// true이면 read-back raw 값을 TimingValueScale로 나누어 초 단위로 해석합니다.
        /// </summary>
        public bool ReadBackIsScaledRaw { get; set; }

        // ------------------------------------------------------------
        // ESP_CSharp PSA "상위 통신 ON" 시퀀스 재현용 옵션.
        // (참조: C:\work\2026_05_17\PSA_수정\ESP_CSharp_..._ReflowPatchIncluded\
        //        ESP_Series_PSA_Winform\LsPlcSerialClient.WriteUpperCommunicationOn)
        // 이 시퀀스는 실장비에서 PLC 가 실제로 값을 받아들였다고 확인된 경로입니다.
        // ------------------------------------------------------------

        /// <summary>
        /// true 이면 ApplySwingTime() 호출 시 ESP_CSharp 의 "상위 통신 ON" 시퀀스를 재현합니다.
        /// 1) D0920~D0924 설정 블록 sparse write (raw[0..3]은 초, raw[4]=SwingDelay*10)
        /// 2) (옵션) D3010~D3014 미러링
        /// 3) (옵션) D0958/D0959 상위 setpoint
        /// 4) (옵션) D0961 = ExternalPsaTransferCommandValue
        /// 5) D0961 = UpperCommunicationEnableValue (예: 2)
        /// 6) D0070 = PcCommandUpperCommunicationValue (예: 5)
        /// 기존 단순 D1000~D1004 raw×10 쓰기는 UseActualTimingWrite 로 별도 토글합니다.
        /// </summary>
        public bool UseUpperCommunicationSequence { get; set; }

        /// <summary>
        /// 설정 블록 시작 주소. ESP_CSharp 기본은 D0920.
        /// </summary>
        public int SettingBlockAddress { get; set; }

        /// <summary>
        /// 설정 블록에서 D0920~D0924(=5 word) 를 한 번에 보낼지 여부.
        /// false 이면 한 워드씩 개별 write.
        /// </summary>
        public bool UseSettingBlockBlockWrite { get; set; }

        /// <summary>
        /// D0961 등 상위 통신 enable 명령 WORD 주소. ESP_CSharp 기본은 D0961.
        /// </summary>
        public int UpperCommunicationAddress { get; set; }

        /// <summary>
        /// D0961 에 쓸 enable 값. ESP_CSharp 기본은 2.
        /// </summary>
        public ushort UpperCommunicationEnableValue { get; set; }

        /// <summary>
        /// 상위통신 ON 직전에 D0961 에 보낼 "데이터 전송" 명령값. ESP_CSharp 기본은 2.
        /// WriteExternalPsaTransferCommandBeforeUpperOn 가 true 일 때만 사용합니다.
        /// </summary>
        public ushort ExternalPsaTransferCommandValue { get; set; }

        /// <summary>
        /// true 이면 D0961 enable 직전에 D0961 = ExternalPsaTransferCommandValue 를 먼저 보냅니다.
        /// </summary>
        public bool WriteExternalPsaTransferCommandBeforeUpperOn { get; set; }

        /// <summary>
        /// D0958 상위 swing 설정 주소를 D0958/D0959 묶음으로 쓸지 여부.
        /// ESP_CSharp 의 WriteUpperSetpointsBeforeUpperOn 와 동일 의미.
        /// </summary>
        public bool WriteUpperSetpointsBeforeUpperOn { get; set; }

        /// <summary>
        /// D3010~D3014 미러링 쓰기를 상위통신 ON 시퀀스에 포함할지 여부.
        /// ESP_CSharp 의 WriteExternalPsaHmiSetpointsBeforeUpperOn 와 동일 의미.
        /// </summary>
        public bool WriteExternalPsaHmiSetpointsBeforeUpperOn { get; set; }

        /// <summary>
        /// PC 명령 WORD 주소. ESP_CSharp 기본은 D0070.
        /// </summary>
        public int PcCommandAddress { get; set; }

        /// <summary>
        /// PC 명령 WORD 에 쓸 "상위통신" 명령값. ESP_CSharp 기본은 5 (PsaPcCommand.UpperCommunication).
        /// </summary>
        public ushort PcCommandUpperCommunicationValue { get; set; }

        /// <summary>
        /// true이면 설정값 쓰기 이후 D0961/D0070 상태 변경 명령을 함께 보냅니다.
        /// 이미 Auto/Reflow 상태인 장비에서는 false로 유지해야 PSA 상태 bit가 해제되지 않습니다.
        /// </summary>
        public bool SendUpperCommunicationCommandAfterSettingWrite { get; set; }

        /// <summary>
        /// true이면 Reflow AutoRun 시 상위통신 ON 직후 D0070=1 자동운전 명령도 함께 보냅니다.
        /// D0961=2만 쓰면 PSA HMI에서 상위모드는 보이나 자동운전 상태가 붙지 않는 현장 대응용입니다.
        /// </summary>
        public bool SendAutomaticCommandAfterUpperCommunicationOn { get; set; }

        /// <summary>D0070에 쓸 자동운전 명령값. 기본은 1입니다.</summary>
        public ushort PcCommandAutomaticValue { get; set; }

        /// <summary>상위통신 ON 명령 후 자동운전 명령을 쓰기 전 대기시간(ms).</summary>
        public int AutomaticCommandDelayMs { get; set; }

        /// <summary>
        /// 단위 정책:
        /// - false (ESP_CSharp 기본): SwingTime/VentTime/VentDelay/EqTime 은 초 단위 그대로, SwingDelay 만 raw×10
        /// - true (이전 Reflow 동작):  모든 값을 raw×10 (D1000~D1004 직쓰기 경로용)
        /// 상위 통신 시퀀스 경로(UseUpperCommunicationSequence=true)에서는 기본 false 가 ESP 와 일치합니다.
        /// </summary>
        public bool ScaleAllTimingsByTimingValueScale { get; set; }

        public PsaExternalSwingTimeSettings()
        {
            Enabled = false;
            PortName = "COM1";
            StationNo = "02";
            BaudRate = 19200;
            DataBits = 8;
            // ESP_CSharp SerialPortSettings.CreateDefault 기본은 None.
            // 이전 Reflow 빌드는 Even 으로 하드코딩되어 있었고, 그게 PLC 응답이 안 오던 원인이었습니다.
            Parity = Parity.None;
            StopBits = StopBits.One;
            TimeoutMs = 1500;
            RetryCount = 1;
            InterFrameDelayMs = 30;
            CommandPulseMs = 150;

            SwingTimeAddress = 3010;
            VentTimeAddress = 3011;
            VentDelayAddress = 3012;
            EqTimeAddress = 3013;
            SwingDelayAddress = 3014;

            UseActualTimingWrite = true;
            UseUpperTimingWrite = false;

            ActualSwingTimeAddress = 1000;
            ActualVentTimeAddress = 1001;
            ActualVentDelayTimeAddress = 1002;
            ActualEqTimeAddress = 1003;
            ActualSwingDelayTimeAddress = 1004;

            UpperSwingSettingAddress = 958;
            UpperCommandWordAddress = 961;
            UpperSwingCommandValue = 2;
            SwingReadBackAddress = 1000;

            DataTransferCommandBitAddress = 772;
            SwingCommandBitAddress = 770;
            SwingAckBitAddress = 781;

            UseUpperCommandWord = false;
            UseDataTransferBitPulse = false;
            UseMBitCommandPulse = false;

            TimingValueScale = 10;
            ReadBackIsScaledRaw = true;

            // ESP_CSharp "상위 통신 ON" 시퀀스 기본값. 작동 확인된 5/17 패키지와 동일.
            UseUpperCommunicationSequence = true;
            SettingBlockAddress = 920;
            UseSettingBlockBlockWrite = true;
            UpperCommunicationAddress = 961;
            UpperCommunicationEnableValue = 2;
            ExternalPsaTransferCommandValue = 2;
            WriteExternalPsaTransferCommandBeforeUpperOn = false;
            WriteUpperSetpointsBeforeUpperOn = true;
            WriteExternalPsaHmiSetpointsBeforeUpperOn = false;
            PcCommandAddress = 70;
            PcCommandUpperCommunicationValue = 5;
            // 생성자 기본값은 기존 컨트롤러 동작을 보존합니다.
            // Reflow 실제 적용 경로는 CreateExternalPsaSettingsFromPref2()에서 false로 낮춘 뒤,
            // AutoRun 진입이 필요한 경우에만 true로 다시 올립니다.
            SendUpperCommunicationCommandAfterSettingWrite = true;
            SendAutomaticCommandAfterUpperCommunicationOn = false;
            PcCommandAutomaticValue = 1;
            AutomaticCommandDelayMs = 150;

            // 단위 정책 기본값:
            // ESP_CSharp HMI 는 사용자가 이미 raw 값(예: 65 = 6.5초)을 입력하는 구조라
            // PsaParameterSettings.SwingTime 을 그대로 PLC 로 보냈습니다.
            // Reflow 사용자는 초 단위(예: 65 = 65초) 로 입력하므로,
            // 같은 PLC 에서 일관된 결과를 얻으려면 ×10 변환이 필요합니다.
            // 실장비 확인 결과: 화면 65 → HMI 6.5 표시이므로 raw×10 이 PLC 표준입니다.
            ScaleAllTimingsByTimingValueScale = true;
        }
    }
}
