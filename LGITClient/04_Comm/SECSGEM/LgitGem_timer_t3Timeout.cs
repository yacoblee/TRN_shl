using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.IO;

using TsmReference;
using GEM2;
using EZGemPlusCS;
using System.Xml.Linq;
using static LgitClient.LotIDReadingForm;
using System.Diagnostics;
using System.Security.Cryptography;
using static System.Net.Mime.MediaTypeNames;
using System.Windows.Forms.VisualStyles;
using System.Reflection.Emit;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using System.Data.SqlTypes;

namespace LgitClient
{
    public partial class LgitGem
    {
        private System.Timers.Timer _t3TimeoutTimer;

        private void _t3TimeoutTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                //SendS9F9();

                //SendT3TimeoutReport();
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

    }
}
