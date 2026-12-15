using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;

namespace RPPM
{
    [Serializable]
    public class RPPMsOptionProperties
    {
        private string Sequencer = "COM1";
        private string Sequencer2 = "COM2";
        private string ProfilerModel = "0210KA";

        private int pcbSize = 100;
        private int CVLength = 3000;
        private string ipAddress = "0.0.0.0";
        private int IpPort;
        private string UserName;
        private string Password;
        private string Equipment;
        private string Language = "Korean";
        private int dataSaveTime = 30; //sec 10 ~ 360
        private bool isNotSaveRfTemp;
        private bool isNotBackUpAll;

        private int N2SensorNo = 10;
        private int N2SensorFRQ = 1;
        private int N2DataReadTime = 1;
        private int N2DataReadEndTime = 1;
        private int AutoRotateValue = 0;
        private bool UseAutoChange;

        private int PcbSensorNo = 1;

        private int DistanceSensor = 100;
        private int DistanceTCandTC = 100;
        private int DistanceTCandZone = 100;

        private int zoneSize = 1;
        private string[] zoneNames; //= { "입구존", "1존", "2존", "3존", "4존", "5존", "6존", "7존", "8존",
                                    //    "9존", "10존", "11존", "12존", "13존", "14존", "15존", "16존", "쿨링존1"};

        private string[] zoneNameByTables;// = { "Zone1", "Zone2", "Zone3", "Zone4", "Zone5", "Zone6", "Zone7", "Zone8", "Zone9",
                                          //        "Zone10", "Zone11", "Zone12", "Zone13", "Zone14", "Zone15", "Zone16"};

        private int[] zoneDistance; //= { 100, 100, 100, 100, 100, 100, 100,100, 100,
                                    //         100, 100, 100, 100, 100, 100, 100, 100, 100};
        private int[] zoneTemps;// = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        private bool[] zoneUseMMITemps;// = { false, true, true, true, true, true, true, true, true,
                                       //           true, true, true, true, true, true, true, true, true };
        private int[] zoneMaxPPM;// = {5000, 5000, 5000, 5000, 5000, 5000, 5000, 5000, 5000,
                                 //5000, 5000, 5000, 5000, 5000, 5000, 5000, 5000, 5000};

        private int[] zoneMinPPM;// = {500, 500, 500, 500, 500, 500, 500, 500, 500,
                                //500, 500, 500, 500, 500, 500, 500, 500, 500};

        private bool UseAutoRot;
        private bool[] autoRotChecks;// = { false, false, false, false, false, false, false, false, false,
                                     //             false, false, false, false, false, false, false};

        private bool checkZoneSensor = true;
        private bool checkZoneTempView;
        private bool checkDataCycle = true;
        private bool checkDataTimes;
        private bool checkApplyFilter;

        private int dataTimeValue = 1;

        private Font SensorFont = new Font("Tahoma", 7);
        private Color[] SensorColors = { Color.Green, Color.RoyalBlue };
        private Color[] UclLulColors = { Color.Red, Color.Blue};

        private int distanceXManimum = 5000;

        [NonSerialized]

        public const string PROFILE_O210KA = "0210KA";
        public const int LANGUAGE_KOREAN = 0;
        public const int LANGUAGE_ENGLISH = 1;

        public string SetSequencer
        {
            get
            {
                return Sequencer;
            }
            set
            {
                if( value != null )
                {
                    Sequencer = value;
                }
            }
        }

        public string SetSequencer2
        {
            get
            {
                return Sequencer2;
            }
            set
            {
                if( value != null )
                {
                    Sequencer2 = value;
                }
            }
        }

        public string SetProfilerModel
        {
            get
            {
                return ProfilerModel;
            }
            set
            {
                if( value != null )
                {
                    ProfilerModel = value;
                }
            }
        }

        public int SetN2SensorNo
        {
            get
            {
                return N2SensorNo;
            }
            set
            {
                N2SensorNo = value;
            }
        }

        public int SetN2SensorFRQ
        {
            get
            {
                return N2SensorFRQ;
            }
            set
            {
                N2SensorFRQ = value;
            }
        }

        public int SetN2DataReadTime
        {
            get
            {
                return N2DataReadTime;
            }
            set
            {
                N2DataReadTime = value;
            }
        }
        public int SetN2DataReadEndTime
        {
            get
            {
                return N2DataReadEndTime;
            }
            set
            {
                N2DataReadEndTime = value;
            }
        }

        public int SetAutoRotateValue
        {
            get
            {
                return AutoRotateValue;
            }
            set
            {
                AutoRotateValue = value;
            }
        }

        public bool SetUseAutoChange
        {
            get
            {
                return UseAutoChange;
            }
            set
            {
                UseAutoChange = value;
            }
        }

        public int SetPcbSensorNo
        {
            get
            {
                return PcbSensorNo;
            }
            set
            {
                PcbSensorNo = value;
            }
        }

        public int SetPcbSize
        {
            get
            {
                return pcbSize;
            }
            set
            {
                pcbSize = value;
            }
        }

        public int SetCVLength
        {
            get
            {
                return CVLength;
            }
            set
            {
                CVLength = value;
            }
        }

        public string SetIpAddress
        {
            get
            {
                return ipAddress;
            }
            set
            {
                if( value != null )
                {
                    ipAddress = value;
                }
            }
        }

        public int SetPort
        {
            get
            {
                return IpPort;
            }
            set
            {
                IpPort = value;
            }
        }

        public string SetUserName
        {
            get
            {
                return UserName;
            }
            set
            {
                if( value != null )
                {
                    UserName = value;
                }
            }
        }

        public string SetPassword
        {
            get
            {
                return Password;
            }
            set
            {
                if( value != null )
                {
                    Password = value;
                }
            }
        }
        public string SetEquipment
        {
            get
            {
                return Equipment;
            }
            set
            {
                if( value != null )
                {
                    Equipment = value;
                }
            }
        }


        public string SetLanguage
        {
            get
            {
                return Language;
            }
            set
            {
                if( value != null )
                {
                    Language = value;
                }
            }
        }

        public int SetDataSaveTime
        {
            get
            {
                if( dataSaveTime < 10 )
                {
                    dataSaveTime = 10;
                }
                return dataSaveTime;
            }
            set
            {
                dataSaveTime = value;
            }
        }

        public bool IsNotSaveRfTemp
        {
            get
            {
                return isNotSaveRfTemp;
            }
            set
            {
                isNotSaveRfTemp = value;
            }
        }

        public bool IsNotBackUpAll
        {
            get
            {
                return isNotBackUpAll;
            }
            set
            {
                isNotBackUpAll = value;
            }
        }

        public int SetDistanceSensor
        {
            get
            {
                return DistanceSensor;
            }
            set
            {
                DistanceSensor = value;
            }
        }

        public int SetDistanceTCandTC
        {
            get
            {
                return DistanceTCandTC;
            }
            set
            {
                DistanceTCandTC = value;
            }
        }

        public int SetDistanceTCandZone
        {
            get
            {
                return DistanceTCandZone;
            }
            set
            {
                DistanceTCandZone = value;
            }
        }

        public int SetZoneSize
        {
            get
            {
                return zoneSize;
            }
            set
            {
                zoneSize = value;
            }
        }

        public int[] SetZoneDistance
        {
            get
            {
                if( zoneDistance == null )
                {
                    zoneDistance = new int[18]
                    {
                        100, 100, 100, 100, 100,
                        100, 100, 100, 100, 100,
                        100, 100, 100, 100, 100,
                        100, 100, 100
                    };
                }
                return zoneDistance;
            }
            set
            {
                zoneDistance = value;
            }
        }

        public int[] SetZoneTemps
        {
            get
            {
                if( zoneTemps == null )
                {
                    zoneTemps = new int[18]
                    {
                        0, 0, 0, 0, 0,
                        0, 0, 0, 0, 0,
                        0, 0, 0, 0, 0,
                        0, 0, 0
                    };
                }
                return zoneTemps;
            }
            set
            {
                zoneTemps = value;
            }
        }

        public string[] SetZoneNames
        {
            get
            {
                if( zoneNames == null )
                {
                    zoneNames = new string[18]
                    {
                        "입구존", "1존", "2존", "3존", "4존",
                        "5존", "6존", "7존", "8존", "9존",
                        "10존", "11존", "12존", "13존", "14존",
                        "15존", "16존", "쿨링존1"
                    };
                }
                return zoneNames;
            }
            set
            {
                zoneNames = value;
            }
        }

        public string[] SetZoneNameByTables
        {
            get
            {
                if( zoneNameByTables == null )
                {
                    zoneNameByTables = new string[18]
                    {
                        "Zone1", "Zone2", "Zone3", "Zone4", "Zone5",
                        "Zone6", "Zone7", "Zone8", "Zone9", "Zone10",
                        "Zone11", "Zone12", "Zone13", "Zone14", "Zone15",
                        "Zone16", "Zone17", "Zone18"
                    };
                }
                return zoneNameByTables;
            }
            set
            {
                zoneNameByTables = value;
            }
        }

        public bool[] SetZoneUseMMITemps
        {
            get
            {
                if( zoneUseMMITemps == null )
                {
                    zoneUseMMITemps = new bool[18]
                    {
                        false, true, true, true, true,
                        true, true, true, true, true,
                        true, true, true, true, true,
                        true, true, true
                    };
                }
                return zoneUseMMITemps;
            }
            set
            {
                zoneUseMMITemps = value;
            }
        }

        public bool SetUseAutoRot
        {
            get
            {
                return UseAutoRot;
            }
            set
            {
                UseAutoRot = value;
            }
        }

        public int[] SetZoneMaxPPM
        {
            get
            {
                if( zoneMaxPPM == null )
                {
                    zoneMaxPPM = new int[16]
                    {
                        5000, 5000, 5000, 5000, 5000,
                        5000, 5000, 5000, 5000, 5000,
                        5000, 5000, 5000, 5000, 5000,
                        5000
                    };
                }
                return zoneMaxPPM;
            }
            set
            {
                zoneMaxPPM = value;
            }
        }

        public int[] SetZoneMinPPM
        {
            get
            {
                if( zoneMinPPM == null )
                {
                    zoneMinPPM = new int[16] 
                    {
                        500, 500, 500, 500, 500,
                        500, 500, 500, 500, 500,
                        500, 500, 500, 500, 500,
                        500
                    };
                }
                return zoneMinPPM;
            }
            set
            {
                zoneMinPPM = value;
            }
        }

        public bool[] SetUseAutoRotChecks
        {
            get
            {
                if( autoRotChecks == null )
                {
                    autoRotChecks = new bool[16]  
                    {
                        false, false, false, false, false,
                        false, false, false, false, false,
                        false, false, false, false, false,
                        false
                    };
                }
                return autoRotChecks;
            }
            set
            {
                autoRotChecks = value;
            }
        }

        public bool SetZoneSensor
        {
            get
            {
                return checkZoneSensor;
            }
            set
            {
                checkZoneSensor = value;
            }
        }

        public bool SetTempView
        {
            get
            {
                return checkZoneTempView;
            }
            set
            {
                checkZoneTempView = value;
            }
        }

        public bool SetDataCycle
        {
            get
            {
                return checkDataCycle;
            }
            set
            {
                checkDataCycle = value;
            }
        }

        public bool SetDataTimes
        {
            get
            {
                return checkDataTimes;
            }
            set
            {
                checkDataTimes = value;
            }
        }

        public bool SetApplyFilter
        {
            get
            {
                return checkApplyFilter;
            }
            set
            {
                checkApplyFilter = value;
            }
        }

        public int SetDataTimeValue
        {
            get
            {
                if( dataTimeValue == 0 )
                {
                    return 1;
                }
                return dataTimeValue;
            }
            set
            {
                dataTimeValue = value;
            }
        }

        public Font SetSensorFont
        {
            get
            {
                if( SensorFont == null )
                {
                    SensorFont = new Font( "Tahoma", 7 );
                }
                return SensorFont;
            }
            set
            {
                SensorFont = value;
            }
        }

        public Color GetSensorColors( int i )
        {
            if( SensorColors == null )
            {
                SensorColors = new Color[] { Color.Green, Color.RoyalBlue };
            }
            return SensorColors[i];
        }

        public void SetSensorColors( int i, Color c )
        {
            if( SensorColors == null )
            {
                SensorColors = new Color[] { Color.Green, Color.RoyalBlue };
            }
            SensorColors[i] = c;
        }

        public Color GetUclLclColors( int i )
        {
            if( UclLulColors == null )
            {
                UclLulColors = new Color[] { Color.Red, Color.Blue };
            }
            return UclLulColors[i];
        }

        public void SetUclLulColors( int i, Color c )
        {
            if( UclLulColors == null )
            {
                UclLulColors = new Color[] { Color.Red, Color.Blue };
            }
            UclLulColors[i] = c;
        }

        public int DistanceXManimum
        {
            get
            {
                if( distanceXManimum <= 0 )
                {
                    distanceXManimum = 5000;
                }
                return distanceXManimum;
            }
            set
            {
                distanceXManimum = value;
            }
        }
    }

    public class Settings
    {
        const int VERSION = 2;
        const string FILE_NAME = "RPPMs.dat";

        public static void Save( RPPMsOptionProperties properties )
        {
            try
            {
                FileInfo fi = new FileInfo(Application.ExecutablePath);
                using (Stream sw = System.IO.File.Create(fi.Directory.ToString() + "\\" + FILE_NAME))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(sw, VERSION);
                    bf.Serialize(sw, properties);
                }
            }
            catch(Exception)
            {

            }
        }

        public static RPPMsOptionProperties Load()
        {
            RPPMsOptionProperties properites = null;
            try
            {
                BinaryFormatter formatter = new BinaryFormatter();
                FileInfo fi = new FileInfo(Application.ExecutablePath);
                using (Stream stream = new FileStream(fi.Directory.ToString() + "\\" + FILE_NAME, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    int version = (int)formatter.Deserialize(stream);
                    if (version == VERSION)
                    {
                        properites = (RPPMsOptionProperties)formatter.Deserialize(stream);
                    }
                }
            }
            catch
            {            // do nothing, just ignore any possible errors 
            }
            //finally
            //{
            //    if( null != stream )
            //        stream.Close();
            //}
            if( properites == null )
            {
                properites = new RPPMsOptionProperties();
                Save( properites );
            }
            return properites;
        }
    }
}
