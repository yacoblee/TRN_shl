using System;
using TsmReference;

namespace TsmStandardSecsGem
{
    /// <summary>
    /// TsmStandardSecsGem Barcode/Scanner 입력을 Reflow 및 SECS/GEM 처리부로 전달하는 공통 인터페이스이다.
    /// </summary>
    public interface IBarcodeInputProtocol : IDisposable
    {
        /// <summary>
        /// 바코드 입력 인터페이스의 연결 상태가 변경될 때 발생한다.
        /// </summary>
        event TEvent<bool> ConnectedChanged;

        /// <summary>
        /// Lane별 바코드 정보가 수신될 때 발생한다.
        /// </summary>
        event TEvent<BarcodeInfo> BarcodeInfoChanged;

        /// <summary>
        /// 바코드 입력 인터페이스를 시작하거나 정지한다.
        /// </summary>
        void Start(bool on);

        /// <summary>
        /// 바코드 입력 인터페이스를 재시작한다.
        /// </summary>
        void Restart();

        /// <summary>
        /// 작업자가 선택한 Lane의 바코드를 다시 읽도록 요청한다.
        /// </summary>
        void Rescan();

        /// <summary>
        /// 지정 Lane의 바코드를 다시 읽도록 요청한다.
        /// </summary>
        void RescanBarcode(Lane lane);
    }
}
