using LgitGwangju.Data;
using LgitGwangju.Model;
using LgitGwangju.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LgitGwangju
{
    internal static class Program
    {
        /// <summary>
        /// 해당 애플리케이션의 주 진입점입니다.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            LgitGwangjuConfig config = LgitGwangjuConfig.Load();
            LgitGwangjuModel model = new LgitGwangjuModel(config);
            LgitGwangjuView view = new LgitGwangjuView(model);
            Application.Run(view);
        }
    }
}
