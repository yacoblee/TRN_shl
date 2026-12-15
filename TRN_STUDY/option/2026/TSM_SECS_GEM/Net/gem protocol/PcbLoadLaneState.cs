using TsmReference;

namespace TsmStandardSecsGem
{
    /// <summary>
    /// PCB 투입 승인 절차에서 Lane별로 보관해야 하는 임시 상태를 관리한다.
    /// </summary>
    internal sealed class PcbLoadLaneState
    {
        private long _sequence;

        /// <summary>
        /// 장비 기준 Lane 번호이다.
        /// </summary>
        internal int LaneNo { get; private set; }

        /// <summary>
        /// 바코드 인터페이스에서 마지막으로 전달받은 바코드 정보이다.
        /// </summary>
        internal BarcodeInfo BarcodeInfo { get; private set; }

        /// <summary>
        /// Host가 내려준 PCB 투입 승인 결과이다.
        /// </summary>
        internal PcbLoadConfirmInfo ConfirmInfo { get; private set; }

        /// <summary>
        /// 현재 바코드에 대한 Host 승인 응답 수신 여부이다.
        /// </summary>
        internal bool IsConfirmReceived { get; private set; }

        /// <summary>
        /// 레시피 변경 후 같은 Lane 바코드를 다시 읽어야 하는지 여부이다.
        /// </summary>
        internal bool RestartRequested { get; set; }

        internal long CorrelationGeneration { get; private set; }

        /// <summary>
        /// 지정된 Lane 번호로 상태 객체를 생성한다.
        /// </summary>
        internal PcbLoadLaneState(int laneNo)
        {
            LaneNo = laneNo;
        }

        /// <summary>
        /// 같은 바코드가 이미 처리 대기 중인지 확인한다.
        /// </summary>
        internal bool IsSameBarcode(BarcodeInfo barcodeInfo)
        {
            if (barcodeInfo == null || BarcodeInfo == null || barcodeInfo.LaneNo != BarcodeInfo.LaneNo)
                return false;

            var incoming = (barcodeInfo.Barcode ?? string.Empty).Trim();
            var current = (BarcodeInfo.Barcode ?? string.Empty).Trim();
            return incoming.Length > 0 && string.Equals(incoming, current, System.StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 새 바코드에 대한 Host 승인 대기를 시작한다.
        /// </summary>
        internal long BeginWait(BarcodeInfo barcodeInfo, long correlationGeneration)
        {
            _sequence++;
            BarcodeInfo = barcodeInfo;
            ConfirmInfo = null;
            IsConfirmReceived = false;
            RestartRequested = false;
            CorrelationGeneration = correlationGeneration;
            return _sequence;
        }

        internal bool IsCurrent(long sequence)
        {
            return sequence == _sequence;
        }

        internal void Reset()
        {
            _sequence++;
            BarcodeInfo = null;
            ConfirmInfo = null;
            IsConfirmReceived = false;
            RestartRequested = false;
            CorrelationGeneration = 0;
        }

        /// <summary>
        /// 장비 자체 승인 흐름에서 사용할 승인 결과를 저장한다.
        /// </summary>
        internal void AcceptLocal(PcbLoadConfirmInfo confirmInfo)
        {
            ConfirmInfo = confirmInfo;
            IsConfirmReceived = true;
        }

        /// <summary>
        /// Host 응답이 현재 Lane의 대기 바코드와 일치하면 승인 결과로 반영한다.
        /// </summary>
        internal bool TryReceiveConfirm(PcbLoadConfirmInfo confirmInfo)
        {
            if (!CanReceiveConfirm(confirmInfo))
                return false;

            ConfirmInfo = confirmInfo;
            IsConfirmReceived = true;
            return true;
        }

        internal bool CanReceiveConfirm(PcbLoadConfirmInfo confirmInfo)
        {
            if (confirmInfo == null || BarcodeInfo == null || IsConfirmReceived)
                return false;

            var requestedLaneNo = ParseLaneNo(confirmInfo.LaneNo);
            var hasPcbId = !string.IsNullOrWhiteSpace(confirmInfo.PcbId);
            if (requestedLaneNo <= 0 && !hasPcbId)
                return false;
            if (requestedLaneNo > 0 && requestedLaneNo != LaneNo)
                return false;
            return !hasPcbId || IsSamePcbId(confirmInfo.PcbId);
        }

        private bool IsSamePcbId(string pcbId)
        {
            if (BarcodeInfo == null || string.IsNullOrWhiteSpace(pcbId))
                return false;

            return string.Equals(
                (BarcodeInfo.Barcode ?? string.Empty).Trim(),
                pcbId.Trim(),
                System.StringComparison.OrdinalIgnoreCase);
        }

        private static int ParseLaneNo(string laneNo)
        {
            if (laneNo.IsNullOrEmpty())
                return 0;

            var text = laneNo.Trim();
            if (text.StartsWith("LANE", System.StringComparison.OrdinalIgnoreCase))
                text = text.Substring(4).Trim();

            if (text.StartsWith("_") || text.StartsWith("-"))
                text = text.Substring(1).Trim();

            int value;
            if (int.TryParse(text, out value))
                return value;

            var digits = "";
            for (int i = 0; i < text.Length; i++)
            {
                if (char.IsDigit(text[i]))
                    digits += text[i];
            }

            return int.TryParse(digits, out value) ? value : 0;
        }
    }
}
