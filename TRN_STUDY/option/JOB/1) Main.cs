using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using TsmReference;

namespace JOB
{
    public class Job : IFile
    {
        private static Job _base;
        private static object _Locker = new object();

        public static Job Get()
        {
            if( _base == null ) {
                lock( _Locker ) {
                    _base = new Job();
                }
            }

            return _base;
        }

        // =====

        #region FIELDS
        public int HeaterNumber;
        public List<int> TMPs;
        public List<int> TmpErrorUpperLimits;
        public List<int> TmpErrorLowerLimits;
        public List<int> BMSs;
        public List<int> CVSs;
        public List<int> CVWs;
        public int PcbStopCheckTime;
        public string AirMode;
        public int AirValue;
        public string AirUnit;
        public bool OnlyActivateCoolMotor1;
        public int SmemaInterval;
        public int N2BlockTime;
        public List<float> FlowRate;
        // YURA option
        public string YuraSelectCode;
        public string YuraInsertCode;
        public string YuraWhenSendingQualityInfo;
        public string YuraServerIP;
        public int YuraServerPort;
        public string YuraCompanyNo;
        public string YuraArrayCount;
        public bool YuraUseNetwork;
        public bool YuraPLCCheck;
        #endregion

        // =====

        public bool Save( string filePath )
        {
            JSON.ToJsonFile( _base, filePath );

            if( System.IO.File.Exists( filePath ) )
                return true;
            else
                return false;
        }
        public bool Load( string filePath )
        {
            if( System.IO.File.Exists( filePath ) ) {
                JSON.FrJsonFile( out _base, filePath );
                return true;
            }
            else
                return false;
        }
        public bool Delete( string filePath )
        {
            if( System.IO.File.Exists( filePath ) ) {
                System.IO.File.Delete( filePath );
                return true;
            }
            else
                return false;
        }
    }
}
