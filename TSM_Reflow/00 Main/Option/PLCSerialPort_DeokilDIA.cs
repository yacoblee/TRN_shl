using System;
using DeokilDIA.Data;
using TsmReference;

namespace TSM_Reflow
{
    public partial class PLCSerialPort
    {
        private void PrepareDeokilBarcodeMode(ref string mode)
        {
            if (!PREF2.Get.IsDeokilDIA) { return; }
            var config = DeokilScannerConfig.Load();
            if (!config.UseBarcode || config.ScannerProfile != DeokilScannerProfile.PlcBarcode) { return; }
            mode = "0001";
            AddReadRequestMessages(WR, DM.D5548_SV_BRCD_RESET_1, 1, "0000");
        }

        private void AddDeokilScannerReadRequests()
        {
            if (_main.UsesDeokilPlcBarcode && !IsBcdSysUsed())
            {
                AddReadRequestMessages(RD, DM.D5520_16CH_PV_BRCD_DATA1, 16);
            }
        }

        internal void WriteDeokilPlcBarcodeResult(int result)
        {
            if (result < 0 || result > 2) { throw new ArgumentOutOfRangeException(nameof(result)); }
            lock (_writeLocker)
            {
                if (result != 1)
                {
                    // 인덱스로 순회하는 큐의 길이/순서를 유지한다. 송신부에 이미 전달된 명령은 별개다.
                    for (int i = _cmdMsgsIdx; _writeRequests != null && i < _writeRequests.Count; i++)
                    {
                        var command = _writeRequests[i];
                        if (command.StartAddress == (int)DM.D5548_SV_BRCD_RESET_1 &&
                            command.Mode == Command.WRITE_HEADER && command.value == "0001")
                        {
                            _writeRequests[i] = new Command(Command.WRITE_HEADER,
                                (int)DM.D5548_SV_BRCD_RESET_1, 1, "0000");
                        }
                    }
                }
                _writeRequests?.Add(new Command(Command.WRITE_HEADER,
                    (int)DM.D5548_SV_BRCD_RESET_1, 1, result.ToHex(4)));
            }
        }

    }
}
