namespace TsmStandardSecsGem
{
    /// <summary>
    /// SVID 1001에 보고하는 GEM-visible 장비 처리 상태이다.
    /// SECS_GEM_Communication.docx Appendix B 기준으로 1=Down, 2=Idle, 4=Run만 사용한다.
    /// 중대경고/중대알람은 Down으로 보고하며, 그 외 알람은 ALCD/ALID/ALTX 및 S5F1/S6F11로 보고한다.
    /// 중대 알람이 없을 때에는 PCB가 장비 내부에 있으면 Run, 없으면 Idle이다.
    /// </summary>
    public enum EEquipmentState
    {
        Down = 1,
        Idle = 2,
        Running = 4,
    }
}
