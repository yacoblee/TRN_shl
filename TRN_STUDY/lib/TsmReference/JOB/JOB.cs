using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TsmReference
{
    public partial class JOB
    {
        public string DirectoryName => _directoryName;
        /// <summary>
        /// file name with extention
        /// </summary>
        public string FileName => _fileName;
        public string FilePath
        {
            get
            {
                if (!string.IsNullOrEmpty(_directoryName) && !string.IsNullOrEmpty(_fileName))
                {
                    return System.IO.Path.Combine(_directoryName, _fileName);
                }
                else
                {
                    return "";
                }
            }
        }

        private string _directoryName;
        private string _fileName;

        List<float> heaters;
        List<float> inverters;
        List<float> cvSpeed;
        List<float> cvWidth;
        List<float> _acws;

        public enum AMODE { O2, N2 }
        AMODE airMode = AMODE.O2;
        public enum AUNIT { PPM, PCT }
        AUNIT airUnit = AUNIT.PPM;
        float airValue = 0;

        float[] flowrate = new float[5];

        int pcbStopCheckTime = 0;
        int smemaInterval = 0;
        int n2BlockingTime = 0;
        bool useSubCoolFan = false;

        // yura
        //public enum YURA { ENTR = 1, EXIT }
        //YURA yura_type = YURA.ENTR;
        //int yura_selectCode = 0;
        //int yura_insertCode = 0;
        //string yura_ip = "0.0.0.0";
        //int yura_port = 0;
        //string yura_company;
        //int yura_phase = 1;
        //string yura_arrayCount;
        //bool yura_useNetwork;
        //bool yura_usePlcCheck;

        int[] upperTmpErrs = new int[32];
        int[] lowerTmpErrs = new int[32];

        public JOB()
        {
            heaters = new List<float>();
            inverters = new List<float>();
            cvSpeed = new List<float>();
            cvWidth = new List<float>();
            _acws = new List<float>();
            upperTmpErrs.Clear(0);
            lowerTmpErrs.Clear(0);
            flowrate.Clear(0);
        }

        public List<float> Heaters { get => heaters; set => heaters = value; }

        /// <summary>
        /// hz * 100
        /// </summary>
        public List<float> Inverters { get => inverters; set => inverters = value; }
        /// <summary>
        /// mm/min
        /// </summary>
        public List<float> CvSpeeds { get { return cvSpeed; } set { cvSpeed = value; } }
        /// <summary>
        /// mm
        /// </summary>
        public List<float> CvWidths { get { return cvWidth; } set { cvWidth = value; } }

        public List<float> Acws { get { return _acws; } set { _acws = value; } }

        public AMODE AirType { get { return airMode; } set { airMode = value; } }

        public AUNIT AirUnit { get { return airUnit; } set { airUnit = value; } }

        public float AirValue { get { return airValue; } set { airValue = value; } }

        public float[] Flowrate { get { return flowrate; } set { flowrate = value; } }

        public int PcbStopCheckTime { get { return pcbStopCheckTime; } set { pcbStopCheckTime = value; } }

        public int SmemaInterval { get { return smemaInterval; } set { smemaInterval = value; } }

        public int N2BlockingTime { get { return n2BlockingTime; } set { n2BlockingTime = value; } }

        public bool SubFanUse { get => useSubCoolFan; set => useSubCoolFan = value; }

        //public YURA YuraType { get { return yura_type; } set { yura_type = value; } }

        //public int YuraSelectCode { get { return yura_selectCode; } set { yura_selectCode = value; } }

        //public int YuraInsertCode { get { return yura_insertCode; } set { yura_insertCode = value; } }

        //public string YuraIP { get { return yura_ip; } set { yura_ip = value; } }

        //public int YuraPort { get { return yura_port; } set { yura_port = value; } }

        //public string YuraCompanyNo { get { return yura_company; } set { yura_company = value; } }

        //public int YuraPhase { get { return yura_phase; } set { yura_phase = value; } }

        //public string YuraArrayCount { get { return yura_arrayCount; } set { yura_arrayCount = value; } }

        //public bool YuraNetworkUse { get { return yura_useNetwork; } set { yura_useNetwork = value; } }

        //public bool YuraPlcCheckUse { get { return yura_usePlcCheck; } set { yura_usePlcCheck = value; } }

        public int[] UpperTmpErrs { get { return upperTmpErrs; } set { upperTmpErrs = value; } }

        public int[] LowerTmpErrs { get { return lowerTmpErrs; } set { lowerTmpErrs = value; } }

        public void SetDirectoryName(string name)
        {
            _directoryName = name;
        }

        public void SetFileName(string name)
        {
            _fileName = name;
        }
    }

    public partial class JOB
    {
        private static JOB _rcp;
        private static object _lock = new object();

        public static JOB Buf
        {
            get
            {
                if (_rcp == null)
                {
                    lock (_lock)
                        _rcp = new JOB();
                }
                return _rcp;
            }
        }

        public static void SetRecipeData(JOB recipeData)
        {
            _rcp = recipeData;
        }

        public static void Load(string filePath)
        {
            if (!filePath.IsNullOrEmpty() && System.IO.File.Exists(filePath))
            {
                lock (_lock)
                {
                    try
                    {
                        // 지정된 경로의 JSON 텍스트 파일을 읽어서 _rcp 변수의 데이터 타입에 맞게 자동으로 객체를 생성해서 채워넣기
                        JSON.FrJsonFile(out _rcp, filePath);
                        if (_rcp != null)
                        {
                            _rcp.SetDirectoryName(System.IO.Path.GetDirectoryName(filePath));
                            _rcp.SetFileName(System.IO.Path.GetFileName(filePath));
                        }
                    }
                    catch
                    {
                        _rcp = null;
                    }
                }
            }
        }

        public static void Save(string filePath)
        {
            if (_rcp != null && !filePath.IsNullOrEmpty())
            {
                lock (_lock)
                {
                    try
                    {
                        JSON.ToJsonFile(_rcp, filePath);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
        }

        public static JOB LoadJob(string filePath)
        {
            if (filePath.IsNullOrEmpty())
                return null;
            if (System.IO.File.Exists(filePath) == false)
                return null;

            var job = new JOB();
            lock (new object())
            {
                try
                {
                    JSON.FrJsonFile(out job, filePath);
                    if (job != null)
                    {
                        job.SetDirectoryName(System.IO.Path.GetDirectoryName(filePath));
                        job.SetFileName(System.IO.Path.GetFileName(filePath));
                    }
                }
                catch
                {
                    return null;
                }
            }
            return job;
        }

        public void SaveThis(string filepath)
        {
            if (this != null && !filepath.IsNullOrEmpty())
            {
                lock (_lock)
                {
                    try
                    {
                        JSON.ToJsonFile(this, filepath);
                    }
                    catch
                    {

                    }
                }
            }
        }

        public static float CVS_ConvertToMM(float value, CVS_UNIT unit)
        {
            var retVal = 0f;

            switch (unit)
            {
                case CVS_UNIT.MM:
                    retVal = value;
                    break;

                case CVS_UNIT.CM:
                    retVal = (float)Math.Round(value * 10, 1);
                    break;

                case CVS_UNIT.M:
                    retVal = (float)Math.Round(value * 10 * 100f, 2);
                    break;

                case CVS_UNIT.INCH:
                    retVal = (float)Math.Round(value * 10 * 2.54f, 1);
                    break;
            }

            return retVal;
        }

        public static float CVS_CovnertFromMM(float value, CVS_UNIT unit)
        {
            var retval = 0f;

            switch (unit)
            {
                case CVS_UNIT.MM:
                    retval = value;
                    break;

                case CVS_UNIT.CM:
                    retval = (float)Math.Round(value * 0.1f, 1);
                    break;

                case CVS_UNIT.M:
                    retval = (float)Math.Round(value * 0.01f * 0.1f, 2);
                    break;

                case CVS_UNIT.INCH:
                    retval = (float)Math.Round(value * 0.393701f * 0.1f, 1);
                    break;
            }

            return retval;
        }

        public static float IVT_ConvertToHZ(float value, BMS_UNIT unit)
        {
            var retVal = 0f;

            if (unit == BMS_UNIT.HZ)
            {
                retVal = value * 100;
            }
            else // RPM
            {
                var offset = (value * 100) % 60 != 0 ? 1 : 0;
                retVal = (value * 100) / 60 + offset;
            }

            return retVal;
        }

        public static float IVT_ConvertFromHz(float value, BMS_UNIT unit)
        {
            var retval = 0f;

            if (unit == BMS_UNIT.HZ)
            {
                retval = value * 0.01f;
            }
            else
            {
                retval = (value * 60) * 0.01f;
            }

            return retval;
        }
    }
}
