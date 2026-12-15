using System;
using System.Collections.Generic;
using System.Text;

namespace TsmReference
{
    public enum DM
    {
        #region MyRegion
        D00_16CH_PV_TMP01 = 0,
        D16_16CH_PV_TMP17 = 16,

        /// <summary>
        /// [D32] Lane 1 PCB 투입 Count 
        /// </summary>
        D32_PV_PCB_IN_CNT1 = 32,
        /// <summary>
        /// [D33] Lane 1 PCB 배출 Count 
        /// </summary>
        D33_PV_PCB_OUT_CNT1 = 33,
        /// <summary>
        /// [D34] N2 PRESENT VALUE
        /// </summary>
        D34_PV_AIR = 34,
        /// <summary>
        /// <para>00 -> AUTO RUN            SWITCH</para>
        /// <para>01 -> AUTO STOP           SWITCH</para>
        /// <para>02 -> MANUAL RUN          SWITCH</para>
        /// <para>03 -> MANUAL STOP         SWITCH</para>
        /// <para>04 -> BYPASS              SWITCH</para>
        /// <para>05 ->                           </para>
        /// <para>06 ->                           </para>
        /// <para>07 ->                           </para>
        /// <para>08 -> ALARM RESET         SWITCH</para>
        /// <para>09 -> BUZZER ON/OFF       SWITCH</para>
        /// <para>10 -> PC POWER ON/OFF     SWITCH</para>
        /// <para>11 -> PSA ON/OFF          SWITCH</para>
        /// <para>12 -> PSA VALVE TEST      SWITCH</para>
        /// <para>13 ->                           </para>
        /// <para>14 ->                           </para>
        /// <para>15 ->                           </para>
        /// </summary>
        D35_SWITCH = 35,
        /// <summary>
        /// <para>00 -> BMS 1 POWER SWITCH</para>
        /// <para>01 -> BMS 2 POWER SWITCH</para>
        /// <para>02 -> BMS 3 POWER SWITCH</para>
        /// <para>03 -> BMS 4 POWER SWITCH</para>
        /// <para>04 -> BMS 5 POWER SWITCH</para>
        /// <para>05 ->                   </para>
        /// <para>06 ->                   </para>
        /// <para>07 ->                   </para>
        /// <para>08 ->                   </para>
        /// <para>09 ->                   </para>
        /// <para>10 ->                   </para>
        /// <para>11 ->                   </para>
        /// <para>12 -> CVS 1 POWER SWITCH</para>
        /// <para>13 -> AIR   POWER SWITCH</para>
        /// <para>14 -> CVS 2 POWER SWITCH</para>
        /// <para>15 ->                   </para>
        /// </summary>
        D36PowerSwitches = 36,
        /// <summary>
        /// 00 -> HEATER 01
        /// 01 -> HEATER 02
        /// 02 -> HEATER 03
        /// 03 -> HEATER 04
        /// 04 -> HEATER 05
        /// 05 -> HEATER 06
        /// 06 -> HEATER 07
        /// 07 -> HEATER 08
        /// 08 -> HEATER 09
        /// 09 -> HEATER 10
        /// 10 -> HEATER 11
        /// 11 -> HEATER 12
        /// 12 -> HEATER 13
        /// 13 -> HEATER 14
        /// 14 -> HEATER 15
        /// 15 -> HEATER 16
        /// </summary>
        D37_HEATER_SWITCH1 = 37,
        /// <summary>
        /// 00 -> HEATER 17
        /// 01 -> HEATER 18
        /// 02 -> HEATER 19
        /// 03 -> HEATER 20
        /// 04 -> HEATER 21
        /// 05 -> HEATER 22
        /// 06 -> HEATER 23
        /// 07 -> HEATER 24
        /// 08 -> HEATER 25
        /// 09 -> HEATER 26
        /// 10 -> HEATER 27
        /// 11 -> HEATER 28
        /// 12 -> HEATER 29
        /// 13 -> HEATER 30
        /// 14 -> HEATER 31
        /// 15 -> HEATER 32
        /// </summary>
        D38_HEATER_SWITCH2 = 38,
        /// <summary>
        /// <para> 00 -> 온도 설정값 변경              </para>
        /// <para> 01 -> 알람 변경                    </para>
        /// <para> 02 -> 인버터 설정값 변경            </para>
        /// <para> 03 -> 산소 설정값 변경              </para>
        /// <para> 04 -> 컨베이어1 폭 설정값 변경       </para>
        /// <para> 05 -> 안티 위치 설정값 변경          </para>
        /// <para> 06 -> 컨베이어2 폭 설정값 변경       </para>
        /// <para> 07 -> NA                          </para>
        /// <para> 08 -> 질소 퀵 차지 변경 시작         </para>
        /// <para> 09 -> 질소 에어 모드                </para>
        /// <para> 10 -> 질소 % 단위 표시              </para>
        /// <para> 11 -> 질소 PPM 단위 표시            </para>
        /// <para> 12 -> 1st Cool Motor Turn Off.    </para>
        /// <para> 13 -> 모니터 PCB 영상 리셋          </para>
        /// <para> 14 -> NA, 프로파일 알람             </para>
        /// <para> 15 -> NA, 프로파일 에러             </para>
        /// </summary>
        D39_SettingChanged = 39,
        /// <summary>
        /// <para>00 -> TC CALIBRATION AUTO RUN     </para>
        /// <para>01 -> TC CALIBRATION AUTO STOP    </para>
        /// <para>02 -> O2 CALIBRATION AUTO RUN     </para>
        /// <para>03 -> O2 CALIBRATION AUTO STOP    </para>
        /// <para>04 -> (TOGGLE) LUBRICATION RUN    </para>
        /// <para>05 -> (TOGGLE) LUBRICATION STOP   </para>
        /// <para>08 -> ACW 1 ACTIVATE SWITCH       </para>
        /// <para>09 -> ACW 2 ACTIVATE SWITCH       </para>
        /// </summary>
        D40_SWITCH = 40,
        /// <summary>
        /// 00 -> 위크 타임 스위치
        /// 01 -> 위클리 타이머
        /// 02 -> PLC 인사이드
        /// 03 -> 안티 컨베이어 자동 조절 원점 센서 상태
        /// 04 -> 현재 온도 오토 튜닝
        /// 05 -> 현재 산소 제어 오토 튜닝
        /// 06 -> 산소 범위
        /// 07 -> 급유
        /// 08 -> 장비 안정화 상태 FLAG; This means to be ready to manufacture the product like PCB, etc.
        /// 09 -> 상부 온도 알람 발생
        /// 10 -> 하부 온도 알람 발생
        /// 11 -> 질소 안정화 상태 FLAG (사용 계획중)
        /// 12 -> 라디에이터 세정 시작 FLAG (현재 미사용)
        /// 13 -> 온도 안정화 FLAG
        /// 14 -> 유지보수 메시지1
        /// 15 -> 유지보수 메시지2
        /// </summary>
        D41_SWITCH = 41,
        /// <summary>
        /// <para>00 -> Pcb Drop Time Heater Stop Enabled (기판낙하 히터정지 시간 사용 0:Enabled, 1:Disabled)   </para>
        /// <para>01 -> Temp Limit Time Header Stop Enabled (온도에러 히터정지 시간 사용 0:Enabled, 1:Disabled) </para>
        /// <para>02 -> Cvw Buzzer Enabled                                                                  </para>
        /// <para>03 -> Cover Buzzer Enabled                                                                </para>
        /// <para>04 -> Embeded PSA Enabled                                                                 </para>
        /// <para>05 -> Partial Run Enabled                                                                 </para>
        /// <para>06 -> NA</para>
        /// <para>07 -> NA</para>
        /// <para>08 -> NA</para>
        /// <para>09 -> NA</para>
        /// <para>10 -> NA</para>
        /// <para>11 -> NA</para>
        /// <para>12 -> NA</para>
        /// <para>13 -> NA</para>
        /// <para>14 -> NA</para>
        /// <para>15 -> NA</para>
        /// </summary>
        D42_SWITCH = 42,
        /// <summary>
        /// 00 -> 비상정지 에러
        /// 01 -> CV 속도 제한 초과
        /// 02 -> CV 폭 제한 초과
        /// 03 -> 안티 폭 제한 초과
        /// 04 -> 장비 과부하
        /// 05 -> PCB 낙하
        /// 06 -> PCB 정지
        /// 07 -> 온도 상한 에러
        /// 08 -> 온도 하한 에러
        /// 09 -> 온도 센서 에러
        /// 10 -> 고온 에러
        /// 11 -> 인버터 과부하 에러 (X011)
        /// 12 -> 커버 열림
        /// 13 -> 기판 낙하 타임 오버
        /// 14 -> 온도 상한 타임 오버
        /// 15 -> 
        /// </summary>
        D43_PV_ALARM_OUTPUT = 43,
        /// <summary>
        /// 00 -> N2 Pressure Error, 질소 압력 에러
        /// 01 -> Air Pressure Error, 에어 압력 에러
        /// 02 -> PPM Error
        /// 03 -> Safty Controller Error (CHANGED)
        /// 04 -> Exhaust Error
        /// 05 -> RPPM spec out
        /// 06 -> conveyor width Tolerance Over
        /// 07 -> rs485c error
        /// 08 -> Inverter Operation Error (Upper and Lower Limit)
        /// 09 -> rtpm spec out
        /// 10 -> n2 flowrate error
        /// 11 -> temperature upper warning
        /// 12 -> temperature lower warning
        /// 13 -> Chain Oil Lower Limit Error
        /// 14 -> black out
        /// 15 -> Chiller Error
        /// </summary>
        D44_PV_ALARM_OUTPUT = 44,
        D45_PV_CVW2 = 45,
        D46_PV_CVS2 = 46,
        /// <summary>
        /// [D48] 유지보수 메시지 알림
        /// </summary>
        D48_PV_MAINTENANCE_FLAG = 48,
        /// <summary>[D49] 장비 총 가동 시간 
        /// <para>값 단위 hour</para> 
        /// </summary>
        D49_PV_TOTAL_RUNNING_TIME = 49,
        /// <summary>[D87] PSA 벨브
        /// A00(0x0001) -> N2 Supply State.
        /// A01(0x0002) -> 
        /// A02(0x0004) -> Valve9,10
        /// A03(0x0008) -> 
        /// A04(0x0010) -> Valve11,12
        /// A05(0x0020) -> 
        /// A06(0x0040) -> Valve13
        /// A07(0x0080) -> 
        /// A08(0x0100) -> Valve5
        /// A09(0x0200) -> Valve6
        /// A10(0x0400) -> Valve7,8
        /// A11(0x0800) -> 
        /// A12(0x1000) -> Valve1,2
        /// A13(0x2000) -> 
        /// A14(0x4000) -> Valve3,4
        /// A15(0x8000) -> 
        /// </summary>
        D87_PV_PSA_VALVE_STATE_FLAG = 87,
        //gwPSATankATime = 88,
        //gwPSATankBTime = 89,
        /// <summary>
        /// [D90] Lane 2 PCB 투입 Count 
        /// </summary>
        D90_PV_PCB_IN_CNT2 = 90,
        /// <summary>
        /// [D91] Lane 2 PCB 배출 Count 
        /// </summary>
        D91_PV_PCB_OUT_CNT2 = 91,
        /// <summary>
        /// [D96] Time Setting mmss
        /// <para>D96 mmss</para>
        /// <para>D97 ddHH</para>
        /// <para>D98 yyMM</para>
        /// <para>D99 요일 String.Format("{0:0000}", getDay(DateTime.Now.DayOfWeek)</para>
        /// </summary>
        D96_4CH_SV_PC_SETTING_TIME = 96,

        // 100

        /// <summary>
        /// [D100, 5CH] Blower Fan (Inverter) 현재 값
        /// </summary>
        D100_5CH_BMS_PV = 100,
        D106_CVW_PV1 = 106,
        D107_CVS_PV1 = 107,
        /// <summary>
        /// [D149] PPM 상한 범위
        /// </summary>
        D149_SV_AL_N2_UPPER_LIMIT = 149,
        /// <summary>
        /// [D150] PPM 하한 범위
        /// </summary>
        D150_SV_AL_N2_LOWER_LIMIT = 150,
        /// <summary>
        /// [D151] 기판낙하에러 판단 비트 위치
        /// 500 고정
        /// </summary>
        D151_SV_PcbDropPosition = 151,
        /// <summary>
        /// [D152] 오일 주급 설정 시간
        /// </summary>
        D152_SV_OIL_SUPPLY_TIME = 152,
        /// <summary>
        /// [D153] 입구 센서와 출구 센서와의 거리 (Conveyor Length)
        /// </summary>
        D153_SV_CONVEYOR_LENGTH = 153,


        D154_CVW_ORG1 = 154,
        D155_CVW_ORG2 = 155,
        /// <summary>
        /// [D156] 기판 낙하 히터 정지시간
        /// </summary>
        D156_SV_HEATER_STOP_TIME_PCB_DROP = 156,
        /// <summary>
        /// [D157] 온도 에러 히터 정지시간
        /// </summary>
        D157_SV_HEATER_STOP_TIME_HIGH_TMP = 157,
        /// <summary>[D158] 컨베이어 폭 보상 설정 값
        /// <para>값 단위 0.1mm</para> 
        /// <para>표현 단위 mm</para>
        /// </summary>
        D158_SV_CVW_OFFSET = 158,
        /// <summary>[D159] 컨베이어 허용 오차 범위 설정
        /// <para>값 단위 0.1mm</para> 
        /// <para>표현 단위 mm</para>
        /// </summary>
        D159_SV_CvwTolerance = 159,
        /// <summary>
        /// [D166] Inverter 상한
        /// </summary>
        D166_SV_AL_BMS_UPPER_LIMIT = 166,
        /// <summary>
        /// [D167] Inverter 하한
        /// </summary>
        D167_SV_AL_BMS_LOWER_LIMIT = 167,
        /// <summary>
        /// [D168] 컨베이어 스피드 상한
        /// </summary>
        D168_SV_AL_CVS_UPPER_LIMIT = 168,
        /// <summary>
        /// [D169] 컨베이어 스피드 하한
        /// </summary>
        D169_SV_AL_CVS_LOWER_LIMIT = 169,
        /// <summary>
        /// [D170] Temperature Lower Warning
        /// </summary>
        D170_SV_AL_TMP_UPPER_WARNING = 170,
        /// <summary>
        /// [D171] Temperature Upper Warning
        /// </summary>
        D171_SV_AL_TMP_LOWER_WARNING = 171,
        /// <summary>[D172] 예약 가동 요일 설정
        /// <para>A00(0x0001) -> 일요일 On</para>
        /// <para>A01(0x0002) -> 월요일 On</para>
        /// <para>A02(0x0004) -> 화요일 On</para>
        /// <para>A03(0x0008) -> 수요일 On</para>
        /// <para>A04(0x0010) -> 목요일 On</para>
        /// <para>A05(0x0020) -> 금요일 On</para>
        /// <para>A06(0x0040) -> 토요일 On</para>
        /// </summary>
        D172_SV_WEEKLY_TIMER_SWITCH_FLAG = 172,
        /// <summary>
        /// [D173, 7CH] 예약 가동 시간
        /// 일 - 월 - 화 - 수 - 목 - 금 - 토
        /// 0x0110 -> 01시 10 분
        /// </summary>
        D173_7CH_SV_WEEKLY_TIMER_SETTING_TIME = 173,
        /// <summary>
        /// [D180 ~ D199] Alarm Level 및 Lamp 설정 값
        /// </summary>
        D180_19CH_SV_ALARM_LV = 180,

        // 200

        D200_16CH_SV_TMP01 = 200, //32CH
        D216_16CH_SV_TMP16 = 216,
        D225_SV_TMP26 = 225,
        /// <summary>
        /// [D232] Temperature Upper Limit
        /// </summary>
        D232_SV_AL_TMP_UPPER_ERROR = 232,
        /// <summary>
        /// [D233] Temperature Lower Limit
        /// </summary>
        D233_SV_AL_TMP_LOWER_ERROR = 233,
        D234_5CH_SV_PSASwingTime = 234, // 5CH

        // 내장PSA의 유량밸브설정값 (0-10V 아날로그 출력 제어), Not used
        //D239_SV_PSAFlowValveVoltage = 239, // 2012.09.07 added

        D240_10CH_PV_MAINTENANCE_TARGET_TIME = 240, //10CH
        D250_10CH_SV_MAINTENANCE_SETTING_TIME = 250, //10CH
        D260_SV_SMEMA_INTERVAL = 260,
        D261_SV_N2_BLOCK_TIME = 261,

        // 내장 PSA의 O2 순도.
        D263_PV_PSAO2Level = 263, // 2012.09.07 added. 

        D264_SV_BMS1 = 264,
        //D265_SV_BMS1_2 = 265,
        D266_SV_BMS2 = 266,
        //D267_SV_BMS2_2 = 267,
        D268_SV_BMS3 = 268,
        //D269_SV_BMS3_2 = 269,
        D270_SV_BMS4 = 270,
        //D271_SV_BMS4_2 = 271,
        D272_SV_BMS5 = 272,

        //D273_SV_BMS5_2 = 273,
        //D274_SV_BMS6_1 = 274,
        //D275_SV_BMS6_2 = 275,
        D282_SV_CVW1 = 282,
        D283_SV_CVW2 = 283,

        D284_SV_CVS1 = 284,
        D285_SV_CVS2 = 285,
        /// <summary>
        /// [D286] 기판정지지연시간
        /// </summary>
        D286_SV_DELAY_TIME_PCB_STOP = 286,
        /// <summary>
        /// [D287]  PPM 설정 값
        /// </summary>
        D287_SV_AIR = 287,
        D291_SV_SSMC_SMEMA_BLOCK1 = 291,
        D292_SV_SSMC_SMEMA_BLOCK2 = 292,

        // 400

        D404_SV_AL_O2Alarm1Set = 404,
        D405_gwKyuyuOn = 405,
        D406_gwKyuyuTime = 406,
        D407_gwKyuyuEnd = 407,
        D409_MAINTENANCE_RESET_SWITCH = 409, //1CH
        D446_PV_PCB_IN_CNT_3 = 446,
        D447_PV_PCB_OUT_CNT_3 = 447,
        D448_PV_PCB_IN_CNT_4 = 448,
        D449_PV_PCB_OUT_CNT_4 = 449,

        // 600

        D670_ActiveDurationOfBwdBA0 = 670,
        D671_ActiveDurationOfBwdBA1,
        D672_ActiveDurationOfBwdBA2,
        D673_ActiveDurationOfBwdBA3,

        // 1000

        D1005_PV_N2InnerPurity = 1005,
        D1006_SV_N2_QUICK_CHARGE = 1006,

        /// <summary>
        /// 기판 낙하 에러 검출에 사용되는 설정. 기판 모니터링 로직에서 1비트 쉬프트 될 때 엔코더 몇 펄스인지 계산한 값이다.
        /// </summary>
        D1153_SV_PulsePerBit = 1153,
        #endregion

        #region Input 1200 ~ 1299, PLC => MMI

        // 261030 jdh 동아전기부품
        // 바코드 모든 알람(W496.00) -> PLC에 미러링 추가해야함
        D1155_Alarm_ScannerErrorAll = 1155,

        /// <summary>
        /// Motor Overheat Error
        /// </summary>
        D1201_PV_AL_ERROR_MOTOR = 1201,
        D1202_PV_AL_ERROR_SCANNER1 = 1202,
        D1203_PV_AL_ERROR_SCANNER2 = 1203,
        D1204_PV_AL_ERROR_SCANNER3 = 1204,
        /// <summary>
        /// D1205.00(W465.00) -> [SSMD] No PGM exists 
        /// D1205.01(W465.01) -> [SSMD] ADC Host Error 
        /// D1205.02(W465.02) -> Anti-conveyor Width Tolerance Error 
        /// D1205.03(W465.03) -> Anti-conveyor Width Error 
        /// D1205.04(W465.04) -> Suction SV & PV Error 
        /// D1205.05(W465.05) -> [RPMS] COM Error
        /// D1205.06(W465.06) -> [RPMS] RPM Error
        /// D1205.07(W465.07) -> MES 미응답 에러 플래그, [SSMD] MES 통신 두절
        /// D1205.08(W465.08) -> [SK] 1L Barcode Error 
        /// D1205.09(W465.09) -> [SK] 2L Barcode Error 
        /// D1205.10(W465.10) -> [SK] 3L Barcode Error 
        /// D1205.11(W465.11) -> [SK] 4L Barcode Error 
        /// D1205.12(W465.12) -> [SK] 1L Scanner Error 
        /// D1205.13(W465.13) -> [SK] 2L Scanner Error 
        /// D1205.14(W465.14) -> [SK] 3L Scanner Error 
        /// D1205.15(W465.15) -> [SK] 4L Scanner Error 
        /// </summary>
        D1205_AlarmOccurred3 = 1205,
        /// <summary>
        /// <para>D1206.00(W466.00) : SSMD - Barcode Reading Activate.</para>
        /// <para>D1206.01(W466.01) : NA.</para>
        /// <para>D1206.02(W466.02) : NA.</para>
        /// <para>D1206.03(W466.03) : NA.</para>
        /// <para>D1206.04(W466.04) : SMEMA 1 Blocking.</para>
        /// <para>D1206.05(W466.05) : SMEMA 2 Blocking.</para>
        /// <para>D1206.06(W466.06) : SMEMA 3 Blocking.</para>
        /// <para>D1206.07(W466.07) : SMEMA 4 Blocking.</para>
        /// <para>D1206.08(W466.08) : SMEMA 1 Output State.</para>
        /// <para>D1206.09(W466.09) : SMEMA 2 Output State.</para>
        /// <para>D1206.10(W466.10) : SMEMA 3 Output State.</para>
        /// <para>D1206.11(W466.11) : SMEMA 4 Output State.</para>
        /// <para>D1206.12(W466.12) : SMEMA 1 Toggle Switch.</para>
        /// <para>D1206.13(W466.13) : SMEMA 2 Toggle Switch.</para>
        /// <para>D1206.14(W466.14) : SMEMA 3 Toggle Switch.</para>
        /// <para>D1206.15(W466.15) : SMEMA 4 Toggle Switch.</para>
        /// <para>D1206.00(W476.00) : [SkHynixIcheon] 앞장비 SMEMA 1 ON</para>
        /// <para>D1206.01(W476.01) : [SkHynixIcheon] 앞장비 SMEMA 2 ON</para>
        /// <para>D1206.02(W476.02) : [SkHynixIcheon] 앞장비 SMEMA 3 ON</para>
        /// <para>D1206.03(W476.03) : [SkHynixIcheon] 앞장비 SMEMA 4 ON</para>
        /// <para>D1206.04(W476.04) : [SkHynixIcheon] SMEMA 1 Blocking.</para>
        /// <para>D1206.05(W476.05) : [SkHynixIcheon] SMEMA 2 Blocking.</para>
        /// <para>D1206.06(W476.06) : [SkHynixIcheon] SMEMA 3 Blocking.</para>
        /// <para>D1206.07(W476.07) : [SkHynixIcheon] SMEMA 4 Blocking.</para>
        /// <para>D1206.08(W476.08) : [SkHynixIcheon] SMEMA 1 Output State.</para>
        /// <para>D1206.09(W476.09) : [SkHynixIcheon] SMEMA 2 Output State.</para>
        /// <para>D1206.10(W476.10) : [SkHynixIcheon] SMEMA 3 Output State.</para>
        /// <para>D1206.11(W476.11) : [SkHynixIcheon] SMEMA 4 Output State.</para>
        /// <para>D1206.12(W476.12) : [SkHynixIcheon] SMEMA 1 Toggle Switch.</para>
        /// <para>D1206.13(W476.13) : [SkHynixIcheon] SMEMA 2 Toggle Switch.</para>
        /// <para>D1206.14(W476.14) : [SkHynixIcheon] SMEMA 3 Toggle Switch.</para>
        /// <para>D1206.15(W476.15) : [SkHynixIcheon] SMEMA 4 Toggle Switch.</para>
        /// </summary>
        D1206_BarcodeSystemSwitch = 1206,
        /// <summary>
        /// <para> D1207.00(W467.00) #35 -> [SSMD] No PGM exists</para>
        /// <para> D1207.01(W467.01) #36 -> [SSMD] ADC Host Error</para>
        /// <para> D1207.02(W467.02) #37 -> anti conveyor width tollerance error</para>
        /// <para> D1207.03(W467.03) #38 -> Anti Conveyor Width error</para>
        /// <para> D1207.04(W467.04) #39 -> SUCTION SV & PV ERROR</para>
        /// <para> D1207.05(W467.05) #40 -> [RPMS] COM Error</para>
        /// <para> D1207.06(W467.06) #41 -> [RPMS] RPM Error</para>
        /// <para> D1207.07(W467.07) #42 -> [PJ] MES 미응답 에러(MES TIMEOUT), [SSMD] MES 통신 두절</para>
        /// <para> D1207.08(W467.08) #43 -> 1L Barcode Error </para>
        /// <para> D1207.09(W467.09) #44 -> 2L Barcode Error </para>
        /// <para> D1207.10(W467.10) #45 -> 3L Barcode Error </para>
        /// <para> D1207.11(W467.11) #46 -> 4L Barcode Error </para>
        /// <para> D1207.12(W467.12) #47 -> 1L Scanner Error </para>
        /// <para> D1207.13(W467.13) #48 -> 2L Scanner Error </para>
        /// <para> D1207.14(W467.14) #49 -> 3L Scanner Error </para>
        /// <para> D1207.15(W467.15) #50 -> 4L Scanner Error </para>
        /// </summary>
        D1207_AlarmButtons3 = 1207,
        /// <summary>
        /// <para> D1209.00 (W469.00) -> 1L SMEMA State </para>
        /// <para> D1209.01 (W469.01) -> 2L SMEMA State </para>
        /// <para> D1209.02 (W469.02) -> 3L SMEMA State </para>
        /// <para> D1209.03 (W469.03) -> 4L SMEMA State </para>
        /// 
        /// <para> D1209.04 (W469.04) -> 1L Trigger Sensor State </para>
        /// <para> D1209.05 (W469.05) -> 2L Trigger Sensor State </para>
        /// <para> D1209.06 (W469.06) -> 3L Trigger Sensor State </para>
        /// <para> D1209.07 (W469.07) -> 4L Trigger Sensor State </para>
        /// </summary>
        D1209_ScannerTriggerSensorState = 1209,
        /// <summary>
        /// [W470] Auto Clean => 0 = Off, 1 = On
        /// </summary>
        D1210_AutoCleanExhaustFanPower = 1210,
        D1211_ForceBuzzerOn,
        /// <summary>
        /// [삼성무선] 대기 순도 밸브 OPEN 스위치
        /// </summary>
        D1212_UseAtmospherePuritySwitch = 1212,
        /// <summary>
        /// D1213.00 = NA
        /// D1213.00 = NA
        /// D1213.00 = NA
        /// D1213.00 = NA
        /// D1213.00 = NA
        /// D1213.00 = NA
        /// D1213.00 = NA
        /// D1213.00 = NA
        /// D1213.00 = NA
        /// D1213.00 = NA
        /// D1213.00 = NA
        /// D1213.00 = NA
        /// D1213.00 = NA
        /// D1213.00 = NA
        /// D1213.00 = NA
        /// D1213.00 = NA
        /// </summary>
        D1213_Buttons = 1213,
        /// <summary>
        /// [삼성광주] 수동 모드에서 타워 램프 끄기
        /// </summary>
        D1214_TurnOffTowerLampToggle = 1214,
        /// <summary>
        /// [W475] Sleep Mode => 0 = wakeup, 1 = sleep Lv1, 2 = sleep Lv2
        /// </summary>
        D1215_SleepModeState = 1215,
        /// <summary>
        /// 00 => notify
        /// 01 => warning
        /// 02 => critical warning
        /// 03 => critical alarm
        /// </summary>
        D1216_ManualAlarmOn = 1216,
        /// <summary>
        /// 00 => R
        /// 01 => Y
        /// 02 => G
        /// </summary>
        D1217_ManualTowerLampOn = 1217,



        /// <summary>
        /// 13CH, [AlarmSettings[20~32]]
        /// <para> D1220 = [D43_03] 안티 컨베이어 폭 제한 초과 </para>
        /// <para> D1221 = [D43_10] 고온 에러 </para>
        /// <para> D1222 = [d43_13] 기판 낙하 타임 오버 </para>
        /// <para> D1223 = [d43_14] 온도 상한 타임 오버 </para>
        /// <para> D1224 = [d43_15] 화재 경보 에러 </para>
        /// <para> D1225 = [d44_01] 에어 압력 낮음 </para>
        /// <para> D1226 = [d44_03] 세이프티 컨트롤러 에러 </para>
        /// <para> D1227 = [d44_04] 배기 정지 에러 </para>
        /// <para> D1228 = [D44_06] 컨베이어 폭 허용 범위 초과    </para>
        /// <para> D1229 = [D44_07] RS485 타임 아웃                      </para>
        /// <para> D1230 = [D44_14] 정전 에러               | (TRN3B92SD에서만) 사용불가. 실수로 추가.            </para>
        /// <para> D1231 = [D44_15] O2 분석기 유량 에러     | (TRN3B92SD에서만) [D44_14] 정전 에러                </para>
        /// <para> D1232 =                                  | (TRN3B92SD에서만 사용) [D44_15] O2 분석기 유량 에러 </para>
        /// </summary>
        D1220_12CH_AlarmLevels2 = 1220,

        /// <summary>
        /// [Tower Settings]
        /// <para>D1233 = Auto Mode                                                     </para>
        /// <para>D1234 = Auto Stop Mode                                                </para>
        /// <para>D1235 = Manual                                                        </para>
        /// <para>D1236 = Stop                                                          </para>
        /// <para>D1237 = Clean                                                         </para>
        /// <para>D1238 = Bypass                                                        </para>
        /// <para>D1239 = Input Waiting TimeReflow StabilizedInput Waiting Time         </para>
        /// <para>D1240 = Temperature StabilizedBypass                                  </para>
        /// <para>D1241 = Reflow StabilizedInput Waiting Time                           </para>
        /// </summary>
        D1233_9CH_TowerSettings = 1233,

        /// <summary>
        /// [삼성무선] 제품 대기 경광등 시간
        /// </summary>
        D1242_PcbInputWaitTime = 1242,

        /// <summary>
        /// Only Write.
        /// <para> D1246.00 = Buzzer Manual Switch</para>
        /// </summary>
        D1246_BuzzerSwitch = 1246,
        /// <summary>
        /// D1247.0 = Alarm Manual Switch, 부저 + 적색 경광등 + 스메마 차단. (PLC에 추가 필요)
        /// </summary>
        D1247_AlarmSwitch = 1247,

        /// <summary>
        /// [삼성무선] 제품 대기 경광등 상태
        /// </summary>
        D1255_PcbInputWaitState = 1255,
        /// <summary>
        /// 기존에 컨베이어 길이를 변경후 적용하면 PLC를 재가동시켜야 하는 과정을 생략하고, 바로 적용될 수 있도록 버튼을 추가.
        /// </summary>
        D1256_ConveyorLengthApplyButton = 1256,

        // [ALARMS 4]
        /// <summary>
        /// <para>D1257.00 - 도어 쿨링 팬 오류 (X312)    </para>
        /// <para>D1257.01 - 도어 오픈 에러 (X313)       </para>
        /// <para>D1257.02 - 장비 안정화 지연 에러   </para>
        /// <para>D1257.03 -                           </para>
        /// <para>D1257.04 -                           </para>
        /// <para>D1257.05 -                           </para>
        /// <para>D1257.06 -                           </para>
        /// <para>D1257.07 -                           </para>
        /// <para>D1257.08 - 파멕스 쿨링 버퍼 통신 에러   </para>
        /// <para>D1257.09 -                           </para>
        /// <para>D1257.10 -                           </para>
        /// <para>D1257.11 -                           </para>
        /// <para>D1257.12 -                           </para>
        /// <para>D1257.13 -                           </para>
        /// <para>D1257.14 -                           </para>
        /// <para>D1257.15 -                           </para>
        /// </summary>
        D1257_AlarmButtons4 = 1257,
        /// <summary>
        /// <para>D1257.00 - 도어 쿨링 팬 오류 (X312) </para>
        /// <para>D1257.01 - 도어 오픈 에러 (X313) </para>
        /// <para>D1257.02 - 장비 안정화 지연 에러 </para>
        /// <para>D1257.03 - [X1106_X1107 (TRN3A124S)] 입출구 배기 모터 동작 에러 </para>
        /// <para>D1257.04 - [X1006(삼성전자 무선/삼성전자VD)] HEATER 과전류 (OCR) 알람 </para>
        /// <para>D1257.05 - [X100] 변압기 과열 에러 </para>
        /// <para>D1257.06 - [X315 (삼성전자 무선)] UISYS Error </para>
        /// <para>D1257.07 - [X1200] 핸드 벨브 압력 에러 </para>
        /// <para>D1257.08 - 파멕스 쿨링 버퍼 통신 에러 </para>
        /// <para>D1257.09 - 통신 에러 : PLC 2 </para>
        /// <para>D1257.10 - 통신 에러 : 배기 덕트 제어 용 스텝 모터 </para>
        /// <para>D1257.11 - MES Alarm Occurred </para>
        /// <para>D1257.12 - SMC Flow Rate Error </para>
        /// <para>D1257.13 - 질소 유량계 에러 </para>
        /// <para>D1257.14 - 레귤레이터 압력 에러 </para>
        /// <para>D1257.15 - 배기 덕트 압력 에러 </para>
        D1258_AlarmOccurred4 = 1258,
        D1259_16CH_AlarmLevels4 = 1259, //D1259 ~ D1274

        D1275_D44AlarmButtons = 1275,
        D1276_D43AlarmButtons = 1276,
        /// <summary>
        /// [D1277.00] Motor Error On
        /// [D1277.01] Scanner Error On
        /// </summary>
        D1277_MotorAndScannerAlarmButton = 1277,
        /// <summary>
        /// 제이엘텍/대전에서 제품 바코드 스캔 위치 센서의 입력 신호를 받을 목적으로 사용.
        /// 제이엘텍에서는 X001에 포토 센서 신호를 연결해서 PLC에서 D1278.00에 연결했다.
        /// 다른 곳에서도 사용해도 된다.
        /// </summary>
        D1278_ScanPositionSensorInput = 1278,

        // 261105 jdh 알람레벨5 추가
        D1279_AlarmButtons5 = 1279,
        D1280_AlarmOccurred5 = 1280,

        // 261107 jdh 알람5 단계 및 경광등 설정 (D1283~D1298)
        D1283_16CH_AlarmLevels5 = 1283,
        D1284_16CH_AlarmLevels5_01 = 1284,
        D1285_16CH_AlarmLevels5_02 = 1285,
        D1286_16CH_AlarmLevels5_03 = 1286,
        D1287_16CH_AlarmLevels5_04 = 1287,
        D1288_16CH_AlarmLevels5_05 = 1288,
        D1289_16CH_AlarmLevels5_06 = 1289,
        D1290_16CH_AlarmLevels5_07 = 1290,
        D1291_16CH_AlarmLevels5_08 = 1291,
        D1292_16CH_AlarmLevels5_09 = 1292,
        D1293_16CH_AlarmLevels5_10 = 1293,
        D1294_16CH_AlarmLevels5_11 = 1294,
        D1295_16CH_AlarmLevels5_12 = 1295,
        D1296_16CH_AlarmLevels5_13 = 1296,
        D1297_16CH_AlarmLevels5_14 = 1297,
        D1298_16CH_AlarmLevels5_15 = 1298,

        #endregion

        #region Output 1300 ~ 1399, MMI => PLC
        /// <summary>
        /// [D1300] 기판낙하지연시간
        /// </summary>
        D1300_SV_DELAY_TIME_PCB_DROP = 1300,
        D1301,
        D1302,
        // [ALARMS 3]
        D1303_16CH_AlarmLevels3 = 1303, // D1303 ~ D1318
        D1319_Blink = 1319,
        /// <summary>
        /// MMI는 항상 이 주소를 0으로 바꾼다. PLC는 이 주소를 계속 1로 바꾸고 3분동안 0으로 안바뀌면 부저와 적색경광등, 스메마 차단을 한다. MMI가 다시 켜지면 발생했던 것은 다시 종료된다.
        /// 0으로 바꿔서 PLC의 3분 타이머를 리셋 시킨다.
        /// </summary>
        D1320_MMIQuitCheckFlag = 1320,

        /// <summary>
        /// 0 = R
        /// 1 = Y
        /// 2 = G
        /// </summary>
        D1321_Alarm5_TowerLamp,

        /// <summary>
        /// 0 = Lv1
        /// 1 = Lv2
        /// 2 = Lv3
        /// 3 = Lv4
        /// 4 = Lv5
        /// 15 = 나머지 알람.
        /// </summary>
        D1322_Alarm5_AlarmLevel,

        #endregion

        #region 기타
        D1504_2CH_PV_POWER_TOTAL = 1504, //DWord 0xffffffff (32bit)
        D1512_2CH_PV_POWER_NOW = 1512, //DWord 0xffffffff (32bit)
        D1522_SV_TOP_MOTOR_SEN_USE = 1522,
        //gwMotorSensorBottomUse = 1523,
        //gwMotorSensorCoolUse = 1524,
        D1525_PV_BOT_MOTOR_SEN_VAL = 1525,
        D1526_PV_TOP_MOTOR_SEN_VAL = 1526,
        /// <summary>
        /// W452
        /// 00 ~ 09 == OVER HEATING STATE OF COOLING MOTORS
        /// 10 ~ 12 == OVER HEATING STATE OF FMS CYCLE MOTORS
        /// </summary>
        D1527_PV_COOLING_MOTOR_SEN_VAL = 1527,
        D1528_SV_MOTOR_SEN_USE = 1528,
        /// <summary>
        /// W456 => D1529
        /// MAX. 6 EA
        /// 00 ~ 05 == SENSOR STATE OF FMS COOLING MOTORS
        /// </summary>
        D1529_FMS_MOTION_STATES = 1529,
        D1530_UPPER_OVERHEAT_SENSOR_ENABLES = 1530,
        D1531_LOWER_OVERHEAT_SENSOR_ENABLES = 1531,
        D1532_COOL_OVERHEAT_SENSOR_ENABLES = 1532,
        D1541_FMS_MOTION_ENABLE_FLAG = 1541,

        D1730_2CH_N2_FLOW_TOTAL = 1730, //DWord 0xffffffff (32bit), 적산 유량

        D1870_2CH_N2_FLOW_NOW = 1870,   //DWord 0xffffffff (32bit), 분당 유량

        // 2000

        ///<summary> 
        ///[D2300] 온도 에러 상한값. Temperature Uppper Limit. 
        ///</summary>
        D2300_16CH_SV_TMP_UPPER_ERROR_EX = 2300,
        D2316_16CH_SV_TMP_UPPER_ERROR_EX = 2316,
        ///<summary>
        ///[D2350] 온도 경고 상한값. Temperature Upper Warning.
        ///</summary>
        D2350_16CH_SV_TMP_UPPER_WARNING_EX = 2350,
        D2366_16CH_SV_TMP_UPPER_WARNING_EX = 2366,
        ///<summary> 
        ///[D2400] 온도 에러 하한값. Temperature Lower Limit. 
        ///</summary>
        D2400_16CH_SV_TMP_LOWER_ERROR_EX = 2400,
        D2416_16CH_SV_TMP_LOWER_ERROR_EX = 2416,
        ///<summary>
        ///[D2450] 온도 경고 하한값. Temperature Lower Warning.
        ///</summary>
        D2450_16CH_SV_TMP_LOWER_WARNING_EX = 2450,
        D2466_16CH_SV_TMP_LOWER_WARNING_EX = 2466,

        // 3000

        ///<summary>
        /// [D3600] 컨베이어 갯수
        ///</summary>
        D3600_ConveyorCount = 3600,
        ///<summary>
        /// [D3601] 안티 컨베이어 갯수
        ///</summary>
        D3601_AntiConveyorCount = 3601,

        /// <summary>
        /// <para>0 = STD_TSM_READY</para>
        /// <para>1 = 1L 제품감지 플래그</para>
        /// <para>2 = 1L 스케너 OK</para>
        /// <para>5 = 2L 제품감지 플래그</para>
        /// <para>6 = 2L 스캐너 OK</para>
        /// </summary>
        D3602_STD_TSM_BARCODE = 3602,

        //lkb 261125 제품배출 허용시간 추가
        /// <summary>
        /// 스캐너 재품배출 허용시간
        /// </summary>
        D3603_ProductExitTimeout = 3603,

        // 260307 jdh 전시회
        ///<summary>
        /// [D3605] N2 압력 (N2 Pressure)
        ///</summary>
        D3605_N2Pressure = 3605,
        ///<summary>
        /// [D3610] 입구 유량 SV (Front Zone Flow Rate SV)
        ///</summary>
        D3610_FrontZoneFlowRateSv = 3610,
        ///<summary>
        /// [D3611] 출구 유량 SV (Exit Zone Flow Rate SV)
        ///</summary>
        D3611_ExitZoneFlowRateSv = 3611,
        ///<summary>
        /// [D3615] 입구 유량 PV (Front Zone Flow Rate PV)
        ///</summary>
        D3615_FrontZoneFlowRatePv = 3615,
        ///<summary>
        /// [D3616] 출구 유량 PV (Exit Zone Flow Rate PV)
        ///</summary>
        D3616_ExitZoneFlowRatePv = 3616,
        ///<summary>
        /// <para>[D3620] O2 분석기에서 사용할 솔밸브 동작 </para>
        /// <para>[D3620.00] Front Zone 솔밸브 동작 </para>
        /// <para>[D3620.01] Exit Zone 솔밸브 동작 </para>
        /// <para>[D3620.02] Reflow 솔밸브 동작 </para>
        /// <para>[D3620.03] 공급 순도 솔밸브 동작 </para>
        /// <para>[D3620.04] </para>
        /// <para>[D3620.05] </para>
        /// <para>[D3620.06] </para>
        /// <para>[D3620.07] </para>
        /// <para>[D3620.08] </para>
        /// <para>[D3620.09] </para>
        /// <para>[D3620.10] </para>
        /// <para>[D3620.11] </para>
        /// <para>[D3620.12] </para>
        /// <para>[D3620.13] </para>
        /// <para>[D3620.14] </para>
        /// <para>[D3620.15] SMC Flow Rate Controler 옵션 사용 여부 설정 </para>
        ///</summary>
        D3620_O2AnalyzerSolValveState = 3620,

        //261021 lkb TRN 압력알람 추가
        D3635_N2PressureLowerLimit = 3635,
        D3636_N2PressureUpperLimit= 3636,

        // 4000

        D4170_ResetAccumulatedPower = 4170,
        D4171_ResetAccumulatedFlow = 4171,

        D4300_AccumulatedPower_Jan = 4300,          // 01월
        D4328_AccumulatedPower_Aug = 4328,          // 08월
        D4440_AccumulatedPowerTotal12Months = 4440, // 01-12월 합
        D4450_AccumulatedPowerLastYear = 4450,      // 작년 합
        D4500_AccumulatedPowerThisYear = 4500,      // 금년 합
        D4800_AccumulatedPowerDay01 = 4800,         // 01일
        D4830_AccumulatedPowerDay16 = 4830,         // 16일
        D4860_AccumulatedPowerDay31 = 4860,         // 31일

        D4600_AccumulatedFlow_Jan = 4600,           // 01월
        D4628_AccumulatedFlow_Aug = 4628,           // 08월
        D4740_AccumulatedFlow_Total12Months = 4740, // 01-12월 합
        D4750_AccumulatedFLow_LastYear = 4750,      // 작년 합
        D4760_AccumulatedFlow_ThisYear = 4760,      // 금년 합
        D4900_AccumulatedFlow_Day01 = 4900,         // 01일
        D4930_AccumulatedFlow_Day16 = 4930,         // 16일
        D4960_AccumulatedFlow_Day31 = 4960,         // 31일

        //gwReadBarcode =  4985,
        //gwUseBarcode =  4986,
        //gwBarcodeStart = 4969, // 4969 ~ 4984

        // 5000

        D5001_ConveyorSpeedPulse = 5001, // BCD값. 1분 당 1미터 속도의 0.5초 당 펄스 수 [pulse * rotation / meter * second]

        D5401_22CH_SV_SMEMA_SETTING = 5401, // 22CH
                                            //SMEMA_SETTING_RPPM_SPECOUT = 5420,
                                            //SMEMA_SETTING_MOTOR_STOP = 5421,
                                            //SMEMA_SETTING_BARCODE = 5422,
        D5500_SV_JOB_NAME = 5500,
        D5520_16CH_PV_BRCD_DATA1 = 5520, // 16CH
        /// <summary>
        /// OK: 0x0001 (output the scanner pass), 
        /// NG: 0x0002 (output the scanner error).
        /// </summary>
        D5548_SV_BRCD_RESET_1 = 5548,
        /// <summary>
        /// Not use:   0x0000, 
        /// NET Check: 0x0001, 
        /// PLC Check: 0x0002.
        /// </summary>
        D5549_SV_BRCD_USE = 5549,
        D5570_16CH_PV_BRCD_DATA2 = 5570, // 16CH
        D5598_SV_BRCD_RESET_2 = 5598,
        D5620_16CH_PV_BRCD_DATA3 = 5620, // 16CH
        D5648_SV_BRCD_RESET_3 = 5648,
        D5670_16CH_PV_BRCD_DATA4 = 5670, // 16CH
        D5698_SV_BRCD_RESET_4 = 5698,

        // 6000~6499 : PLC 모니터링으로 사용.
        D6001_X1 = 6001,
        D6002,
        D6003,
        D6004,
        D6005,
        D6006,
        D6007_ASE_FwdEquipReady = 6007,
        D6010_SV_ANTI_WARP_SET_PNT = 6010,
        D6012_SV_ANTI_WARP_PIN_POINT_F = 6012,
        D6014_SV_ANTI_WARP_OFFSET = 6014,
        D6016_SV_ANTI_WARP_LIMIT_F = 6016,
        D6018_SV_ANTI_WARP_PCB_LENG_F = 6018,

        // DebugLog에 사용 중.
        D6100_IO_00 = 6100,
        D6101_IO_01 = 6101,
        D6102_IO_02 = 6102,
        D6103_IO_03 = 6103,

        D6104_IO_04 = 6104,
        D6105_IO_05 = 6105,
        D6106_IO_06 = 6106,
        D6107_IO_07 = 6107,

        D6108_IO_08 = 6108,
        D6109_IO_09 = 6109,
        D6110_IO_10 = 6110,
        D6111_IO_11 = 6111,

        D6112_IO_12 = 6112,
        D6113_IO_13 = 6113,
        D6114_IO_14 = 6114,
        D6115_IO_15 = 6115,

        D6116_6131_DebugLog = 6116,
        D6132_IO_16 = 6132,

        D6180_SV_ANTI_WARP_PCB_LENG_R = 6180,
        D6188_SV_ANTI_WARP_PIN_POINT_R = 6188,
        D6196_SV_ANTI_WARP_LIMIT_R = 6196,

        // 6500~6999: PLC 명령으로 사용.

        // 7000

        D7250_32CH_HeaterOutput = 7250, // 7250~7281
                                        //D7550_32CH_TmpOffset_RD = 7550,
        D7900_32CH_TmpOffset_WT = 7900,

        // 8000

        D8100_32CH_EfficiencyOfHeaters = 8100,
        D8200_ACW_SV1 = 8200,
        D8204_ACW_ORG_SV = 8204,
        D8206_ACW_OFFSET = 8206,
        D8212_ACW_PV1 = 8212,
        D8290_ACW_TOLERANCE = 8290,
        D8300_ACW_SV2 = 8300,
        D8308_ACW_PV2 = 8308,

        // 9000

        D9100_PV_FMS_CIRCULATION_TEMPERATURE0 = 9100,
        D9101_PV_FMS_CIRCULATION_TEMPERATURE1 = 9101,
        D9102_PV_FMS_CIRCULATION_TEMPERATURE2 = 9102,
        D9103_PV_FMS_CIRCULATION_TEMPERATURE3 = 9103,


        /// <summary>
        /// [D9500] Use the decimal point value of Blow Motor Speed(BMS).
        /// </summary>
        D9500_PV_BMS_DECIMAL_POINT_VALUE = 9500,
        #endregion

    }

    public partial class REF
    {

        public enum D35
        {
            B00_AUTO_RUN_SWITCH = 0,
            B01_AUTO_STOP_SWITCH,
            B02_MANUAL_RUN_SWITCH,
            B03_MANUAL_STOP_SWITCH,
            B04_BYPASS_SWITCH,
            B05_,
            B06_,
            B07_,
            B08_ALARM_RESET_SWITCH,
            B09_BUZZER_OFF_SWITCH,
            B10_MAIN_POWER_SWITCH,
            B11_PSA_POWER_SWITCH,
            B12_PSA_VALVE_SWITCH,
            B13_,
            B14_,
            B15_,
        }

        public enum D36
        {
            B00_BMS1_POW_SWITCH = 0,
            B01_BMS2_POW_SWITCH,
            B02_BMS3_POW_SWITCH,
            B03_BMS4_POW_SWITCH,
            B04_BMS5_POW_SWITCH,
            B05_,
            B06_,
            B07_,
            B08_,
            B09_,
            B10_,
            B11_,
            B12_CVS1_POW_SWITCH = 12,
            B13_AIR_POW_SWITCH,
            B14_CVS2_POW_SWITCH,
            B15_,
        }

        public enum D39
        {
            B00_TMP_ACTIVATE_SWITCH = 0,
            B01_ALM_ACTIVATE_SWITCH,
            B02_BMS_ACTIVATE_SWITCH,
            B03_AIR_ACTIVATE_SWITCH,
            B04_CVW1_ACTIVATE_SWITCH,
            B05_ACW_ACTIVATE_SWITCH,
            B06_CVW2_ACTIVATE_SWITCH,
            B07_,
            B08_N2QICK_ACTIVATE_SWITCH,
            B09_AIR_MODE,
            B10_AIR_PERCENT,
            B11_AIR_PPM,
            B12_SUB_MOTOR_OFF_SWITCH,
            B13_PCB_MONITOR_RESET_SWITCH,
            B14_PROFILE_ALM_ACTIVATE_SWITCH,
            B15_PROFILE_ERR_ACTIVATE_SWITCH,
        }

        public enum D40
        {
            B00_TC_CALIB_AUTO_SWITCH = 0,
            B01_TC_CALIB_STOP_SWITCH,
            B02_O2_CALIB_AUTO_SWITCH,
            B03_O2_CALIB_STOP_SWITCH,
            B04_LUBRIC_AUTO_TOGGLE_SWITCH,
            B05_LUBRIC_STOP_TOGGLE_SWITCH,
            B06_,
            B07_,
            B08_ACW1_ACTIVATE_SWITCH,
            B09_ACW2_ACTIVATE_SWITCH,
            B10_,
            B11_,
            B12_,
            B13_,
            B14_,
            B15_TMP_OFFSET_WRITING_SWITCH,
        }

        public enum D42
        {
            B00_PCB_DROP_HEAT_STOP_ENA = 0,
            B01_TMP_ERR_HEAT_STOP_ENA,
            B02_CVW_BUZ_ENA,
            B03_COVER_BUZ_ENA,
            B04_PSA_ENA,
            B05_PART_RUN_ENA,
            B06_,
            B07_,
            B08_,
            B09_,
            B10_,
            B11_,
            B12_,
            B13_,
            B14_,
            B15_,
        }

        public enum ALARM_TOGGLE
        {
            B00_SsmdNoPgmExists = 0,
            B01_SsmdAdcHostErr,
            B02_AntiCvwTolErr,
            B03_AntiCvwErr,
            B04_RTSM_ERROR,
            B05_BmMonitorCommError,
            B06_BmMotorOperatingError,
            B07_MesNoResponseError,
            B08_SK_BARCODE_ERR_1,
            B09_SK_BARCODE_ERR_2,
            B10_SK_BARCODE_ERR_3,
            B11_SK_BARCODE_ERR_4,
            B12_SK_SCANNER_ERR_1,
            B13_SK_SCANNER_ERR_2,
            B14_SK_SCANNER_ERR_3,
            B15_SK_SCANNER_ERR_4,
        }

        public enum SLEEP_MODE_STATE
        {
            Normal = 1,
            Sleep1 = 2,
            Sleep2 = 4,
        }
    }
}
