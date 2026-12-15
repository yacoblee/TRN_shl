namespace N2Balance
{
    /// <summary>
    /// 261020 lkb TRN N2 발란스 적용
    /// N2Balance 화면과 TRN Main을 연결하는 인터페이스.
    /// PLC 및 EcoScience 통신은 기존 TRN Main에서 처리한다.
    /// </summary>
    public interface IN2BalanceHost
    {
        // 261020 lkb TRN N2 발란스 적용
        // 기존 TRN PV 데이터 읽기
        decimal O2Concentration { get; }
        int N2Pressure { get; }
        int FrontZoneFlowRateSv { get; }
        int ExitZoneFlowRateSv { get; }
        int FrontZoneFlowRatePv { get; }
        int ExitZoneFlowRatePv { get; }
        int O2AnalyzerSolValveState { get; }
        bool IsN2SupplyOn { get; }

        // 261020 lkb TRN N2 발란스 적용
        // 기존 PLC Write 기능을 Main에 요청
        void WriteN2Supply(bool isOn);
        void WriteFlowRateSv(
            int frontSvRaw,
            int exitSvRaw,
            bool writeFront,
            bool writeExit);
        void WriteSolValveState(int solValveState);

        // 261020 lkb TRN N2 발란스 적용
        // 기존 산소농도 설정 기능
        int AirO2ConcentrationSv { get; }
        void WriteAirO2ConcentrationSv(int svRaw);
        // 261021 lkb TRN N2 발란스 적용
        int AirO2OnePpmRaw { get; }

        // 261020 lkb TRN N2 발란스 적용
        // 비밀번호 및 사용자 알림
        void Notice(string message);
        bool VerifyN2BalancePassword(string password);
        bool ChangeN2BalancePassword(
            string oldPassword,
            string newPassword);

        // 261020 lkb TRN N2 발란스 적용
        // 압력 상하한 설정
        int N2PressureLowerLimit { get; }
        int N2PressureUpperLimit { get; }
        void WriteN2PressureLimit(int lowerRaw, int upperRaw);
        void InitializeN2PressureLimit();

        // 261020 lkb TRN N2 발란스 적용
        // 데이터 로그
        int N2BalanceDataLogIntervalMs { get; }
        void WriteN2BalanceDataLogIntervalMs(int intervalMs);
        void WriteN2BalanceDataLog(string csvLine);

        // 261020 lkb TRN N2 발란스 적용
        // 산소분석기 안정화 대기시간
        int O2AnalyzerWaitingTimeMs { get; }
        void WriteO2AnalyzerWaitingTimeMs(int waitingTimeMs);

        // 261020 lkb TRN N2 발란스 적용
        // EcoScience 산소분석기 통신 상태 및 포트 설정
        string O2AnalyzerPortName { get; }
        bool IsO2AnalyzerConnected { get; }
        string[] GetO2AnalyzerPortNames();
        void ChangeO2AnalyzerPort(string portName);
    }
}