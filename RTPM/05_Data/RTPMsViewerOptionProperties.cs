using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;

namespace RTPM
{
    [Serializable]
    public class RTPMsViewerOptionProperties
    {
        private string _language = "Korean";
        private bool _whiteBackgroundChart;
        private string _lastFileFullName;

        public const string FILE_NAME = "Settings\\RTPMViewer.dat";

        public string Language
        {
            get
            {
                return _language;
            }
            set
            {
                if ( value != null )
                {
                    _language = value;
                }
            }
        }

        public string LastFileFullName
        {
            get
            {
                return _lastFileFullName;
            }
            set
            {
                _lastFileFullName = value;
            }
        }

        public bool WhiteBackgroundChart
        {
            get
            {
                return _whiteBackgroundChart;
            }
            set
            {
                _whiteBackgroundChart = value;
            }
        }
    }

    public class ViewerSettings
    {
        const int VERSION = 4;

        public static void Save ( RTPMsViewerOptionProperties properties, string fileName )
        {
            try
            {
                FileInfo fi = new FileInfo( Application.ExecutablePath );
                using (Stream sw = System.IO.File.Create(fi.Directory.ToString() + "\\" + fileName))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(sw, VERSION);
                    bf.Serialize(sw, properties);
                }
            }
            catch { }
        }

        public static RTPMsViewerOptionProperties Load ( string fileName )
        {
            RTPMsViewerOptionProperties properites = null;
            try
            {
                BinaryFormatter formatter = new BinaryFormatter();
                FileInfo fi = new FileInfo( Application.ExecutablePath );
                using (Stream stream = new FileStream(fi.Directory.ToString() + "\\" + fileName, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    int version = (int)formatter.Deserialize(stream);
                    if (version == VERSION)
                    {
                        properites = (RTPMsViewerOptionProperties)formatter.Deserialize(stream);
                    }
                }
            }
            catch
            {            // do nothing, just ignore any possible errors 
            }
            //finally
            //{
            //    if ( null != stream )
            //        stream.Close();
            //}
            if ( properites == null )
            {
                properites = new RTPMsViewerOptionProperties();
                Save( properites, fileName );
            }
            return properites;
        }
    }
}
