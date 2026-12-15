using EcoScience.Data;
using EcoScience.Model;
using EcoScience.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using static EcoScience.Model.O2Analyzer;

namespace EcoScience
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

            O2AnalyzerConfig o2AnalyzerConfig = O2AnalyzerConfig.Load();
            o2AnalyzerConfig.LanguageIndex = 1;


            O2Analyzer o2Analyzer = new O2Analyzer(o2AnalyzerConfig);

            O2AnalyzerLoginView o2AnalyzerLoginView = new O2AnalyzerLoginView(o2Analyzer);
            o2AnalyzerLoginView.Password = o2AnalyzerConfig.Password;
            o2AnalyzerLoginView.ShowDialog();
            if (o2AnalyzerLoginView.DialogResult == DialogResult.OK)
            {
                o2Analyzer.O2AnalyzerSolValveState = 0x04;
                O2AnalyzerView o2AnalyzerView = new O2AnalyzerView(o2Analyzer);
                Application.Run(o2AnalyzerView);
            }
        }
    }
}
