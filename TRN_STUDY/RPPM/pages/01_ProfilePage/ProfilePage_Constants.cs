using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Collections;
using System.IO;
using RPPM.Language;
using NamkangControls;
using System.Diagnostics;
using TsmReference;


namespace RPPM
{
    public partial class ProfilePage
    {
        private delegate void ProcessTempData( int address, string message );
        private delegate void ProcessData( string message );

        private const int CYCLE_FIRST_INDEX = 1;
        private const int MAX_INDEX_TABLE = 16;
        private const int RECENT_DATA_ROW = 6;

        public static Color BACK_OK_COLOR = Color.White;
        public static Color BACK_OK_HEADER_COLOR = Color.FromArgb( 240, 240, 240 );
        public static Color BACK_HIGHLIGHT_COLOR = Color.Lime;
        public static Color BACK_SPECOUT_COLOR = Color.IndianRed;
        public static Color FORE_ERROR2_COLOR = Color.Pink;
        public static Color FORE_ERROR1_COLOR = Color.DarkRed;
        public static Color FORE_OK_COLOR = Color.FromArgb( 53, 77, 87 );
        public static Color BACK_TABLE_FIRST_COLOR = Color.LightCyan;
        public static Color BACK_TABLE_SENSOR_COLOR = Color.Pink;

        private const int DEFAULT_SERIES = 0;
        private const int MAX_PPM_SERIES = 1;
        private const int MIN_PPM_SERIES = 2;

        private const int AXISY2_MAX_VALUE = 400;
        private const int AXISX_MAX_VALUE = 10000;


    }
}
