using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TSM_Reflow
{
    public partial class EmergencyStopForm : Form
    {
        private int _id;
        // 26.10.14 ssy DKT는 입구·출구의 전면·후면 위치를 구분한 비상정지 제목을 사용한다.
        public string DiagnosticTitle { get; }

        public EmergencyStopForm(int id) : this(id, null) { }

        public EmergencyStopForm(int id, string diagnosticTitle)
        {
            InitializeComponent();

            _id = id;
            DiagnosticTitle = diagnosticTitle;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // 261106 jdh DKT설정일 경우 추가
            if (PREF.Get().CompanyIndex == (int)PREF.COMPANY.DKT)
            {
                if (DiagnosticTitle != null)
                {
                    // 261119 jdh D영역으로 변경하면서 위치 조정
                    var area = Screen.FromControl(this).WorkingArea;
                    int halfWidth = area.Width / 2;
                    int halfHeight = area.Height / 2;
                    const int margin = 4;

                    Point location;

                    switch (_id)
                    {
                        case 1: // 좌하단
                            location = new Point(area.Left, area.Top + halfHeight);
                            break;
                        case 2: // 좌상단
                            location = new Point(area.Left, area.Top);
                            break;
                        case 3: // 우상단
                            location = new Point(area.Left + halfWidth, area.Top);
                            break;
                        case 4: // 우하단
                            location = new Point(area.Left + halfWidth, area.Top + halfHeight);
                            break;
                        default:
                            location = Point.Empty;
                            break;
                    }

                    if (_id >= 1 && _id <= 4)
                    {
                        Size = new Size(halfWidth - margin * 2, halfHeight - margin * 2);
                        Location = new Point(location.X + margin, location.Y + margin);
                        return;
                    }
                }
                //if (DiagnosticTitle != null)
                //{
                //    // 26.10.14 ssy 동시에 눌린 네 스위치의 위치를 각각 확인할 수 있도록 창을 배치한다.
                //    var area = Screen.FromControl(this).WorkingArea;
                //    Size = new Size(area.Width / 2 - 8, area.Height / 2 - 8);
                //    Location = new Point(area.Left + ((_id - 1) % 2) * (area.Width / 2) + 4, area.Top + ((_id - 1) / 2) * (area.Height / 2) + 4);
                //    return;
                //}
            }

            var size = Screen.FromControl(this).Bounds;

            Size = new Size((int)(size.Width * 0.6m), (int)(size.Height * 0.6m));

            Location = new Point((int)((size.Width - Size.Width) * 0.5m), (int)((size.Height - Size.Height) * 0.5m));
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            Text = LblTitle1.Text = DiagnosticTitle ?? (Langs.EmergencyForm_Title1 + $" #{_id}");
            LblTitle2.Text = Langs.EmergencyForm_Title2;
            LblTitle3.Text = Langs.EmergencyForm_Title3;

            LblTitle1.Font = GetFont(LblTitle1);
            LblTitle2.Font = GetFont(LblTitle2);
            LblTitle3.Font = GetFont(LblTitle3);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
            }
        }

        private Font GetFont(Control control)
        {
            Graphics g = control.CreateGraphics();

            SizeF textSize = g.MeasureString(control.Text, control.Font);

            float scale = Math.Min(control.Width / textSize.Width, control.Height / textSize.Height);

            var fontSize = control.Font.Size * scale;

            return new Font(control.Font.FontFamily, fontSize, control.Font.Style);
        }
    }
}
