using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TsmReference.RTPM
{
    public class RtpmDat
    {
        private static readonly object _locker = new object();
        private static RtpmDat _dat;
        public static RtpmDat Get
        {
            get
            {
                if (_dat == null)
                {
                    lock (_locker)
                    {
                        _dat = new RtpmDat();
                    }
                }
                return _dat;
            }
            set
            {
                lock (_locker)
                {
                    _dat = value;
                }
            }
        }
        public const int ChCount = 9;
        public const int SectionCount = 6;
        public string RecipeName { get; set; }
        public bool[] ChEnableds { get; set; } = new bool[ChCount];
        public bool[] TcEnableds { get; set; } = new bool[ChCount];
        public bool[] SectionEnableds { get; set; } = new bool[SectionCount];
        public List<decimal> Sensors { get; set; } = new List<decimal>(); // controller index, channel index
        public decimal[,] Recipes { get; set; } = new decimal[SectionCount, 3]; // section, (low:mid:high)
        public decimal[,,] Results { get; set; } = new decimal[ChCount, SectionCount, 2]; // channel, section, value
        public decimal[,] ChPwis { get; set; } = new decimal[ChCount, SectionCount]; // channel, section
    }
}
