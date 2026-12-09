using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace TSM_Reflow
{
    /// <summary>
    /// 알람별 원인 및 조치 정보를 저장하는 클래스
    /// 
    /// 알람 메시지는 기존 Alarm.Title을 사용하므로
    /// 이 클래스에는 별도로 저장하지 않는다.
    /// </summary>
    public partial class AlarmGuideInfo
    {

        /// <summary>
        /// Alarms 클래스에서 사용하는 실제 알람 ID
        /// 
        /// 배열 위치나 알람 메시지가 아닌 Alarm.ID를 기준으로 사용한다.
        /// </summary>
        public int AlarmId { get; set; }

        /// <summary>
        /// 알람의 예상 발생 원인
        /// 
        /// 원인이 정의되지 않은 경우 빈 문자열("")을 사용한다.
        /// </summary>
        public string Cause { get; set; }

        /// <summary>
        /// 알람 발생 시 작업자가 수행할 조치 방법
        /// 
        /// 조치 방법이 정의되지 않은 경우 빈 문자열("")을 사용한다.
        /// </summary>
        public string Action { get; set; }

        /// <summary>
        /// JSON 역직렬화를 위한 기본 생성자
        /// </summary>
        public AlarmGuideInfo()
        {
            AlarmId = 0;
            Cause = "";
            Action = "";
        }

        /// <summary>
        /// 알람 ID, 원인 및 조치 내용을 지정하여 생성한다.
        /// </summary>
        /// <param name="alarmId">실제 알람 ID</param>
        /// <param name="cause">알람 발생 원인</param>
        /// <param name="action">알람 조치 방법</param>
        public AlarmGuideInfo(int alarmId, string cause, string action)
        {
            AlarmId = alarmId;

            // null 값이 저장되지 않도록 빈 문자열로 변환한다.
            Cause = cause ?? "";
            Action = action ?? "";
        }
    }
}
