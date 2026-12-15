using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TsmReference;

namespace DongAElectricParts.Config
{
    // 레시피에서 레시피 <-> 모델명 매칭을 위해 사용
    public class DongAElectricPartsConfig
    {
        private static readonly object setLocker = new object();
        private static readonly object getLocker = new object();
        private static readonly string filePath = @"Settings\DongAElectricParts\DongAElectricParts.cfg";
        private static DongAElectricPartsConfig _dat;


        public static DongAElectricPartsConfig Get
        {
            get
            {
                if (_dat == null)
                {
                    lock (getLocker)
                    {
                        JSON.FrJsonFile(out _dat, filePath);

                        if (_dat == null) { _dat = new DongAElectricPartsConfig(); }
                    }
                }
                return _dat;
            }
        }

        public static void Set()
        {
            if (_dat != null)
            {
                lock (setLocker)
                {
                    JSON.ToJsonFile(_dat, filePath);
                }
            }
        }

        public bool UseMes { get; set; } = true;

        public bool UseBarcode { get; set; } = true;

        public string PortName { get; set; } = "COM1";

        public int ModelNameIndex { get; set; } = 0;
        public string GetModelName()
        {
            switch (ModelNameIndex)
            {
                case 0: return "DM152";
                case 1: return "DM290";
                default: return "DM152";
            }
        }

        public int BaudRateIndex { get; set; } = 0;
        public int GetBaudRate()
        {
            switch (BaudRateIndex)
            {
                case 0: return 9600;
                case 1: return 19200;
                case 2: return 38400;
                case 3: return 57600;
                case 4: return 115200;
                default: return 9600;
            }
        }

        public int ParityIndex { get; set; } = 0;
        public Parity GetParity()
        {
            switch (ParityIndex)
            {
                case 0: return Parity.None;
                case 1: return Parity.Even;
                case 2: return Parity.Odd;
                case 3: return Parity.Mark;
                case 4: return Parity.Space;
                default: return Parity.None;
            }
        }

        public int DataBitsIndex { get; set; } = 1;
        public int GetDataBits()
        {
            if (DataBitsIndex == 0) { return 7; }
            else { return 8; }
        }

        public int StopBitsIndex { get; set; } = 0;
        public StopBits GetStopBits()
        {
            if (StopBitsIndex == 1) { return StopBits.Two; }
            else { return StopBits.One; }
        }

        // 모델명 검사할때 몇글자까지 검사할지
        public int ModelStringLength { get; set; } = 4;

        // 스캔 에러 발생시 몇번까지 시도할지
        public int ScanErrorCount { get; set; } = 1;

    }

}
