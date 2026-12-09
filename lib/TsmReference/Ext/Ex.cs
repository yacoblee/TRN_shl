using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.ComponentModel;
using System.Drawing;
using Newtonsoft.Json;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Globalization;
using System.Reflection;
using System.Collections;
using System.IO;
using System.Diagnostics;

namespace TsmReference
{
    public static partial class EX
    {
        [DllImport("kernel32.dll")] static extern IntPtr GetConsoleWindow();
        [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        
        const int SW_HIDE = 0;
        const int SW_SHOW = 5;

        public static void ShowConsoleWindow(this Form f, bool isHide)
        {
            var handle = GetConsoleWindow();
            if (isHide)
            {
                ShowWindow(handle, SW_HIDE);
            }
            else
            {
                ShowWindow(handle, SW_SHOW);
            }
        }

        // 0 = English, 1 = Korean, 2 = Chinese, 3 = vietnamese
        public static CultureInfo GetCulture(int type = 0)
        {
            // 0 = English, 1 = Korean, 2 = Chinese, 3 = vietnamese
            switch (type)
            {
                case 1: // Korean
                    return new System.Globalization.CultureInfo("ko-KR");
                case 2: // Chinese
                    return new System.Globalization.CultureInfo("zh");
                case 3: // Vietnamese
                    return new System.Globalization.CultureInfo("vi");
                default:
                    return new System.Globalization.CultureInfo("en-US");
            }
        }

        /// <summary>
        /// Welford's Method.
        /// </summary>
        /// <param name="preAverage">이전 평균</param>
        /// <param name="count">데이터의 총합</param>
        /// <param name="value">데이터</param>
        /// <returns></returns>
        public static double GetAverage(this double preAverage, double count, double value)
        {
            var delta = value - preAverage;
            return preAverage + (delta / count);
        }

        public static double GetVariance(this double preVariance, double preAverage, double count, double value)
        {
            var nowAverage = preAverage.GetAverage(count, value);
            var nowVariance = preVariance + (value - preAverage) * (value - nowAverage);
            return nowVariance;
        }
    }
}
