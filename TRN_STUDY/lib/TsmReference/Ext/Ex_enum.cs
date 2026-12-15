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

namespace TsmReference
{
    public static partial class EX
    {
        public static int ToInt(this Enum _enum)
        {
            return int.Parse(_enum.ToString("d"));
        }

        public static string ToIntStr(this Enum src, string format = "")
        {
            return src.ToInt().ToString(format);
        }

    }

    
}
