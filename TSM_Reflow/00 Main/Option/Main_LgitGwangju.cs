using IljinElectronicsIcheon.Data;
using IljinElectronicsIcheon.Lib;
using IljinElectronicsIcheon.Model;
using IljinElectronicsIcheon.View;
using LgitGwangju.Data;
using LgitGwangju.Lib;
using LgitGwangju.Model;
using LgitGwangju.View;
using Microsoft.VisualBasic.Devices;
using NamkangControls;
using Newtonsoft.Json.Linq;
using RTSMProtocol;
using SEMThailand;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using TSM_Reflow.File;
using TsmReference;

namespace TSM_Reflow
{
    public partial class Main
    {

        // 260325 jdh LGIT 광주 RMS 박지수 책임
        private LgitGwangjuView _lgitGwangjuView;
        public LgitGwangjuModel _lgitGwangju;

        // 알람
        private int _lgitGwangjuAlarm = 0;

        // 이전 레시피 값
        private string _lgitGwangjuPrePpId = "";

        private object _lgitMgs113Lock = new object();

        // Lv5 Validation 한번만 하기위한 Boolean

        private bool _lgitMgs113Validation = false;

        private void ApplyLgitGwangju()
        {
            if (PREF2.Get.IsLgitGwangju)
            {
                InitializeLgitGwangju();
            }
            else
            {
                DisposeLgitGwangju();
            }
        }
        private void InitializeLgitGwangju()
        {
            if (_lgitGwangju == null)
            {
                if (!PREF.Get().IsSetNavigatorMode)
                {
                    PREF.Get().IsSetNavigatorMode = true;
                }

                if (PREF.Get().IsSetNavigatorMode)
                {
                    WindowState = FormWindowState.Normal;
                }

                if (broadcastSocket != null)
                {
                    broadcastSocket.NavigatorMode = PREF.Get().IsSetNavigatorMode;
                }

                uiMenu_MultiTasking.ForeColor = PREF.Get().IsSetNavigatorMode ? System.Drawing.Color.Green : System.Drawing.Color.Black;

                SetNavigatorMode();

                DisposeLgitGwangju();

                LgitGwangjuConfig config = LgitGwangjuConfig.Load();
                _lgitGwangju = new LgitGwangjuModel(config);
                _lgitGwangju.AlarmOccurred += _lgitGwangju_AlarmOccurred;
                _lgitGwangju.AlarmRemoved += _lgitGwangju_AlarmRemoved;
                _lgitGwangju.MgsDnmReceived += OnLgitGwangjuMgsDnmReceived;
                _lgitGwangju.Mgs111Received += OnLgitGwangjuMgs111Received;
                _lgitGwangju.Mgs112Received += OnLgitGwangjuMgs112Received;
                _lgitGwangju.Mgs113Received += OnLgitGwangjuMgs113Received;

                if (_lgitGwangju.IsAlarmState)
                {
                    _lgitGwangjuAlarm = _lgitGwangjuAlarm.SetBit(11);
                    _plcPort?.Write(DM.D1258_AlarmOccurred4, _lgitGwangjuAlarm);
                }

                _lgitGwangjuView = new LgitGwangjuView(_lgitGwangju);
                _lgitGwangjuView.StartPosition = FormStartPosition.Manual;
                var screen = Screen.PrimaryScreen.WorkingArea;
                int formWidth = _lgitGwangjuView.Width;
                int formHeight = _lgitGwangjuView.Height;
                int offset = 7;
                int x = screen.Right - formWidth + offset;
                int y = screen.Top;
                _lgitGwangjuView.Location = new System.Drawing.Point(x, y);
                _lgitGwangjuView.Show();
                _lgitGwangjuView.BringToFront();

            }
        }

        private void _lgitGwangju_AlarmOccurred(object sender, LgitGwangju.Lib.LgitGwangjuAlarm e)
        {
            LgitGwangjuAlarmOccurred(e);
        }

        private void _lgitGwangju_AlarmRemoved(object sender, EventArgs e)
        {
            Notice($"MES Alarm Removed.");

            ResetAlarm();
        }

        private void DisposeLgitGwangju()
        {
            if (_lgitGwangjuView != null)
            {
                _lgitGwangjuView.Close();
                _lgitGwangjuView.Dispose();
                _lgitGwangjuView = null;
            }

            if (_lgitGwangju != null)
            {
                _lgitGwangju.AlarmRemoved -= _lgitGwangju_AlarmRemoved;
                _lgitGwangju.MgsDnmReceived -= OnLgitGwangjuMgsDnmReceived;
                _lgitGwangju.Mgs111Received -= OnLgitGwangjuMgs111Received;
                _lgitGwangju.Mgs112Received -= OnLgitGwangjuMgs112Received;
                _lgitGwangju.Mgs113Received -= OnLgitGwangjuMgs113Received;

                _lgitGwangju.Dispose();
                _lgitGwangju = null;
            }
        }

        public void LgitGwangjuMenuEnabled()
        {
            if (!PREF2.Get.IsLgitGwangju) { return; }

            if (_lgitGwangju.Mes.RmsLevel == (int)RmsLevelInfo.Lv2)
            {
                MnuFile.DropDownItems[1].Enabled = true;
                MnuFile.DropDownItems[2].Enabled = true;
                MnuFile.DropDownItems[3].Enabled = true;
            }
            else
            {
                MnuFile.DropDownItems[1].Enabled = false;
                MnuFile.DropDownItems[2].Enabled = false;
                MnuFile.DropDownItems[3].Enabled = false;
            }

        }


        public bool LgitGwangjuRecipeOpen()
        {
            if (_lgitGwangju != null && PREF2.Get.IsLgitGwangju)
            {
                // 레벨 2일 경우 일반 동작 -> Connect 체크하지않음
                if (_lgitGwangju.Mes.RmsLevel == (int)RmsLevelInfo.Lv2)
                {
                    return true;
                }

                if (!_lgitGwangju.Mes.IsConnected)
                {
                    // MES에 연결되지 않았습니다.
                    MessageBox.Show(Langs.NotConnectedToMES);
                    return false;
                }

                bool isRecipeOpen = true;

                if (_lgitGwangju.Mes.Line == (int)LineInfo.UseLineInfo)
                {
                    // 라인 정보 활용
                    _lgitGwangju.SendMgrDnm0(isRecipeOpen);
                }
                else
                {
                    // GroupLot ID 활용
                    var groupLotId = _lgitGwangju.GroupLotIdInputShowDialog();
                    if (groupLotId != "")
                    {
                        _lgitGwangju.SendMgrDnm1(groupLotId, isRecipeOpen);
                    }
                    else
                    {
                        MessageBox.Show("취소되었습니다.");
                        return false;
                    }
                }
                return false;
            }
            else
            {
                return true;
            }
        }
        private void OnLgitGwangjuMgsDnmReceived(object sender, bool isRecipeOpen)
        {
            _lgitGwangju.SendMgr111(isRecipeOpen);
        }
        private void OnLgitGwangjuMgs111Received(object sender, bool isRecipeOpen)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => { OnLgitGwangjuMgs111Received(sender, isRecipeOpen); }));
                return;
            }
            // Recipe 존재 여부 확인
            var recipeDirPath = Path.GetDirectoryName(PREF.Get().SetCurrentJobFileName);
            // QAM_LEMANSAU.tsm
            var recipeId = $"{_lgitGwangju.Mes.PpId}.tsm";
            Notice($"레시피 명: {_lgitGwangju.Mes.PpId}.tsm");
            _lgitGwangju.WriteLog($"레시피 명: {_lgitGwangju.Mes.PpId}.tsm");
            FileInfo fi = new FileInfo(Path.Combine(recipeDirPath, recipeId));
            if (fi.Exists)
            {
                switch (_lgitGwangju.Mes.RmsLevel)
                {
                    case (int)RmsLevelInfo.Lv3:
                        // 레시피 Open일 경우
                        if (isRecipeOpen) { LgitOpenRecipeForm(recipeId); }
                        else
                        {
                            // 실행일 경우
                            LgitGwangjuMessageBoxView msgbox = new LgitGwangjuMessageBoxView("RMS Lv3 완료! Auto Run을 시작합니다.");
                            msgbox.TopMost = true;
                            msgbox.BringToFront();
                            DialogResult result = msgbox.ShowDialog();
                            if (result == DialogResult.OK)
                            {
                                ChangeAutoRun(false, true);
                            }
                            else
                            {
                                MessageBox.Show("취소되었습니다.");
                            }
                        }
                        break;
                    case (int)RmsLevelInfo.Lv4:
                    case (int)RmsLevelInfo.Lv5:
                        // Lv4 임시데이터 송신. 1월 2일에 정의 문서 도착예정.
                        // 예시 : 2개, 화학 온도 75, 세정 온도 75
                        //_lgitGwangju.SendMgr112("2", "CHEMICAL TEMP=75;WASH TEMP=75");
                        // 확정 : 총 17개
                        // 레시피의 SV 예시
                        // HEAT_ZONE_1_TEMP_SET=190
                        // HEAT_ZONE_2_TEMP_SET=200
                        // HEAT_ZONE_3_TEMP_SET=195
                        // HEAT_ZONE_4_TEMP_SET=190
                        // HEAT_ZONE_5_TEMP_SET=190
                        // HEAT_ZONE_6_TEMP_SET=260
                        // HEAT_ZONE_7_TEMP_SET=269
                        // HEAT_ZONE_8_TEMP_SET=267
                        // HEAT_ZONE_9_TEMP_SET=267
                        // HEAT_ZONE_10_TEMP_SET=210
                        // COOLING_ZONE_1_TEMP_SET=60
                        // COOLING_ZONE_2_TEMP_SET=60
                        // COOLING_ZONE_3_TEMP_SET=60
                        // CONVEYOR_SPEED_SET
                        // O2_PPM_SET
                        // O2_PPM_USL
                        // CONVEYOR_WIDTH_SET
                        string data = CreateRecipeData(recipeId);
                        if (data != "") { _lgitGwangju.SendMgr112("17", data, isRecipeOpen); }
                        break;
                }
            }
            else
            {
                // 알람 발생
                _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.MesRecipeFileCheckFail, "Recipe Not Found Alarm Occurred."));
            }
        }
        private string CreateRecipeData(string recipeId)
        {
            string ret = "";
            try
            {
                var recipeDirPath = Path.GetDirectoryName(PREF.Get().SetCurrentJobFileName);
                string jobFilePath = $"{recipeDirPath}\\{recipeId}";

                var json = System.IO.File.ReadAllText(jobFilePath);
                JObject jObj = JObject.Parse(json);

                ret = "";
                // 히터
                // HEAT_ZONE_1_TEMP_SET=190
                // HEAT_ZONE_2_TEMP_SET=200
                // HEAT_ZONE_3_TEMP_SET=195
                // HEAT_ZONE_4_TEMP_SET=190
                // HEAT_ZONE_5_TEMP_SET=190
                // HEAT_ZONE_6_TEMP_SET=260
                // HEAT_ZONE_7_TEMP_SET=269
                // HEAT_ZONE_8_TEMP_SET=267
                // HEAT_ZONE_9_TEMP_SET=267
                // HEAT_ZONE_10_TEMP_SET=210
                for (int i = 0; i < 20; i += 2)
                {
                    if (jObj["Heaters"] == null || jObj["Heaters"][i] == null)
                    {
                        // 파싱중 에러 발생
                        ret = "";
                        _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                        return "";
                    }
                    ret += $"HEAT_ZONE_{i / 2 + 1}_TEMP_SET={jObj["Heaters"]?[i]?.ToString()};";
                }

                // 입구존
                // 엑셀에서 빠져있음
                //if (jObj["Heaters"] == null || jObj["Heaters"][20] == null)
                //{
                //    // 파싱중 에러 발생
                //    ret = "";
                //    _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                //    return "";
                //}
                //ret += $"FRONT_ZONE_TEMP_SET={jObj["Heaters"]?[20]?.ToString()};";

                // 쿨링존
                // COOLING_ZONE_1_TEMP_SET=60
                // COOLING_ZONE_2_TEMP_SET=60
                // COOLING_ZONE_3_TEMP_SET=60
                for (int i = 0; i < 3; i++)
                {
                    if (jObj["Heaters"] == null || jObj["Heaters"][21 + i] == null)
                    {
                        // 파싱중 에러 발생
                        ret = "";
                        _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                        return "";
                    }
                    ret += $"COOLING_ZONE_{i + 1}_TEMP_SET={jObj["Heaters"]?[21 + i]?.ToString()};";
                }

                // CONVEYOR_SPEED_SET
                if (jObj["CvSpeeds"] == null || jObj["CvSpeeds"][0] == null)
                {
                    // 파싱중 에러 발생
                    ret = "";
                    _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                    return "";
                }
                ret += $"CONVEYOR_SPEED_SET={jObj["CvSpeeds"]?[0]?.ToString()};";

                // O2_PPM_SET
                if (jObj["AirValue"] == null)
                {
                    // 파싱중 에러 발생
                    ret = "";
                    _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                    return "";
                }
                ret += $"O2_PPM_SET={jObj["AirValue"]?.ToString()};";

                // O2_PPM_USL -> 레시피에 없음
                ret += $"O2_PPM_USL={PV.Get.AirUpperLimit};";

                // CONVEYOR_WIDTH_SET
                if (jObj["CvWidths"] == null || jObj["CvWidths"][0] == null)
                {
                    // 파싱중 에러 발생
                    ret = "";
                    _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                    return "";
                }
                ret += $"CONVEYOR_WIDTH_SET={jObj["CvWidths"]?[0]?.ToString()};";
            }
            catch (Exception)
            {
                // 파싱중 에러 발생
                ret = "";
                _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
            }
            return ret;
        }
        private void LgitOpenRecipeForm(string recipeId)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() =>
                {
                    LgitOpenRecipeForm(recipeId);
                }));
                return;
            }

            var dlg = new RecipeForm(this, RecipeForm.MODE_LOAD, recipeId);
            uiPgmSettings = dlg;
            uiForm_recipeSettings_keyenceHandScanner = dlg;

            dlg.RcpChangedByUser += delegate { SMS_RecipeChanged(); };
            dlg.RcpChangedByUser += OnJobFileChangedByUser;
            dlg.RcpCreated += OnJobFileCreated;
            dlg.RcpDeleted += OnJobFileDeleted;
            dlg.RcpRevised += OnJobFileRevised;

            dlg.ShowDialog(this);
        }
        private void LgitGwangjuAlarmOccurred(LgitGwangjuAlarm alarm)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() =>
                {
                    LgitGwangjuAlarmOccurred(alarm);
                }));
                return;
            }

            Notice($"{alarm.Message}");
            _lgitGwangjuAlarm = _lgitGwangjuAlarm.SetBit(11);
            _plcPort?.Write(DM.D1258_AlarmOccurred4, _lgitGwangjuAlarm);
        }

        private void LgitGwangjuRemoveAlarm()
        {
            if (PREF2.Get.IsLgitGwangju)
            {
                _lgitMgs113Validation = false;
                _lgitGwangjuAlarm = _lgitGwangjuAlarm.ResetBit(11);
                _plcPort?.Write(DM.D1258_AlarmOccurred4, _lgitGwangjuAlarm);
                if (_lgitGwangju.IsAlarmState)
                {
                    // MES가 알람 상태일 경우(PC에서 눌렀을 경우) - true (처리)
                    // MES에서 눌렀을 경우 - false (처리안함)
                    _lgitGwangju?.RemoveAlarm();
                }
            }
        }

        private void OnLgitGwangjuMgs112Received(object sender, LgitGwangjuAlarm e)
        {
            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { OnLgitGwangjuMgs112Received(sender, e); }));
                    return;
                }

                if (e.AlarmInfo == LgitGwangjuAlarmInfo.None)
                {
                    // Recipe Validation 정상 확인 완료 상태.
                    // 260325 jdh
                    // 정상확인이 되었을 경우 레시피창 띄우고 정상 확인 메세지창 띄워주기
                    // "RMS와 설비 레시피 Validation 정상 확인 완료"
                    var recipeId = $"{_lgitGwangju.Mes.PpId}.tsm";

                    // 레시피 Open일 경우
                    if (e.IsRecipeOpen) { LgitOpenRecipeForm(recipeId); }
                    else
                    {
                        // 실행일 경우
                        LgitGwangjuMessageBoxView msgbox = new LgitGwangjuMessageBoxView("RMS 레시피 Validation 정상확인 완료!\r\nAuto Run을 시작합니다.");
                        msgbox.TopMost = true;
                        msgbox.BringToFront();
                        DialogResult result = msgbox.ShowDialog();
                        if (result == DialogResult.OK)
                        {
                            ChangeAutoRun(false, true);
                        }
                        else
                        {
                            MessageBox.Show("취소되었습니다.");
                        }
                    }
                }
                else
                {
                    // Validation 실패했을 경우.
                    if (_lgitGwangju.Mes.RmsLevel == (int)RmsLevelInfo.Lv5)
                    {
                        if (!_lgitMgs113Validation)
                        {
                            // 260325 jdh 관리자 확인 메세지 박스 추가
                            // 메세지 박스 제거시 무한 루프 돌 수 있음.
                            //if (MessageBox.Show("Validation 실패!!\r\n관리자에게 연락해주세요!\r\nOK를 누를 경우 MGR113을 실행합니다.", "Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                            LgitGwangjuMessageBoxView msgbox = new LgitGwangjuMessageBoxView("Validation 실패!!\r\n관리자에게 연락해주세요!\r\nOK를 누를 경우 MGR113을 실행합니다.");
                            msgbox.TopMost = true;
                            msgbox.BringToFront();
                            DialogResult result = msgbox.ShowDialog();
                            if (result == DialogResult.OK)
                            {
                                _lgitMgs113Validation = true;
                                // Recipe Download(Lv5) 옵션 확인하여 레시피 다운로드 시퀀스 진행
                                _lgitGwangju.SendMgr113(e.IsRecipeOpen);
                            }
                            else
                            {
                                MessageBox.Show("취소되었습니다.");
                            }
                        }
                        else
                        {
                            // 레시피 저장 이후에 Validation에 실패했을 경우에는 알람 발생
                            _lgitGwangju.WriteAlarm(e);

                            if (e.IsRecipeOpen)
                            {
                                var recipeId = $"{_lgitGwangju.Mes.PpId}.tsm";
                                LgitOpenRecipeForm(recipeId);
                            }
                        }
                    }
                    else
                    {
                        // Lv4일 경우에는 알람 발생
                        _lgitGwangju.WriteAlarm(e);

                        if (e.IsRecipeOpen)
                        {
                            var recipeId = $"{_lgitGwangju.Mes.PpId}.tsm";
                            LgitOpenRecipeForm(recipeId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error($"OnLgitGwangjuMgs112Received Error: {ex.Message}");
            }
        }

        private void OnLgitGwangjuMgs113Received(object sender, LgitMgs113 lgit113)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() =>
                {
                    OnLgitGwangjuMgs113Received(sender, lgit113);
                }));
                return;
            }
            if (_lgitGwangju.Mes.RmsLevel == (int)RmsLevelInfo.Lv5)
            {
                var recipeDirPath = Path.GetDirectoryName(PREF.Get().SetCurrentJobFileName);
                // QAM_LEMANSAU.tsm
                var recipeId = $"{_lgitGwangju.Mes.PpId}.tsm";
                Notice($"MGR113 레시피 명: {_lgitGwangju.Mes.PpId}.tsm");
                _lgitGwangju.WriteLog($"MGR113 레시피 명: {_lgitGwangju.Mes.PpId}.tsm");
                FileInfo fi = new FileInfo(Path.Combine(recipeDirPath, recipeId));
                if (!fi.Exists)
                {
                    // 없으면 알람 발생
                    _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.MesRecipeFileCheckFail, "Recipe Not Found Alarm Occurred."));
                    return;
                }

                if (lgit113.PpBody == null || lgit113.PpBody == "" || !lgit113.PpBody.Contains(';'))
                {
                    // 파싱 에러 발생
                    _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                    return;
                }

                string[] splitData = lgit113.PpBody.Substring(0, lgit113.PpBody.Length - 1).Split(';');

                if (splitData.Length != 17)
                {
                    // 파싱 에러 발생
                    _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                    return;
                }
                for (int i = 0; i < 10; i++)
                {
                    if (!splitData[i].Contains($"HEAT_ZONE_{i + 1}_TEMP_SET="))
                    {
                        // 파싱 에러 발생
                        _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                        return;
                    }
                }
                for (int i = 0; i < 3; i++)
                {
                    if (!splitData[i + 10].Contains($"COOLING_ZONE_{i + 1}_TEMP_SET="))
                    {
                        // 파싱 에러 발생
                        _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                        return;
                    }
                }
                if (!splitData[13].Contains($"CONVEYOR_SPEED_SET="))
                {
                    // 파싱 에러 발생
                    _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                    return;
                }
                if (!splitData[14].Contains($"O2_PPM_SET="))
                {
                    // 파싱 에러 발생
                    _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                    return;
                }
                if (!splitData[15].Contains($"O2_PPM_USL="))
                {
                    // 파싱 에러 발생
                    _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                    return;
                }
                if (!splitData[16].Contains($"CONVEYOR_WIDTH_SET="))
                {
                    // 파싱 에러 발생
                    _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                    return;
                }


                var json = System.IO.File.ReadAllText(fi.FullName);
                JObject jObj = JObject.Parse(json);
                // 히터
                for (int i = 0; i < 20; i += 2)
                {
                    if (jObj["Heaters"] == null || jObj["Heaters"][i] == null)
                    {
                        // 파싱중 에러 발생
                        _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                        return;
                    }
                    if (float.TryParse(splitData[i / 2].Replace($"HEAT_ZONE_{i / 2 + 1}_TEMP_SET=", ""), out float heatVal))
                    {
                        jObj["Heaters"][i] = Math.Round(heatVal, 0);
                        jObj["Heaters"][i + 1] = Math.Round(heatVal, 0);
                    }
                    else
                    {
                        // 파싱중 에러 발생
                        _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                        return;
                    }
                }

                // 입구존
                // 엑셀에서 빠져있음
                //if (jObj["Heaters"] == null || jObj["Heaters"][20] == null)
                //{
                //    // 파싱중 에러 발생
                //    ret = "";
                //    _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                //    return "";
                //}
                //ret += $"FRONT_ZONE_TEMP_SET={jObj["Heaters"]?[20]?.ToString()};";


                // 쿨링존
                for (int i = 0; i < 3; i++)
                {
                    if (jObj["Heaters"] == null || jObj["Heaters"][21 + i] == null)
                    {
                        // 파싱중 에러 발생
                        _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                        return;
                    }
                    if (float.TryParse(splitData[i + 10].Replace($"COOLING_ZONE_{i + 1}_TEMP_SET=", ""), out float coolVal))
                    {
                        jObj["Heaters"][21 + i] = Math.Round(coolVal, 0);
                    }
                    else
                    {
                        // 파싱중 에러 발생
                        _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                        return;
                    }
                }

                // CONVEYOR_SPEED_SET
                if (jObj["CvSpeeds"] == null || jObj["CvSpeeds"][0] == null)
                {
                    // 파싱중 에러 발생
                    _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                    return;
                }
                if (float.TryParse(splitData[13].Replace($"CONVEYOR_SPEED_SET=", ""), out float cvs))
                {
                    jObj["CvSpeeds"][0] = Math.Round(cvs, 1);
                }
                else
                {
                    // 파싱중 에러 발생
                    _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                    return;
                }

                // O2_PPM_SET
                if (jObj["AirValue"] == null)
                {
                    // 파싱중 에러 발생
                    _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                    return;
                }
                if (float.TryParse(splitData[14].Replace($"O2_PPM_SET=", ""), out float airSv))
                {
                    jObj["AirValue"] = Math.Round(airSv, 0);
                }
                else
                {
                    // 파싱중 에러 발생
                    _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                    return;
                }

                // CONVEYOR_WIDTH_SET
                if (jObj["CvWidths"] == null || jObj["CvWidths"][0] == null)
                {
                    // 파싱중 에러 발생
                    _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                    return;
                }
                if (float.TryParse(splitData[16].Replace($"CONVEYOR_WIDTH_SET=", ""), out float cvw))
                {
                    jObj["CvWidths"][0] = Math.Round(cvw, 0);
                }
                else
                {
                    // 파싱중 에러 발생
                    _lgitGwangju.WriteAlarm(new LgitGwangju.Lib.LgitGwangjuAlarm(LgitGwangju.Lib.LgitGwangjuAlarmInfo.ParsingRecipeDataFail, "Recipe Data Parsing Fail."));
                    return;
                }

                lock (_lgitMgs113Lock)
                {
                    try
                    {
                        System.IO.File.WriteAllText(fi.FullName, jObj.ToString());
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }

                // 데이터 저장후 다시 Validation 실행
                string data = CreateRecipeData(recipeId);
                if (data != "")
                {
                    // O2_PPM_USL -> 레시피에 없음
                    // Lv5일 경우 전송받은 USL값을 설정
                    if (int.TryParse(splitData[15].Replace($"O2_PPM_USL=", ""), out int val))
                    {
                        if (val < 0) { val = 0; }
                        if (val > 999) { val = 999; }
                        if (val != PV.Get.AirUpperLimit)
                        {
                            // 다를 경우 Write
                            _plcPort?.WriteD149_SV_AL_N2_UPPER_LIMIT(val);
                        }
                    }
                    if (lgit113.IsRecipeOpen)
                    {
                        // 레시피를 열 경우
                        _lgitGwangju.SendMgr112("17", data, lgit113.IsRecipeOpen);
                    }
                    else
                    {
                        // AutoRun일 경우 해당 값들 적용
                        bool isSleepMode = true;
                        var dlg = new RecipeForm(this, RecipeForm.MODE_LOAD);
                        dlg.SetSleepMode(isSleepMode);

                        dlg.RcpChangedByUser += delegate { SMS_RecipeChanged(); };
                        dlg.RcpChangedByUser += OnJobFileChangedByUser;
                        dlg.RcpChangedByComm += OnJobFileChangedByComm;
                        dlg.RcpCreated += OnJobFileCreated;
                        dlg.RcpDeleted += OnJobFileDeleted;
                        dlg.RcpRevised += OnJobFileRevised;

                        dlg.LoadRecipe_Auto(Path.Combine(recipeDirPath, recipeId));

                        UpdateJobFilePath(Path.Combine(recipeDirPath, recipeId));

                        _lgitGwangju.SendMgr112("17", data, lgit113.IsRecipeOpen);
                    }
                }
            }
        }

        private bool LgitAutoRunCheck()
        {
            // 260325 jdh 처음 시작시 Auto Start안되게 막기로하였음
            // -> 임의의 레시피가 세팅되서 설정되면 안됨
            if (_lgitGwangju != null && PREF2.Get.IsLgitGwangju)
            {
                // 레벨 2일 경우 일반 동작
                if (_lgitGwangju.Mes.RmsLevel == (int)RmsLevelInfo.Lv2)
                {
                    return true;
                }

                if (!_lgitGwangju.Mes.IsConnected)
                {
                    // MES에 연결되지 않았습니다.
                    MessageBox.Show(Langs.NotConnectedToMES);
                    return false;
                }

                bool isRecipeOpen = false;
                if (_lgitGwangju.Mes.Line == (int)LineInfo.UseLineInfo)
                {
                    // 라인 정보 활용
                    _lgitGwangju.SendMgrDnm0(isRecipeOpen);
                }
                else
                {
                    // GroupLot ID 활용
                    var groupLotId = _lgitGwangju.GroupLotIdInputShowDialog();
                    if (groupLotId != "")
                    {
                        _lgitGwangju.SendMgrDnm1(groupLotId, isRecipeOpen);
                    }
                    else
                    {
                        MessageBox.Show("취소되었습니다.");
                    }
                }
                return false;
            }

            return true;
        }

    }
}
