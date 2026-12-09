using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace RTPM
{
    /// <summary>
    /// 메인 폼(MainForm)의 프로파일 차트(Chart)를 "별도 창(서브 창)"으로 분리해서 보여주는 폼.
    ///
    /// 핵심 아이디어:
    /// - Chart는 WinForms 컨트롤이라, 동시에 두 곳에 붙어 있을 수 없음(부모는 1개).
    /// - 그래서 main.UiProfileDataView가 가지고 있던 Chart 인스턴스를 "그대로 가져와"
    ///   이 폼의 Controls에 Add해서 표시한다.
    /// - 폼이 닫힐 때는 Chart를 다시 main쪽에 돌려놓는다(ReturnedChart/SetChart).
    ///
    /// UX:
    /// - 이 폼에서 차트를 클릭하면(마우스 클릭) 그냥 닫혀버린다.
    /// - 열려있는 동안 메인 폼(또는 듀얼 메인)을 숨긴다.
    /// - 닫힐 때 Chart의 선택/줌 기능 상태를 원래대로 되돌린다.
    /// </summary>
    public partial class MultiTaskViewForm : Form
    {
        /// <summary>
        /// 원본 차트를 가지고 있던 메인 폼 참조.
        /// 이 폼이 닫힐 때 차트를 되돌려줘야 하므로 필요.
        /// </summary>
        private MainForm main;

        /// <summary>
        /// 메인에서 가져온 Chart 컨트롤 참조.
        /// "복사본"이 아니라 동일 인스턴스이므로,
        /// 여기서 Controls.Add(c) 하면 메인 컨테이너에서 빠져서 이 폼에 붙게 된다.
        /// </summary>
        private Chart c;

        public MultiTaskViewForm ( MainForm main )
        {
            InitializeComponent();

            // 서브 창 크기를 메인이 갖고 있는 값으로 설정.
            this.Size = new Size( main.SubWindowWidth, main.SubWindowHeight );
            this.main = main;
        }

        /// <summary>
        /// 차트 클릭 시 창을 닫는다.
        /// - 이벤트 타입을 EventArgs로 받는 건 Chart.MouseClick(=MouseEventArgs)과 타입이 맞지 않지만
        ///   현재 코드에서는 new MouseEventHandler(mouseClick)로 연결하고 있으므로 컴파일이 될지 확인 필요.
        ///   (정석은 (object, MouseEventArgs) 시그니처)
        ///
        /// 의도: 사용자가 차트를 클릭하면 "확대 보기 창 닫기" 같은 UX.
        /// </summary>
        private void mouseClick ( object sender, EventArgs e )
        {
            this.Close();
        }

        /// <summary>
        /// 이 폼이 닫힐 때(정상 종료든, 클릭 종료든) 호출됨.
        /// 여기서 반드시 해야 하는 것:
        /// 1) Chart 이벤트 핸들러 해제 (메모리/중복 호출 방지)
        /// 2) Chart의 Selection/Zoom 기능 원래 상태로 복구
        /// 3) 숨겨두었던 MainForm 또는 DualMain을 다시 Visible 처리
        /// 4) Chart 컨트롤을 원래 UI 컨테이너로 되돌려 붙이기
        /// 5) Annotation 표시 상태 원복
        /// </summary>
        private void Navigator_FormClosed ( object sender, FormClosedEventArgs e )
        {
            // 차트에 걸어둔 클릭 이벤트 해제(중복 방지)
            c.MouseClick -= new MouseEventHandler( mouseClick );

            // 차트 선택/줌 기능을 다시 켠다(메인에서는 원래 켜져있는 상태를 가정)
            ChartSelectionEnabled( true );

            // 듀얼 메인 UI(예: 2모니터/멀티뷰) 모드인 경우
            if ( main.GetDualMain() != null )
            {
                // DualMain 위치를 (0,0)으로 되돌리는 로직:
                // - 이 앱은 메인창 위치를 고정시키는 UX가 있는 듯.
                // - 위치가 다른 상태로 남아있으면 사용자 경험이 깨질 수 있어 강제 리셋.
                if ( main.GetDualMain().Location.X != 0 || main.GetDualMain().Location.Y != 0 )
                {
                    main.GetDualMain().Location = new Point( 0, 0 );
                }

                // 숨겨둔 듀얼 메인을 다시 보여준다.
                main.GetDualMain().Visible = true;

                // Chart를 듀얼 메인 쪽으로 반환.
                // ReturnedChart(c)는 내부에서 Controls.Add(c) 등을 수행할 가능성이 큼.
                main.GetDualMain().ReturnedChart( c );
                //main.getProfiles().SetChart(c);

                // 차트 위에 표시하던 Annotation(주석/마커)을 끈다.
                main.UiProfileDataView.SetAnnotation( false );
            }
            // 일반(싱글 메인) 모드인 경우
            else
            {
                if ( main.Location.X != 0 || main.Location.Y != 0 )
                {
                    main.Location = new Point( 0, 0 );
                }
                main.Visible = true;

                // 차트를 메인 UI의 UiProfileDataView로 되돌림.
                main.UiProfileDataView.SetChart( c );

                // Annotation 표시 상태 원복
                main.UiProfileDataView.SetAnnotation( false );
            }

            // 이 폼이 Dialog로 띄워졌을 때 "정상 종료"로 반환
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }


        /// <summary>
        /// 폼이 화면에 표시된 직후 실행됨.
        /// 여기서 하는 일:
        /// 1) 메인에서 차트를 가져옴 (동일 인스턴스)
        /// 2) 차트 Annotation을 켬(확대 보기에서 강조 표시 목적)
        /// 3) 차트 선택/줌 기능을 끔(서브 창에서 선택 기능이 방해될 수 있어서)
        /// 4) 차트를 이 폼 Controls에 붙임
        /// 5) 이 폼 위치를 메인 우측으로 배치
        /// 6) 메인(또는 듀얼메인)을 숨김
        /// </summary>
        private void Navigator_Shown ( object sender, EventArgs e )
        {
            // 메인이 보유한 Chart 인스턴스를 가져옴(복사 아님)
            c = main.UiProfileDataView.GetChart();

            // 서브 창에서는 Annotation을 켜서 정보 표시를 강화하려는 의도
            main.UiProfileDataView.SetAnnotation( true );

            // 선택/줌 기능 비활성화(서브 창은 단순 보기/클릭 종료용이라서)
            ChartSelectionEnabled( false );
            //c.Annotations[0].Font = new Font("Tahoma", 8, FontStyle.Bold);

            // 차트 클릭하면 닫히도록 이벤트 연결
            c.MouseClick += new MouseEventHandler( mouseClick );

            // 차트를 이 폼에 붙임
            // 중요: 이 순간 차트의 Parent가 바뀌므로, 메인 쪽에서는 차트가 빠져있는 상태가 된다.
            this.Controls.Add( c );

            // 서브 창 위치를 메인 오른쪽에 두기 (x=메인폭, y=0)
            this.Location = new Point( main.MainWindowWidth, 0 );


            // 듀얼 메인이 있으면 듀얼 메인을 숨기고, 없으면 main을 숨김
            // (차트가 옮겨졌으니 원래 창은 비워져서 보여주면 어색한 UX가 됨)
            if ( main.GetDualMain() != null )
            {
                Console.WriteLine( "check1" );
                main.GetDualMain().Visible = false;
            }
            else
            {
                Console.WriteLine( "check2" );
                main.Visible = false;
            }
        }

        /// <summary>
        /// 차트의 사용자 선택(드래그 선택/줌/커서) 기능 on/off를 토글한다.
        ///
        /// IsUserSelectionEnabled:
        /// - 마우스 드래그로 범위를 선택(줌 영역 선택)할 수 있게 함
        ///
        /// IsUserEnabled:
        /// - 커서 자체를 사용자 조작 가능하게 함(커서 표시/이동 등)
        ///
        /// CursorX/Y.LineColor:
        /// - enabled일 때 빨간색으로 커서가 보이게 하고,
        ///   disabled일 때 투명으로 만들어 사실상 숨김 처리.
        ///
        /// axis.ScaleView.Zoomable:
        /// - 축 줌 가능 여부 (휠 줌/드래그 줌 등에 영향)
        /// </summary>
        private void ChartSelectionEnabled ( bool enabled )
        {
            if ( c != null )
            {
                if ( c.ChartAreas.Count > 0 )
                {
                    ChartArea chartArea = c.ChartAreas[0];

                    // 사용자 드래그 선택 기능
                    chartArea.CursorX.IsUserSelectionEnabled = enabled;
                    chartArea.CursorY.IsUserSelectionEnabled = enabled;

                    // 사용자 커서 활성화
                    chartArea.CursorX.IsUserEnabled = enabled;
                    chartArea.CursorY.IsUserEnabled = enabled;

                    // 커서 표시 색(끄면 투명)
                    chartArea.CursorX.LineColor = enabled ? Color.Red : Color.Transparent;
                    chartArea.CursorY.LineColor = enabled ? Color.Red : Color.Transparent;

                    // 각 축의 줌 가능 여부 토글
                    foreach ( Axis axis in chartArea.Axes )
                    {
                        if ( axis != null )
                        {
                            axis.ScaleView.Zoomable = enabled;
                        }
                    }
                }
            }
        }
    }
}
