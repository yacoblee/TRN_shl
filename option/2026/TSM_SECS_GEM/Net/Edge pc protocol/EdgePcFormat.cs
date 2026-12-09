using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TsmStandardSecsGem
{
    public class Head
    {
        public string ID { get; set; }
    }

    #region 01 : 연결 요청
    public class Request1 : Head
    {
        public string EQP_ID { get; set; } = "Reflow";
    }

    public class Response1 : Head
    {
        public string RESULT { get; set; }
    }
    #endregion

    #region 04 : 바코드 데이터 전송.
    public class Request4 : Head
    {
        public string CH { get; set; }

        public string TIME { get; set; }

        public string BARCODE { get; set; }

        public string MAGAZINE { get; set; }

        public string STAT { get; set; }
    }

    public class Response4 : Head
    {
        public string CH { get; set; }

        public string RESULT { get; set; }
    }
    #endregion

    #region 05 : 바코드 리딩 요청 (터미널 메시지가 PCB를 제거하는 경우에만 사용)
    public class Request5 : Head
    {
        public string EQP_ID { get; set; }

        public string CH { get; set; }

        public string TYPE { get; set; }
    }

    public class Response5 : Head
    {
        public string CH { get; set; }

        public string TIME { get; set; }

        public string BARCODE { get; set; }

        public string MAGAZINE { get; set; }

        public string STAT { get; set; }
    }
    #endregion

    #region 08 : 05 메시지에 대한 장비에서 처리 결과 전송.
    public class Request8 : Head
    {
        public string CH { get; set; }

        public string RESULT { get; set; }
    }
    #endregion

    #region 07 : 바코드 리딩 시 MAGAZINE ID, BARCODE, EQ STATE 전송. (앞단의 장비가 BCR 제어권을 가질 때 사용)
    public class Request7 : Head
    {
        public string TIME { get; set; }

        public string MAGAZINE { get; set; }

        public string BARCODE { get; set; }

        public string STAT { get; set; }
    }

    public class Response7 : Head
    {
        /// <summary>
        /// 앞단 장비 상태 전송에 대한 처리 결과이다. OK 또는 FAIL 값을 사용한다.
        /// </summary>
        public string RESULT { get; set; }
    }
    #endregion

    #region 11 : 앞단 장비의 상태 RUN, STOP

    public class Request11 : Head
    {
        public string STAT { get; set; }
    }

    public class Response11 : Head
    {
        public string RESULT { get; set; }
    } 
    #endregion

    public class BarcodeInfo
    {
        public int LaneNo { get; set; }

        public DateTime Time { get; set; }

        public string Barcode { get; set; }

        public string MagazineId { get; set; }

        public bool IsOnline { get; set; }
    }
}
