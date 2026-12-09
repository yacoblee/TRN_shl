using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using NamkangControls;
using System.Runtime.InteropServices;
using System.IO;
using System.Collections;
using RTPM.Controls;
using System.Windows.Forms.DataVisualization.Charting;

namespace RTPM
{
    /// <summary>
    /// DualMain은 "Front/Rear" 두 개의 MainForm 인스턴스를 동시에 관리하는 컨테이너 역할.
    /// </summary>
    public partial class DualMain : Form
    {
        #region Fields

        //"Front/Rear" 두 개의 MainForm
        private MainForm _Main1;
        private MainForm _Main2;

        // 스펙 에러 상태 플래그(전면/후면)
        private bool _SpecError1 = true;
        private bool _SpecError2 = true;

        // UI 타이틀용 문자열(전/후면 상태를 타이틀바에 표시하려는 목적)
        private string _Title1;
        private string _Title2;

        // 상태 갱신 타이머
        private System.Threading.Timer _StatusUpdateTimer;

        // 외부(ProfileDataView 쪽)에서 SpecOut 상태를 DualMain에 올려주기 위한 프로퍼티.
        // 타이머 콜백에서 이 값을 읽어 화면 상태를 갱신함.
        public bool IsSpecOut1 { get; set; }
        public bool IsSpecOut2 { get; set; }

        #endregion

        public DualMain(string[] args)
        {
            InitializeComponent();

            try
            {
                // DualMain은 "MainForm 2개를 생성해서 탭에 꽂아 넣는" 구조.
                _Main1 = new MainForm(args, this, Program.DUAL_FRONT_PROGRAMS);
                _Main2 = new MainForm(null, this, Program.DUAL_REAR_PROGRAMS);

                // 듀얼 모드 초기화 직후, Front 설정 페이지의 UI 옵션을 현재 연결모드(포트/락키) 기준으로 확정한다.
                // - _tsmRealDisabled 상태에 따라 TSM_REAL 프로파일 항목을 숨김/표시하고 (OtherMain에도 동기화)
                // - 1st Zone 관련 옵션 표시 여부도 Front 기준으로 통일해 Rear 쪽 UI까지 맞춘다
                _Main1.UiSettingPage?.OnTsmRealDisabledChanged();
                _Main1.UiSettingPage?.Notify1stZoneEnabledChanged();

                // MainForm 내부 Controls[1]을 ToolStrip으로 간주하고 꺼내서 Dock을 Top으로 강제함.
                var toolStrip1 = (ToolStrip)_Main1.Controls[1];
                toolStrip1.Dock = DockStyle.Top;

                var toolStrip2 = (ToolStrip)_Main2.Controls[1];
                toolStrip2.Dock = DockStyle.Top;

                // 탭 페이지에 MainForm의 핵심 컨트롤(Controls[0]) + ToolStrip을 추가하는 방식.
                tabPage1.Controls.Add(_Main1.Controls[0]);
                tabPage1.Controls.Add(toolStrip1);

                tabPage2.Controls.Add(_Main2.Controls[0]);
                tabPage2.Controls.Add(toolStrip2);

                // 화면 크기 기반으로 DualMain 창 크기/위치를 세팅.
                // WorkingArea는 작업 표시줄을 제외한 영역이라, 풀스크린 비슷하게 쓰려는 의도.
                // ->최대화시 작업 표시줄을 가리지 않으려는 의도 같음
                var screen = Screen.PrimaryScreen.WorkingArea.Size;

                // 메인 창 가로폭을 화면의 3/4로 잡고(최소 1024 보장),
                // 세로는 화면 높이로 꽉 채움.
                int mainsizew = 3 * screen.Width / 4;
                int mainsizeh = screen.Height;
                if (mainsizew < 1024)
                {
                    mainsizew = 1024;
                }

                // subsizew/subsizeh는 계산만 하고 실제로는 사용하지 않음.
                int subsizew = screen.Width - mainsizew;
                int subsizeh = screen.Height / 2;

                Size = new Size(mainsizew, mainsizeh);
                Location = new Point(0, 0);

                // 현재 크기 기준으로 MainForm 내부 레이아웃도 맞춤.
                Resized();
            }
            catch
            {
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // 폼 로드 이후 상태 갱신 타이머를 시작.
            // 생성자에서 타이머를 안 켜고 OnLoad에서 켜는 건
            // 핸들/컨트롤 생성이 완료된 이후에 UI 갱신을 시작하려는 의도
            _StatusUpdateTimer_Start();
        }

        private void DualMain_Resize(object sender, EventArgs e)
        {
            // 창 크기 변경 시, 내부 MainForm 두 개의 레이아웃 재계산.
            Resized();
        }

        /// <summary>
        /// 닫기 조건:
        /// - Front/Rear 둘 다 Calibration 중이 아니어야 하고
        /// - 사용자 확인(OK)을 받아야 실제 종료 수행.
        /// 
        /// 즉, Calibration 중이면 종료를 막고,
        /// OKCancel에서 OK를 누르지 않으면 종료를 막음.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DualMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_Main1.UiProfileDataView.IsCalibrationing && !_Main2.UiProfileDataView.IsCalibrationing &&
              DialogResult.OK == NMessageBox.Show(Langs.MESSAGE_MACHINE_IS_WORKING_DO_YOU_WANT_TO_END_WORK, "RTPM", NMessageBoxButtons.OKCancel, MessageBoxIcon.Question))
            {
                FormClose();
            }
            else
            {
                e.Cancel = true;
            }
        }

        /// <summary>
        /// 탭 인덱스에 따라 컨트롤을 "옮겨 붙이는" 로직.
        /// 주요 목적:
        /// - "Front Rear" 탭(인덱스 2)에서는
        ///   차트/그리드/옵션 패널을 splitContainer에 배치해 동시에 보거나 비교하기.
        ///   
        ///  - 다시 Front/Rear 탭으로 돌아갈 때는
        ///    옮겨놨던 차트 컨트롤을 원래 MainForm의 UiProfileDataView로 다시 돌려놓기.
        ///    
        /// ⚠ WinForms에서 컨트롤은 부모가 하나뿐이라,
        /// 부모를 바꾸면 기존 부모에서 자동으로 제거됨.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void krbTabControl2_Selected(object sender, TabControlEventArgs e)
        {
            if (e.TabPageIndex == 2)
            {
                // "Front Rear" 탭에 처음 진입했을 때만(Panel1.Controls.Count == 0) 컨트롤을 배치.
                // 두 번째 진입부터는 이미 배치되어 있으니 중복 Add를 막음.
                if (splitContainer4.Panel1.Controls.Count == 0)
                {
                    // Front 쪽 차트/그리드/옵션 패널을 splitContainer에 꽂는다.
                    splitContainer4.Panel1.Controls.Add(_Main1.UiProfileDataView.GetChart());
                    splitContainer4.Panel2.Controls.Add(_Main1.UiProfileDataView.GetProfileGrid());
                    //frontMain.getProfiles().GetDataGridView1().ScrollBars = ScrollBars.Both;
                    splitContainer2.Panel2.Controls.Add(_Main1.UiProfileDataView.GetViewOptionSplitContainer());
                }
                if (splitContainer5.Panel1.Controls.Count == 0)
                {
                    // Rear 쪽 차트/그리드/옵션 패널도 동일하게 배치.
                    splitContainer5.Panel1.Controls.Add(_Main2.UiProfileDataView.GetChart());
                    splitContainer5.Panel2.Controls.Add(_Main2.UiProfileDataView.GetProfileGrid());
                    splitContainer3.Panel2.Controls.Add(_Main2.UiProfileDataView.GetViewOptionSplitContainer());
                }
            }
            else if (e.TabPageIndex == 0)
            {
                // 다시 Front 탭으로 돌아올 때,
                // Front Rear 탭에서 옮겨둔 차트가 존재하면 다시 Main1 쪽으로 복귀시키는 처리.
                if (splitContainer4.Panel1.Controls.Count > 0)
                {
                    // splitContainer4.Panel1.Controls[0]에 들어있는 차트를 다시 UiProfileDataView에 세팅
                    _Main1.UiProfileDataView.SetChart((Chart)splitContainer4.Panel1.Controls[0]);

                    // 그리드/옵션 패널도 MainForm 내부에 다시 "붙이는" 작업으로 보임.
                    // (AddDataGridView/AddViewOptionSplitContainer가 내부에서 Parent 재설정 등을 수행할 가능성)
                    _Main1.UiProfileDataView.AddDataGridView();
                    _Main1.UiProfileDataView.AddViewOptionSplitContainer();
                }
            }
            else if (e.TabPageIndex == 1)
            {
                // Rear 탭도 동일한 복귀 로직.
                if (splitContainer5.Panel1.Controls.Count > 0)
                {
                    _Main2.UiProfileDataView.SetChart((Chart)splitContainer5.Panel1.Controls[0]);
                    _Main2.UiProfileDataView.AddDataGridView();
                    _Main2.UiProfileDataView.AddViewOptionSplitContainer();
                }
            }
        }

        private void _StatusUpdateTimer_Start()
        {
            // 중복 생성 방지(기존 타이머 제거 후 새로 생성)
            _StatusUpdateTimer_Stop();

            // ThreadPool 기반 타이머 생성
            _StatusUpdateTimer = new System.Threading.Timer(_StatusUpdateTimer_Callback);

            // 3초 후 첫 실행, 이후 3초마다 반복
            _StatusUpdateTimer.Change(3000, 3000);
        }

        private void _StatusUpdateTimer_Stop()
        {
            // 타이머 정리(Dispose)
            if (_StatusUpdateTimer != null)
            {
                _StatusUpdateTimer.Dispose();
                _StatusUpdateTimer = null;
            }
        }

        /// <summary>
        /// StatusUpdateTimer Callback
        /// </summary>
        /// <param name="state"></param>
        private void _StatusUpdateTimer_Callback(object state)
        {
            this.Invoke(new Action(() =>
            {
                this.FrontSpecError(IsSpecOut1);
                this.RearSpecError(IsSpecOut2);
            }));
        }

        /// <summary>
        /// 외부에서 Front MainForm 접근이 필요할 때(예: 다른 모듈이 상태를 읽거나 명령을 내릴 때)
        /// </summary>
        /// <returns></returns>

        public MainForm GetFrontMain()
        {
            return _Main1;
        }

        /// <summary>
        /// 외부에서 Rear MainForm 접근이 필요할 때(예: 다른 모듈이 상태를 읽거나 명령을 내릴 때)
        /// </summary>
        /// <returns></returns>
        public MainForm GetRearMain()
        {
            return _Main2;
        }

        /// <summary>
        /// 탭의 폭을 현재 창 크기에 따라 계산 후,
        /// 각 MainForm에게 "탭 폭" 기준으로 레이아웃 재배치를 시킴.
        /// </summary>
        private void Resized()
        {
            int tabWidth = (this.Width / 5) - 10;

            // MainForm 내부 컨트롤들의 폭/정렬을 갱신하도록 위임.
            _Main1.Resized(tabWidth);
            _Main2.Resized(tabWidth);
        }

        public void ReturnedChart(Chart c)
        {
            // 외부에서 차트 컨트롤을 반환해 줄 때 호출되는 메서드로 보임.
            // (예: 차트를 분리창으로 띄웠다가 다시 돌려놓거나, 탭 이동 과정에서 반환하는 흐름)
            if (krbTabControl2.SelectedIndex == 2)
            {
                // Front Rear 탭 상태면 splitContainer에 붙인다.
                splitContainer4.Panel1.Controls.Add(c);
            }
            else
            {
                // 그렇지 않으면 Front MainForm의 UiProfileDataView에 되돌려 세팅.
                _Main1.UiProfileDataView.SetChart(c);
            }
        }

        public void SetFrontTitle(string title)
        {
            // 전면 타이틀 업데이트 후, 폼 타이틀바를 "전체 타이틀" 형식으로 갱신.
            _Title1 = title;
            this.Text = Program.TITLE + " " + _Title1 + " / " + _Title2;
        }

        public void SetRearTitle(string title)
        {
            // 전면 타이틀 업데이트 후, 폼 타이틀바를 "전체 타이틀" 형식으로 갱신.
            _Title2 = title;
            this.Text = Program.TITLE + " " + _Title1 + " / " + _Title2;
        }

        public void FrontSpecError(bool error)
        {
            // Front 쪽 스펙 에러 상태를 저장하고,
            // 소켓 송신은 "둘 중 하나라도 에러면 true"를 전송하도록 OR 처리.
            _SpecError1 = error;
            if (_Main1 != null)
            {
                // RearSpecError도 _Main1.Socket_SendSpecError(...)를 호출한다.
                // 즉, 스펙에러 신호 송신의 담당(통신 주체)을 Front(Main1)에 몰아둔 구조.
                // (Main1이 실제 통신 소켓을 가진 단일 엔진 역할이고, Main2는 UI/데이터만 담당일 수 있음)
                _Main1.Socket_SendSpecError(_SpecError1 || _SpecError2);
            }
        }

        public void RearSpecError(bool error)
        {
            // Rear 쪽 스펙 에러 상태를 저장하고,
            // 소켓 송신은 "둘 중 하나라도 에러면 true"를 전송하도록 OR 처리.
            _SpecError2 = error;
            if (_Main1 != null)
            {
                // Rear 상태 변화도 최종 송신은 Main1을 통해 수행(통신 단일화 의도).
                _Main1.Socket_SendSpecError(_SpecError1 || _SpecError2);
            }
        }

        /// <summary>
        /// 종료 시퀀스:
        /// 1) 타이머 중지
        /// 2) 설정 페이지 데이터 반영
        /// 3) 레시피 저장
        /// 4) 다이얼로그 정리
        /// 5) 폼 Dispose
        /// </summary>
        public void FormClose()
        {
            _StatusUpdateTimer_Stop();

            // UpdateData(false)의 의미는 구현을 봐야 확정이지만,
            // 보통 false가 "UI → 모델 반영만 하고 저장은 안함" 또는 "저장" 같은 플래그일 수 있음.
            _Main1.UiSettingPage.UpdateData(false);
            _Main2.UiSettingPage.UpdateData(false);

            // 레시피/설정 파일 저장(프로파일 관련)
            _Main1.UiProfileDataView.SaveRecipe();
            _Main2.UiProfileDataView.SaveRecipe();

            // 떠 있는 다이얼로그/부가창 정리
            _Main1.CloseAllDialog();
            _Main2.CloseAllDialog();

            //this.Close();
            Dispose();
        }


    }
}