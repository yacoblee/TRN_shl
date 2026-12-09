using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TsmReference
{
    public enum DM2
    {
        /// <summary>
        /// <para>00 : 전체리셋</para>
        /// <para>01 : 비상정지</para>
        /// <para>02 : 원점복귀</para>
        /// <para>03 : 알람리셋</para>
        /// <para>04 : </para>
        /// <para>05 : </para>
        /// <para>06 : </para>
        /// <para>07 : </para>
        /// <para>08 : </para>
        /// <para>09 : </para>
        /// <para>10 : </para>
        /// <para>11 : </para>
        /// <para>12 : </para>
        /// <para>13 : </para>
        /// <para>14 : </para>
        /// <para>15 : </para>
        /// </summary>
        D30_DuctMotorSv1 = 30,
        /// <summary>
        /// <para>00 : 전체리셋</para>
        /// <para>01 : 비상정지</para>
        /// <para>02 : 원점복귀</para>
        /// <para>03 : 알람리셋</para>
        /// <para>04 : </para>
        /// <para>05 : </para>
        /// <para>06 : </para>
        /// <para>07 : </para>
        /// <para>08 : </para>
        /// <para>09 : </para>
        /// <para>10 : </para>
        /// <para>11 : </para>
        /// <para>12 : </para>
        /// <para>13 : </para>
        /// <para>14 : </para>
        /// <para>15 : </para>
        /// </summary>
        D31_DuctMotorSv2,
        /// <summary>
        /// <para>00 : 전체리셋</para>
        /// <para>01 : 비상정지</para>
        /// <para>02 : 원점복귀</para>
        /// <para>03 : 알람리셋</para>
        /// <para>04 : </para>
        /// <para>05 : </para>
        /// <para>06 : </para>
        /// <para>07 : </para>
        /// <para>08 : </para>
        /// <para>09 : </para>
        /// <para>10 : </para>
        /// <para>11 : </para>
        /// <para>12 : </para>
        /// <para>13 : </para>
        /// <para>14 : </para>
        /// <para>15 : </para>
        /// </summary>
        D32_DuctMotorSv3,
        /// <summary>
        /// <para>00 : 전체리셋</para>
        /// <para>01 : 비상정지</para>
        /// <para>02 : 원점복귀</para>
        /// <para>03 : 알람리셋</para>
        /// <para>04 : </para>
        /// <para>05 : </para>
        /// <para>06 : </para>
        /// <para>07 : </para>
        /// <para>08 : </para>
        /// <para>09 : </para>
        /// <para>10 : </para>
        /// <para>11 : </para>
        /// <para>12 : </para>
        /// <para>13 : </para>
        /// <para>14 : </para>
        /// <para>15 : </para>
        /// </summary>
        D33_DuctMotorSv4,

        /// <summary>
        /// <para>00 : 덕트 컨트롤 1 Enabled</para>
        /// <para>01 : 덕트 컨트롤 2 Enabled</para>
        /// <para>02 : 덕트 컨트롤 3 Enabled</para>
        /// <para>03 : 덕트 컨트롤 4 Enabled</para>
        /// <para>04 : 덕트 개폐량 설정 적용. 플래그를 true로 바꿔야 변경된다.</para>
        /// <para>05 : 덕트 개폐량 설정 적용. 플래그를 true로 바꿔야 변경된다.</para>
        /// <para>06 : 덕트 개폐량 설정 적용. 플래그를 true로 바꿔야 변경된다.</para>
        /// <para>07 : 덕트 개폐량 설정 적용. 플래그를 true로 바꿔야 변경된다.</para>
        /// <para>08 : </para>
        /// <para>09 : </para>
        /// <para>10 : </para>
        /// <para>11 : </para>
        /// <para>12 : </para>
        /// <para>13 : </para>
        /// <para>14 : </para>
        /// <para>15 : </para>
        /// </summary>
        D34_DuctsEnabled,
        /// <summary>
        /// <para>00 : 레귤레이터 AIR</para>
        /// <para>01 : 레귤레이터 N2</para>
        /// <para>02 : 레귤레이터 Relfow Analyzer</para>
        /// <para>03 : 레귤레이터 RPPM Analyzer</para>
        /// <para>04 : 레귤레이터 Main N2</para>
        /// <para>05 : </para>
        /// <para>06 : </para>
        /// <para>07 : </para>
        /// <para>08 : </para>
        /// <para>09 : </para>
        /// <para>10 : </para>
        /// <para>11 : </para>
        /// <para>12 : </para>
        /// <para>13 : </para>
        /// <para>14 : </para>
        /// <para>15 : </para>
        /// </summary>
        D35_RegulatorsEnabled,
        /// <summary>
        /// <para>00 : Flowmeter1 Entry</para>
        /// <para>01 : Flowmeter2 Exit</para>
        /// <para>02 : Flowmeter3</para>
        /// <para>03 : Flowmeter4</para>
        /// <para>04 : Flowmeter5</para>
        /// <para>05 : Flowmeter6</para>
        /// <para>06 : Flowmeter7</para>
        /// <para>07 : Flowmeter8</para>
        /// <para>08 : Flowmeter9</para>
        /// <para>09 : Flowmeter10</para>
        /// <para>10 : </para>
        /// <para>11 : </para>
        /// <para>12 : </para>
        /// <para>13 : </para>
        /// <para>14 : </para>
        /// <para>15 : </para>
        /// </summary>
        D36_FlowmetersEnabled,
        D37_DuctSettingChanged,

        D100_DuctStartSpeed1 = 100,
        D101_DuctMaxSpeed1,
        D102_DuctAccelerationTime1,
        D103_DuctDecelerationTime1,
        D104_DuctOpeningDegreeSv1,

        D105_DuctStartSpeed2 = 105,
        D106_DuctMaxSpeed2,
        D107_DuctAccelerationTime2,
        D108_DuctDecelerationTime2,
        D109_DuctOpeningDegreeSv2,

        D110_DuctStartSpeed3 = 110,
        D111_DuctMaxSpeed3,
        D112_DuctAccelerationTime3,
        D113_DuctDecelerationTime3,
        D114_DuctOpeningDegreeSv3,

        D115_DuctStartSpeed4 = 115,
        D116_DuctMaxSpeed4,
        D117_DuctAccelerationTime4,
        D118_DuctDecelerationTime4,
        D119_DuctOpeningDegreeSv4,

        D120_FlowmeterSv01 = 120,
        D121_FlowmeterSv02,
        D122_FlowmeterSv03,
        D123_FlowmeterSv04,
        D124_FlowmeterSv05,
        D125_FlowmeterSv06,
        D126_FlowmeterSv07,
        D127_FlowmeterSv08,
        D128_FlowmeterSv09,
        D129_FlowmeterSv10,

        D130_FlowmeterLcl01 = 130,
        D131_FlowmeterLcl02,
        D132_FlowmeterLcl03,
        D133_FlowmeterLcl04,
        D134_FlowmeterLcl05,
        D135_FlowmeterLcl06,
        D136_FlowmeterLcl07,
        D137_FlowmeterLcl08,
        D138_FlowmeterLcl09,
        D139_FlowmeterLcl10,

        D140_FlowmeterUcl01 = 140,
        D141_FlowmeterUcl02,
        D142_FlowmeterUcl03,
        D143_FlowmeterUcl04,
        D144_FlowmeterUcl05,
        D145_FlowmeterUcl06,
        D146_FlowmeterUcl07,
        D147_FlowmeterUcl08,
        D148_FlowmeterUcl09,
        D149_FlowmeterUcl10,

        D150_RegulatorLcl1 = 150,
        D151_RegulatorLcl2,
        D152_RegulatorLcl3,
        D153_RegulatorLcl4,
        D154_RegulatorLcl5,

        D155_RegulatorUcl1 = 155,
        D156_RegulatorUcl2,
        D157_RegulatorUcl3,
        D158_RegulatorUcl4,
        D159_RegulatorUcl5,

        D160_DuctPressureLcl1,
        D161_DuctPressureLcl2,
        D162_DuctPressureLcl3,
        D163_DuctPressureLcl4,

        D164_DuctPressureUcl1,
        D165_DuctPressureUcl2,
        D166_DuctPressureUcl3,
        D167_DuctPressureUcl4,

        D301_DuctPressurePv1 = 301,
        D302_DuctPressurePv2,
        D303_DuctPressurePv3,
        D304_DuctPressurePv4,

        D305_FlowmeterPv01 = 305,
        D306_FlowmeterPv02,
        D307_FlowmeterPv03,
        D308_FlowmeterPv04,
        D309_FlowmeterPv05,
        D310_FlowmeterPv06,
        D311_FlowmeterPv07,
        D312_FlowmeterPv08,
        D313_FlowmeterPv09,
        D314_FlowmeterPv10,
        
        D315_RegulatorPv1,
        D316_RegulatorPv2,
        D317_RegulatorPv3,
        D318_RegulatorPv4,
        D319_RegulatorPv5,

        D320_DuctOpeningDegreePv1,
        D321_DuctOpeningDegreePv2,
        D322_DuctOpeningDegreePv3,
        D323_DuctOpeningDegreePv4,

        D499_AlarmReset = 499,
        D900_StepMotorComError = 900,
    }
}
