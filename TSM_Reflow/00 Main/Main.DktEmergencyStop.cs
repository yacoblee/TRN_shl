using System;
using System.Globalization;
using System.Net;
using System.Threading;
using System.Windows.Forms.DataVisualization.Charting;
using TsmReference;

namespace TSM_Reflow
{
    public partial class Main
    {
        // 261119 jdh
        // - CIO영역에서 읽는것 D영역에서 읽도록 수정
        // - 코드 전체적으로 수정하였음

        // 26.10.14 ssy DKT는 기존 0.08과 CIO11.03~05를 감시하고 기존 FMS 11.00~02는 유지한다.
        // 26.10.14 ssy 좌우는 투입구에서 배출구를 바라보는 기준으로 통일한다.
        // 0.08=투입 우측, 11.03=투입 좌측, 11.04=배출 좌측, 11.05=배출 우측.
        // 26.10.14 ssy 위치와 실제 입력 주소를 함께 표시해 현장 배선을 대조할 수 있게 한다.
        private static readonly string[] _dktEmergencyStopAddresses = { "X008", "X1103", "X1104", "X1105" };

        // 26.10.14 ssy 기존 DKT SECS/GEM과 동일하게 고급 옵션의 회사 선택만 따른다.
        private bool UseDktIndividualEmergencyStops => PREF.Get().CompanyIndex == (int)PREF.COMPANY.DKT;

        private void ApplyDktEmergencyStopCompanyOption()
        {
            if (UseDktIndividualEmergencyStops)
            {
                CloseFormEmergencyStop1();
                CloseFormEmergencyStop2();
                CloseFormEmergencyStop3();
                CloseFormEmergencyStop4();
            }
        }

        private string GetDktEmergencyStopLocationTitle(int index)
        {
            string location = "";
            switch (index)
            {
                case 0:
                    location = Langs.DktEmergencyStopLocation1;
                    if (!PREF.Get().SetDirectionLeftToRight)
                    {
                        location = location.Replace("우측", "좌측").Replace("right", "left");
                    }
                    break;
                case 1:
                    location = Langs.DktEmergencyStopLocation2;
                    if (!PREF.Get().SetDirectionLeftToRight)
                    {
                        location = location.Replace("좌측", "우측").Replace("left", "right");
                    }
                    break;
                case 2:
                    location = Langs.DktEmergencyStopLocation3;
                    if (!PREF.Get().SetDirectionLeftToRight)
                    {
                        location = location.Replace("좌측", "우측").Replace("left", "right");
                    }
                    break;
                case 3:
                    location = Langs.DktEmergencyStopLocation4;
                    if (!PREF.Get().SetDirectionLeftToRight)
                    {
                        location = location.Replace("우측", "좌측").Replace("right", "left");
                    }
                    break;
                default:
                    location = Langs.DktEmergencyStopLocation1;
                    if (!PREF.Get().SetDirectionLeftToRight)
                    {
                        location = location.Replace("우측", "좌측").Replace("right", "left");
                    }
                    break;
            }
            return "[" + _dktEmergencyStopAddresses[index] + "] [" + location + "] " + Langs.EmergencyForm_Title1;
        }

        private string GetDktEmergencyStopAlarmMessage(bool error, string originalTitle)
        {
            if (!UseDktIndividualEmergencyStops) { return originalTitle; }

            var d6100 = PV.Get.DMemory[(int)DM.D6100_IO_00];
            var d6111 = PV.Get.DMemory[(int)DM.D6111_IO_11];

            string ret = "";

            if (d6100.IsBitOn(8)) { ret += GetDktEmergencyStopLocationTitle(0); }
            if (d6111.IsBitOn(3)) { ret += ret == "" ? GetDktEmergencyStopLocationTitle(1) : $"\r\n{GetDktEmergencyStopLocationTitle(1)}"; }
            if (d6111.IsBitOn(4)) { ret += ret == "" ? GetDktEmergencyStopLocationTitle(2) : $"\r\n{GetDktEmergencyStopLocationTitle(2)}"; }
            if (d6111.IsBitOn(5)) { ret += ret == "" ? GetDktEmergencyStopLocationTitle(3) : $"\r\n{GetDktEmergencyStopLocationTitle(3)}"; }

            if(ret == "") { ret = originalTitle; }

            return ret;
        }
    }
}
