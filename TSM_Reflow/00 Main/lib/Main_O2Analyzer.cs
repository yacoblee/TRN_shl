using EcoScience.Data;
using EcoScience.Model;
using EcoScience.View;
using Microsoft.Office.Interop.Excel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Management;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace TSM_Reflow
{
    public partial class Main
    {
        private O2Analyzer _o2Analyzer;
        private O2AnalyzerConfig _o2AnalyzerConfig;
        ToolStripMenuItem _tsiO2Analyzer;

        private void ApplyO2Analyzer()
        { 
            // 261020 lkb TRN N2 발란스 적용
            if (PREF2.Get.AutoN2Concentration || PREF2.Get.UseN2BalanceMode)
            {
                InitializeO2Analyzer();
            }
            else
            {
                DisposeO2Analyzer();
            }
        }
        private void InitializeO2Analyzer()
        {
            // 261020 lkb TRN N2 발란스 적용
            if (!PREF2.Get.AutoN2Concentration && !PREF2.Get.UseN2BalanceMode)
            {
                return;
            }

            DisposeO2Analyzer();

            if (_o2Analyzer == null)
            {
                _o2AnalyzerConfig = O2AnalyzerConfig.Load();
                _o2AnalyzerConfig.LanguageIndex = PREF.Get().Language;
                _o2Analyzer = new O2Analyzer(_o2AnalyzerConfig);
                _o2Analyzer.O2AnalyzerConnectStateChanged += O2Analyzer_O2AnalyzerConnectStateChanged;
                _o2Analyzer.O2AnalyzerAlarmOccurred += _o2Analyzer_O2AnalyzerAlarmOccurred;
            }

            _tsiO2Analyzer = new ToolStripMenuItem();
            _tsiO2Analyzer.Name = "tsiO2Analyzer";
            _tsiO2Analyzer.Size = new Size(49, 20);
            _tsiO2Analyzer.Text = "O2 Analyzer";
            _tsiO2Analyzer.BackColor = Color.Pink;
            _tsiO2Analyzer.Click += new EventHandler(this.tsiO2Analyzer_Click);
            _tsiO2Analyzer.AutoSize = false;
            _tsiO2Analyzer.Width = 100;
            _tsiO2Analyzer.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            // 261020 lkb TRN N2 발란스 적용
            // 전시회 옵션일 때만 기존 O2 Analyzer 메뉴 표시
            if (PREF2.Get.AutoN2Concentration && !PREF2.Get.UseN2BalanceMode)
            {
                uiMainMenuStrip.Items.Add(_tsiO2Analyzer);
            }
        }
        private void DisposeO2Analyzer()
        {
            if (_o2Analyzer != null)
            {
                _o2Analyzer.O2AnalyzerConnectStateChanged -= O2Analyzer_O2AnalyzerConnectStateChanged;
                _o2Analyzer.O2AnalyzerAlarmOccurred -= _o2Analyzer_O2AnalyzerAlarmOccurred; //261020 lkb _o2Analyzer_O2AnalyzerAlarmOccurred  해제 추가
                CloseN2AnalyzerConnectionStatus();//261020 lkb ToolStrip 상태 표시 이벤트도 해제
                _o2Analyzer.Dispose();
                _o2Analyzer = null;

                uiMainMenuStrip.Items.Remove(_tsiO2Analyzer);
            }
        }
        private void O2AnalyzerMenu_Enabled(bool enable)
        {
            try
            {
                if (_tsiO2Analyzer != null)
                {
                    // 261020 lkb TRN N2 발란스 적용
                    if (PREF2.Get.AutoN2Concentration && !PREF2.Get.UseN2BalanceMode)
                    {
                        _tsiO2Analyzer.Enabled = enable;
                        _tsiO2Analyzer.Visible = true;
                    }
                    else
                    {
                        _tsiO2Analyzer.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void tsiO2Analyzer_Click(object sender, EventArgs e)
        {
            if (_o2Analyzer != null)
            {
                O2AnalyzerLoginView o2AnalyzerLoginView = new O2AnalyzerLoginView(_o2Analyzer);
                o2AnalyzerLoginView.Password = _o2AnalyzerConfig.Password;
                o2AnalyzerLoginView.ShowDialog();
                if (o2AnalyzerLoginView.DialogResult == DialogResult.OK)
                {
                    _o2Analyzer.O2AnalyzerSolValveState = PV.Get.O2AnalyzerSolValveState;
                    O2AnalyzerView o2AnalyzerView = new O2AnalyzerView(_o2Analyzer);
                    o2AnalyzerView.Show();
                }
            }
        }

        private void O2Analyzer_O2AnalyzerConnectStateChanged(object sender, EventArgs e)
        {
            if (InvokeRequired)
            {
                Invoke(new System.Action(() => { O2Analyzer_O2AnalyzerConnectStateChanged(sender, e); }));
                return;
            }

            /* if (_o2Analyzer.IsConnected)
             {
                 _tsiO2Analyzer.BackColor = Color.Lime;
             }
             else
             {
                 _tsiO2Analyzer.BackColor = Color.Pink;
             }*/

            // 261020 lkb TRN N2 발란스 적용
            // 기존 Eco 모드 메뉴 상태 표시
            if (_tsiO2Analyzer != null && !PREF2.Get.UseN2BalanceMode)
            {
                _tsiO2Analyzer.BackColor =
                    _o2Analyzer != null && _o2Analyzer.IsConnected
                        ? Color.Lime : Color.Pink;
            }
        }

        private void _o2Analyzer_O2AnalyzerAlarmOccurred(object sender, string e)
        {
            if (InvokeRequired)
            {
                Invoke(new System.Action(() =>
                {
                    _o2Analyzer_O2AnalyzerAlarmOccurred(sender, e);
                }));
                return;
            }

            // 261020 lkb TRN N2 발란스 적용
            if (_o2Analyzer == null)
                return;

            if (_o2Analyzer.IsAlarm)
            {
                // 261020 lkb TRN N2 발란스 적용
                // 기존 Eco 메뉴가 표시되는 경우에만 색상 변경
                if (_tsiO2Analyzer != null && !PREF2.Get.UseN2BalanceMode)
                {
                    _tsiO2Analyzer.BackColor = Color.Pink;
                }

                if (_o2Analyzer.AlarmMessage == _o2Analyzer.AlarmMessageList[1])
                {
                    // lkb 알람플래그 찾아야 함
                }
                else
                {

                }
            }
            else
            {
                // 261020 lkb TRN N2 발란스 적용
                // 기존 Eco 메뉴가 표시되는 경우에만 색상 변경
                if (_tsiO2Analyzer != null && !PREF2.Get.UseN2BalanceMode)
                {
                    if (_o2Analyzer.IsConnected)
                    {
                        _tsiO2Analyzer.BackColor = Color.Lime;
                    }
                    else
                    {
                        _tsiO2Analyzer.BackColor = Color.Pink;
                    }
                }
            }
        }

    }
}