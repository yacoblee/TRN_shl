using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace HanwhaTechwin
{
    public partial class SV
    {
        #region Private Fields
        string _IdleDirPath;
        string _StateDirPath;
        string _EventDirPath;
        int _IdleTime;
        int _laneId;
        #endregion

        #region Public Properties
        public string IdleDirPath {
            get {
                return _IdleDirPath;
            }

            set {
                _IdleDirPath = value;
            }
        }

        public string StateDirPath {
            get {
                return _StateDirPath;
            }

            set {
                _StateDirPath = value;
            }
        }

        public string EventDirPath {
            get {
                return _EventDirPath;
            }

            set {
                _EventDirPath = value;
            }
        }

        public int IdleTime {
            get {
                return _IdleTime;
            }

            set {
                _IdleTime = value;
            }
        } 

        public int LaneID {
            get { return _laneId; }
            set { _laneId = value; }
        }
        #endregion
    }

    public partial class SV
    {
        #region Static Methods
        static SV _sv;
        static object _lock = new object();
        static readonly string _filePath = "Settings\\HanwhaTechwin.dat";

        public static SV Get()
        {
            if( _sv == null ) {
                lock( _lock ) {
                    JSON.FrJsonFile( out _sv, _filePath);
                    if( _sv == null ) {
                        _sv = new SV();
                    }
                }
            }
            return _sv;
        }

        public static void Set()
        {
            JSON.ToJsonFile( _sv, _filePath );
        } 
        #endregion
    }
}
