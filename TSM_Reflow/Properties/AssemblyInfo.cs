using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// 어셈블리의 일반 정보는 다음 특성 집합을 통해 제어됩니다.
// 어셈블리와 관련된 정보를 수정하려면
// 이 특성 값을 변경하십시오.
[assembly: AssemblyTitle("TSM_Reflow")]
[assembly: AssemblyDescription("")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("TSM Co.,Ltd.")]
[assembly: AssemblyProduct("TSM_Reflow")]
[assembly: AssemblyCopyright("Copyright ©  2012. TSM Co.,Ltd.")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]

//[assembly: log4net.Config.XmlConfiguratorAttribute( ConfigFile = "log4net_MMI.xml", Watch = true )]

// ComVisible을 false로 설정하면 이 어셈블리의 형식이 COM 구성 요소에 
// 표시되지 않습니다. COM에서 이 어셈블리의 형식에 액세스하려면 
// 해당 형식에 대해 ComVisible 특성을 true로 설정하십시오.
[assembly: ComVisible(false)]

// 이 프로젝트가 COM에 노출되는 경우 다음 GUID는 typelib의 ID를 나타냅니다.
[assembly: Guid("08f0ac36-1ddd-4056-a512-5e1c30363d64")]

// 어셈블리의 버전 정보는 다음 네 가지 값으로 구성됩니다.
//
//      주 버전
//      부 버전 
//      빌드 번호
//      수정 버전
//
// 모든 값을 지정하거나 아래와 같이 '*'를 사용하여 빌드 번호 및 수정 버전이 자동으로
// 지정되도록 할 수 있습니다.
// [assembly: AssemblyVersion("1.0.*")]
//lkb 26.02.26 7.33.8 -> 7.33.9 버전업
//lkb 26.05.18 7.33.16-> 7.33.17 버전업
//ssy 26.05.22 7.33.17-> 7.33.18 버전업

//ssy 26.05.22 7.33.17 -> 7.33.21 버전업
//ssy 26.06.30 7.33.21 -> 7.33.22 버전업
//ssy 26.07.10 7.33.22 -> 7.33.23 버전업 - TATA 섹젬 안정화 버전
//ssy 26.07.10 7.33.23 -> 7.33.24 버전업 - TATA 섹젬 현장 통신 안정화
//jdh 26.07.21 7.33.24 -> 7.33.25 버전업 - 일진전자 MES 수정
//jdh 26.07.27 7.33.26 -> 7.33.27 버전업 - RTSM, RTPM, RPPM 연결 안됐을 경우 알람 발생하게 수정
//ssy 26.07.31 7.33.27 -> 7.33.28 버전업 - SK하이닉스 이천 연속 PCB 투입 인터록 보강
//jdh 26.08.21 7.33.28 -> 7.33.29 버전업 - LG이노텍 광주 RMS Lv4 설정시 레시피 선택이 가능한 버그 수정
//lkb 26.09.09 7.33.29 -> 7.33.30 버전업 - 알람정보 추가 확인 기능 추가  
//jdh 26.08.21 7.33.30 -> 7.33.31 버전업 - 동아전기부품 MES 레시피 폼까지 완료. PLC 통신 알람 발생시 한줄로 표시하게 수정
//jdh 26.08.21 7.33.31 -> 7.33.32 버전업 - 한양 반도체(HanYangSemiConductorVietnam) 내용 수정
//lkb 26.10.14 7.33.32 -> 7.33.33 버전업 - 나무가 고객사 옵션 추가
//lkb 26.10.14 7.33.33 -> 7.33.34 버전업 - (신규)N2 발란스 모드 기능 추가
//jdh 26.11.07 7.33.34 -> 7.33.35 버전업 - Alarm5 추가
//lkb 26.10.14 7.33.35 -> 7.33.36 버전업 - 체인오일 자동급유 기능 추가
//jdh 26.11.17 7.33.36 -> 7.33.37 버전업 - Auto Stop과 Stop시에는 RTPM,RPPM,RTSM 연결 끊김 발생시 알람 발생안되게 수정
//jdh 26.11.19 7.33.37 -> 7.33.38 버전업 - DKT 이머전시 CIO영역 Read -> D영역 Read로 수정 및 DKT 코드 전체적인 수정
//jdh 26.11.20 7.33.38 -> 7.33.39 버전업 - 알람 메세지 수정(커버 레버 리밋 센서 알람, 커버 실린더 압력 알람)
//lkb 26.11.20 7.33.39 -> 7.33.40 버전업 - 삼현 바코드 로직 수정
//jdh 26.11.30 7.33.40 -> 7.33.41 버전업 - 삼성전자 온양 X1615 알람 -> X900으로 수정
//jdh 26.12.08 7.33.41 -> 7.33.42 버전업 - 인팩일렉스 MES PPM값을 SV로 보내는 버그 수정
[assembly: AssemblyFileVersion("7.33.42")]
