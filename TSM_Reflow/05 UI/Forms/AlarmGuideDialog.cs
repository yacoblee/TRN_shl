using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

using TSM_Reflow._07_Data;

namespace TSM_Reflow._05_UI.Forms
{
    /// <summary>
    /// 현재 발생한 알람의 원인, 조치 및 가이드 이미지를 표시하는 작업자용 화면
    ///
    /// 작업자는 내용을 조회만 할 수 있으며
    /// 해당 화면에서는 원인, 조치 및 이미지를 수정할 수 없다.
    /// </summary>
    public partial class AlarmGuideDialog : Form
    {
        /// <summary>
        /// 원인 및 조치 화면에 표시할 현재 발생 알람 목록
        /// </summary>
        private List<Alarm> _activeAlarms;

        /// <summary>
        /// 현재 MMI 언어 설정에 해당하는 XML 언어 코드
        /// </summary>
        private string _languageCode = "";

        /// <summary>
        /// 현재 설정 언어의 XML에서 불러온 알람 원인 및 조치 목록
        /// </summary>
        private List<AlarmGuideInfo> _alarmGuides = new List<AlarmGuideInfo>();

        /// <summary>
        /// 현재 선택된 알람에 등록된 이미지 경로 목록
        /// </summary>
        private List<string> _imagePaths = new List<string>();

        /// <summary>
        /// 현재 화면에 표시 중인 이미지 순번
        ///
        /// 등록된 이미지가 없으면 -1을 사용한다.
        /// </summary>
        private int _currentImageIndex = -1;

        /// <summary>
        /// 알람 이미지 기능 사용 여부
        ///
        /// 이미지 기능 개발이 완료되기 전까지 false로 사용한다.
        /// 추후 기능을 공개할 때 true로 변경한다.
        /// </summary>
        private const bool UseAlarmGuideImage = false;

        /// <summary>
        /// 현재 발생한 알람 목록을 전달받아 화면을 생성한다.
        /// </summary>
        /// <param name="activeAlarms">현재 발생 중인 알람 목록</param>
        public AlarmGuideDialog(List<Alarm> activeAlarms)
        {
            InitializeComponent();

            _activeAlarms = activeAlarms ?? new List<Alarm>();

            // 현재 MMI 언어 설정에 해당하는 XML 언어 코드를 확인한다.
            _languageCode = AlarmGuideXmlManager.GetCurrentLanguageCode();

            // 현재 설정 언어의 알람 원인 및 조치 XML을 불러온다.
            _alarmGuides = AlarmGuideXmlManager.Load(_languageCode);

            InitializeImageFeature();
            InitializeLanguage();
            InitializeAlarmList();
        }
      
        /// <summary>
        /// 이미지 기능 사용 여부에 따라 이미지 관련 컨트롤을 표시하거나 숨긴다.
        ///
        /// 이미지 기능 개발이 완료될 때까지 관련 컨트롤을 숨긴다.
        /// </summary>
        private void InitializeImageFeature()
        {
            labelImage.Visible = UseAlarmGuideImage;
            labelImageCount.Visible = UseAlarmGuideImage;
            labelNoImage.Visible = UseAlarmGuideImage;
            pictureAlarmGuide.Visible = UseAlarmGuideImage;
            buttonImagePrevious.Visible = UseAlarmGuideImage;
            buttonImageNext.Visible = UseAlarmGuideImage;
            buttonImageZoom.Visible = UseAlarmGuideImage;

            if (UseAlarmGuideImage)
            {
                labelNoImage.BringToFront();
            }
            else
            {
                ClearImageData();
            }
        }



        /// <summary>
        /// 현재 설정된 언어를 화면에 적용한다.
        /// </summary>
        private void InitializeLanguage()
        {
            Text = Langs.ALARM_GUIDE_TITLE;
            labelAlarmList.Text = Langs.ALARM_GUIDE_ACTIVE_LIST;
            labelAlarmMessage.Text = Langs.ALARM_GUIDE_MESSAGE;
            labelCause.Text = Langs.ALARM_GUIDE_CAUSE;
            labelAction.Text = Langs.ALARM_GUIDE_ACTION;
            buttonClose.Text = Langs.ALARM_GUIDE_CLOSE;

            // 이미지 기능이 활성화된 경우에만 이미지 관련 문구를 적용한다.
            if (!UseAlarmGuideImage) return;

            labelImage.Text = Langs.ALARM_GUIDE_IMAGE;
            buttonImagePrevious.Text = Langs.ALARM_GUIDE_IMAGE_PREVIOUS;
            buttonImageNext.Text = Langs.ALARM_GUIDE_IMAGE_NEXT;
            buttonImageZoom.Text = Langs.ALARM_GUIDE_IMAGE_ZOOM;
        }

        /// <summary>
        /// 현재 발생 중인 알람을 목록에 표시한다.
        /// </summary>
        private void InitializeAlarmList()
        {
            listAlarms.Items.Clear();

            for (int i = 0; i < _activeAlarms.Count; i++)
            {
                Alarm alarm = _activeAlarms[i];

                if (alarm == null) continue;

                listAlarms.Items.Add(alarm);
            }

            // 알람이 하나 이상 있으면 첫 번째 알람을 자동으로 선택한다.
            if (listAlarms.Items.Count > 0) listAlarms.SelectedIndex = 0;
            else ClearAlarmGuide();
        }

        /// <summary>
        /// 발생 알람 목록에서 선택한 알람의 원인, 조치 및 이미지를 표시한다.
        /// </summary>
        private void listAlarms_SelectedIndexChanged(object sender, EventArgs e)
        {
            Alarm alarm = listAlarms.SelectedItem as Alarm;

            if (alarm == null)
            {
                ClearAlarmGuide();
                return;
            }

            DisplayAlarmGuide(alarm);
        }

        /// <summary>
        /// 선택한 알람의 메시지, 원인, 조치 및 이미지를 표시한다.
        /// </summary>
        /// <param name="alarm">선택한 알람</param>
        private void DisplayAlarmGuide(Alarm alarm)
        {
            AlarmGuideInfo guide = FindAlarmGuide(alarm.ID);

            txtAlarmMessage.Text = alarm.Title ?? "";
            txtCause.Text = NormalizeLineBreaks(guide?.Cause);
            txtAction.Text = NormalizeLineBreaks(guide?.Action);

            // 이미지 기능이 활성화된 경우에만 이미지 파일을 조회한다.
            if (UseAlarmGuideImage)
            {
                _imagePaths =
                    AlarmGuideImageManager.GetImagePaths(alarm.ID);

                _currentImageIndex =
                    _imagePaths.Count > 0 ? 0 : -1;

                DisplayCurrentImage();
            }
            else
            {
                ClearImageData();
            }
        }

        /// <summary>
        /// 현재 언어 XML에서 불러온 목록에서
        /// Alarm.ID에 해당하는 원인 및 조치를 조회한다.
        /// </summary>
        private AlarmGuideInfo FindAlarmGuide(int alarmId)
        {
            for (int i = 0; i < _alarmGuides.Count; i++)
            {
                AlarmGuideInfo guide = _alarmGuides[i];

                if (guide != null && guide.AlarmId == alarmId)
                {
                    return guide;
                }
            }

            return new AlarmGuideInfo(alarmId, "", "");
        }

        /// <summary>
        /// 현재 이미지 관련 데이터와 리소스를 초기화한다.
        /// </summary>
        private void ClearImageData()
        {
            DisposePreviewImage();

            _imagePaths.Clear();
            _currentImageIndex = -1;

            labelImageCount.Text = "";
            labelNoImage.Visible = false;

            buttonImagePrevious.Enabled = false;
            buttonImageNext.Enabled = false;
            buttonImageZoom.Enabled = false;
        }

        /// <summary>
        /// 현재 이미지 순번에 해당하는 이미지를 표시한다.
        /// </summary>
        private void DisplayCurrentImage()
        {
            DisposePreviewImage();

            if (_imagePaths == null || _imagePaths.Count == 0)
            {
                _currentImageIndex = -1;
                labelImageCount.Text = string.Format(
                    Langs.ALARM_GUIDE_IMAGE_COUNT,
                    0,
                    AlarmGuideImageManager.MaxImageCount);

                labelNoImage.Text = Langs.ALARM_GUIDE_IMAGE_NONE;
                //labelNoImage.Visible = true;
                labelNoImage.Visible = false;
                buttonImagePrevious.Enabled = false;
                buttonImageNext.Enabled = false;
                buttonImageZoom.Enabled = false;

                return;
            }

            if (_currentImageIndex < 0) _currentImageIndex = 0;
            if (_currentImageIndex >= _imagePaths.Count) _currentImageIndex = _imagePaths.Count - 1;

            pictureAlarmGuide.Image = AlarmGuideImageManager.LoadImage(_imagePaths[_currentImageIndex]);

            labelImageCount.Text = string.Format(
                Langs.ALARM_GUIDE_IMAGE_COUNT,
                _currentImageIndex + 1,
                _imagePaths.Count);

            labelNoImage.Text = Langs.ALARM_GUIDE_IMAGE_NONE;
            labelNoImage.Visible = pictureAlarmGuide.Image == null;

            buttonImagePrevious.Enabled = _currentImageIndex > 0;
            buttonImageNext.Enabled = _currentImageIndex < _imagePaths.Count - 1;
            buttonImageZoom.Enabled = pictureAlarmGuide.Image != null;
        }

        /// <summary>
        /// 현재 표시 중인 이미지 리소스를 해제한다.
        /// </summary>
        private void DisposePreviewImage()
        {
            if (pictureAlarmGuide.Image == null) return;

            pictureAlarmGuide.Image.Dispose();
            pictureAlarmGuide.Image = null;
        }

        /// <summary>
        /// 이전 이미지를 표시한다.
        /// </summary>
        private void buttonImagePrevious_Click(object sender, EventArgs e)
        {
            if (!UseAlarmGuideImage || _currentImageIndex <= 0) return;

            _currentImageIndex--;

            DisplayCurrentImage();
        }

        /// <summary>
        /// 다음 이미지를 표시한다.
        /// </summary>
        private void buttonImageNext_Click(object sender, EventArgs e)
        {
            if (!UseAlarmGuideImage || _imagePaths == null || _currentImageIndex >= _imagePaths.Count - 1) return;

            _currentImageIndex++;

            DisplayCurrentImage();
        }

        /// <summary>
        /// 현재 이미지를 별도 팝업으로 확대하여 표시한다.
        /// </summary>
        private void buttonImageZoom_Click(object sender, EventArgs e)
        {
            if (!UseAlarmGuideImage || pictureAlarmGuide.Image == null) return;

            using (Form imageForm = new Form())
            {
                PictureBox pictureBox = new PictureBox();
                Image zoomImage = new Bitmap(pictureAlarmGuide.Image);

                imageForm.Text = Langs.ALARM_GUIDE_IMAGE;
                imageForm.StartPosition = FormStartPosition.CenterParent;
                imageForm.Size = new Size(1000, 700);
                imageForm.MinimumSize = new Size(600, 400);
                imageForm.ShowIcon = false;
                imageForm.MaximizeBox = true;
                imageForm.MinimizeBox = false;

                pictureBox.Dock = DockStyle.Fill;
                pictureBox.BackColor = Color.Black;
                pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                pictureBox.Image = zoomImage;

                imageForm.Controls.Add(pictureBox);
                imageForm.ShowDialog(this);

                pictureBox.Image = null;
                zoomImage.Dispose();
                pictureBox.Dispose();
            }
        }

        /// <summary>
        /// 화면에 표시된 알람 원인, 조치 및 이미지 정보를 초기화한다.
        /// </summary>
        private void ClearAlarmGuide()
        {
            txtAlarmMessage.Text = "";
            txtCause.Text = "";
            txtAction.Text = "";

            ClearImageData();
        }

        /// <summary>
        /// 닫기 버튼을 선택하면 원인 및 조치 화면을 닫는다.
        /// </summary>
        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// ListBox에서 Alarm.ToString() 대신 알람 메시지만 표시한다.
        /// </summary>
        private void listAlarms_Format(object sender, ListControlConvertEventArgs e)
        {
            Alarm alarm = e.ListItem as Alarm;

            if (alarm != null) e.Value = alarm.Title ?? "";
        }

        /// <summary>
        /// 화면 종료 시 PictureBox에서 사용하는 이미지 리소스를 해제한다.
        /// </summary>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            DisposePreviewImage();

            base.OnFormClosed(e);
        }

        /// <summary>
        /// XML 줄바꿈을 Windows TextBox 줄바꿈으로 변환한다.
        /// </summary>
        private string NormalizeLineBreaks(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";

            return value
                .Replace("\r\n", "\n")
                .Replace("\r", "\n")
                .Replace("\n", System.Environment.NewLine);
        }
    }
}