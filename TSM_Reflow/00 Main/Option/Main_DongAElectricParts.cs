using DongAElectricParts;
using DongAElectricParts.Config;
using DongAElectricParts.Model;
using DongAElectricParts.View;
using NamkangControls;
using RTSMProtocol;
using SEMThailand;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using TSM_Reflow.File;
using TsmReference;
using TsmReference.UI;

namespace TSM_Reflow
{
    public partial class Main
    {
        // 260923 jdh 동아 전기 부품 MES
        // - Cognex 바코드 사용, 레시피로 투입 제어
        DongAElectricPartsModel _dongAElectricPartsModel;
        DongAElectricPartsView _dongAElectricPartsView;

        DongAElectricPartsRecipeChangeView _dongAElectricPartsRecipeChangeView;

        // 바코드를 통해 레시피 변경이 일어났는지 체크함 (들어갈 PCB가 있음)
        public bool _dongAElectricPartsRecipeChangeFlag = false;

        // Reflow안에 제품이 나갈때까지 OK 못누르도록하는 타이머
        public System.Timers.Timer _okTimer { get; set; }

        // 제품이 없을 경우 대기하는 카운터 (MMI에서 사라져도 길이 설정등으로 Reflow안에 있을 수 있음)
        private int _okIndex = 0;

        private void ApplyDongAElectricParts()
        {
            if (PREF2.Get.IsDongAElectricParts) { InitializeDongAElectricParts(); }
            else { DisposeDongAElectricParts(); }
        }

        private void InitializeDongAElectricParts()
        {
            if (_dongAElectricPartsModel == null)
            {
                _dongAElectricPartsModel = new DongAElectricPartsModel();
                _dongAElectricPartsModel.RecipeFound += _dongAElectricPartsModel_RecipeFound;
                _dongAElectricPartsModel.MesStateChanged += _dongAElectricPartsModel_MesStateChanged;
                _dongAElectricPartsModel.CognexModel.NgOccurred += DongAElectricPartsCognexModel_NgOccurred;
            }
            if (_dongAElectricPartsView == null)
            {
                _dongAElectricPartsView = new DongAElectricPartsView(_dongAElectricPartsModel);
                ChangeMainFormLocation(new Point(0, 0));
                ChangeMainFormWidth(Screen.PrimaryScreen.WorkingArea.Width - _dongAElectricPartsView.ClientSize.Width - 3);
                ChangeMainFormHeight(Screen.PrimaryScreen.WorkingArea.Height);
                _dongAElectricPartsView.Height = Screen.PrimaryScreen.WorkingArea.Height;
                _dongAElectricPartsView.Location = new Point(Screen.PrimaryScreen.WorkingArea.Width - _dongAElectricPartsView.Width, this.Top);
                _dongAElectricPartsView.Show();
                _dongAElectricPartsModel.CognexModel.Connect();
            }
            if (_dongAElectricPartsModel != null)
            {
                _dongAElectricPartsModel.CultureInfo = PREF.GetCulture(PREF.Get().Language);
                if (DongAElectricPartsConfig.Get.UseMes)
                {
                    _dongAElectricPartsView.WriteLog("SMEMA Block ON");
                    WriteD1206_04_SmemaBlock(Lane.All, true);
                }
                else
                {
                    _dongAElectricPartsView.WriteLog("SMEMA Block OFF");
                    WriteD1206_04_SmemaBlock(Lane.All, false);
                }
            }
        }

        private void DongAElectricPartsCognexModel_NgOccurred(object sender, EventArgs e)
        {
            // 에러발생시 처리
            _dongAElectricPartsView.WriteLog("Barcode NG Error Occurred!");
            SetScannerAlarm();
        }

        private void _dongAElectricPartsModel_MesStateChanged(object sender, bool used)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => { _dongAElectricPartsModel_MesStateChanged(sender, used); }));
                return;
            }

            if (used)
            {
                // SMEMA Block ON
                _dongAElectricPartsView.WriteLog("SMEMA Block ON");
                WriteD1206_04_SmemaBlock(Lane.All, true);
            }
            else
            {
                // SMEMA Block OFF
                _dongAElectricPartsView.WriteLog("SMEMA Block OFF");
                WriteD1206_04_SmemaBlock(Lane.All, false);
            }
        }

        private void _dongAElectricPartsModel_RecipeFound(object sender, List<string> recipeNames)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => { _dongAElectricPartsModel_RecipeFound(sender, recipeNames); }));
                return;
            }
            // 바코드 읽고 레시피를 찾았을때
            string currRecipeName = Path.GetFileNameWithoutExtension(PREF.Get().SetCurrentJobFileName);
            _dongAElectricPartsView.WriteLog($"Current Recipe Name: {currRecipeName}");

            if (recipeNames.Contains(currRecipeName))
            {
                _dongAElectricPartsView.WriteLog("SMEMA Pulse ON");
                // 현재 레시피와 같을 경우 스메마 펄스
                WriteD1206_12_SmemaPulse(Lane.Lane1);
            }
            else
            {
                // 261110 jdh 이미 변경이 들어간경우 스메마가 나갈때까지 진입금지
                if (_dongAElectricPartsRecipeChangeFlag)
                {
                    _dongAElectricPartsView.WriteLog("Changing Recipe...");
                    return;
                }
                _dongAElectricPartsRecipeChangeView = new DongAElectricPartsRecipeChangeView(recipeNames);
                _dongAElectricPartsRecipeChangeView.CultureInfo = _dongAElectricPartsModel.CultureInfo;
                _dongAElectricPartsRecipeChangeView.UpdateUiBtnOk(false);

                _okIndex = 0;
                _okTimer = new System.Timers.Timer();
                _okTimer.Interval = 100;
                _okTimer.AutoReset = true;
                _okTimer.Elapsed += _okTimer_Elapsed;
                _okTimer.Start();
                // 현재 레시피와 다를 경우
                if (_dongAElectricPartsRecipeChangeView.ShowDialog(this) == DialogResult.OK)
                {
                    if (_okTimer != null)
                    {
                        if (_okTimer.Enabled) { _okTimer.Stop(); }
                        _okTimer.Dispose();
                        _okTimer = null;
                    }

                    _dongAElectricPartsView.WriteLog($"Change Recipe: {currRecipeName} => {_dongAElectricPartsRecipeChangeView.SelectedRecipeName}");
                    _dongAElectricPartsRecipeChangeFlag = true;
                    ChangeJob(_dongAElectricPartsRecipeChangeView.SelectedRecipeName);
                }
                else
                {
                    _dongAElectricPartsRecipeChangeFlag = false;
                    if (_okTimer != null)
                    {
                        if (_okTimer.Enabled) { _okTimer.Stop(); }
                        _okTimer.Dispose();
                        _okTimer = null;
                    }
                }
            }
        }

        private void DongAElectricPartsRemoveAlarm()
        {
            // 스메마 펄스 살아있으면 끊기
            if (PREF2.Get.IsDongAElectricParts)
            {
                int val = PV.Get.D1206;
                val = val.ResetBit(12);
                _plcPort?.Write(DM.D1155_Alarm_ScannerErrorAll, val);
            }
        }

        private void _okTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => { _okTimer_Elapsed(sender, e); }));
                return;
            }

            if (PV.Get.PcbExists[0])
            {
                _okIndex = 0;
                _dongAElectricPartsRecipeChangeView.UpdateUiBtnOk(false, "Ready");
            }
            else
            {
                if (_okIndex < 300)
                {
                    _okIndex++;
                    _dongAElectricPartsRecipeChangeView.UpdateUiBtnOk(false, $"{30 - _okIndex * 0.1:0.0}");
                    return;
                }
                else { _dongAElectricPartsRecipeChangeView.UpdateUiBtnOk(true); }
            }
        }

        public void DongAElectricPartsCompleteBarcodeRecipeChange()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => { DongAElectricPartsCompleteBarcodeRecipeChange(); }));
                return;
            }

            // 바코드를 통해 레시피 변경이 일어났는지 체크함 (들어갈 PCB가 있음)
            if (_dongAElectricPartsRecipeChangeFlag)
            {
                if (PV.Get.IsReflowStandby)
                {
                    _dongAElectricPartsRecipeChangeFlag = false;
                    _dongAElectricPartsView.WriteLog("Recipe Stabilization Complete.");
                    // 안정화가 완료되었을 경우 스메마 펄스 ON하여 대기중인 PCB를 투입
                    _dongAElectricPartsView.WriteLog("SMEMA Pulse ON");
                    WriteD1206_12_SmemaPulse(Lane.Lane1);
                }
            }
        }

        private void DisposeDongAElectricParts()
        {
            if (_dongAElectricPartsModel != null)
            {
                // 스메마 Block 풀기
                WriteD1206_04_SmemaBlock(Lane.All, false);
                _dongAElectricPartsModel.Dispose();
            }
            if (_dongAElectricPartsView != null)
            {
                if (!_dongAElectricPartsView.IsDisposed)
                {
                    _dongAElectricPartsView.Close();
                    _dongAElectricPartsView.Dispose();
                }
                _dongAElectricPartsView = null;
            }
        }

    }

}
