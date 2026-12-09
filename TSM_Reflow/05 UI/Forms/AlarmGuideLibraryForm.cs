using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
using System.IO;

using TsmReference;
using TSM_Reflow._07_Data;

namespace TSM_Reflow._05_UI.Forms
{
    /// <summary>
    /// 알람별 원인 및 조치 내용을 수정하는 라이브러리 화면
    /// </summary>
    public partial class AlarmGuideLibraryForm : Form
    {
        /// <summary>
        /// XML 파일을 직접 수정하지 않기 위한 임시 편집 목록
        /// </summary>
        private List<AlarmGuideInfo> _editingGuides = new List<AlarmGuideInfo>();

        /// <summary>
        /// 현재 화면에 표시된 알람 ID
        /// </summary>
        private int _selectedAlarmId = -1;

        /// <summary>
        /// 프로그램에서 TextBox 내용을 변경하는 중인지 표시
        /// </summary>
        private bool _isLoading;

        /// <summary>
        /// 사용자가 내용을 수정했는지 표시
        /// </summary>
        private bool _isModified;

        /// <summary>
        /// 알람별로 현재 편집 중인 이미지 경로 목록
        ///
        /// 저장 버튼을 누르기 전에는 실제 이미지 폴더를 변경하지 않는다.
        /// </summary>
        private Dictionary<int, List<string>> _editingImagePaths = new Dictionary<int, List<string>>();

        /// <summary>
        /// 이미지가 추가, 교체 또는 삭제된 알람 ID 목록
        /// </summary>
        private HashSet<int> _modifiedImageAlarmIds = new HashSet<int>();

        /// <summary>
        /// 현재 화면에 표시 중인 이미지 순번
        ///
        /// 이미지가 없으면 -1을 사용한다.
        /// </summary>
        private int _currentImageIndex = -1;
        /// <summary>
        /// 편집 기능 활성화 여부
        /// </summary>
        private bool _editEnabled;

        /// <summary>
        /// 알람 이미지 기능 사용 여부
        ///
        /// 이미지 기능 개발이 완료되기 전까지 false로 사용한다.
        /// 추후 기능 공개 시 true로 변경한다.
        /// </summary>
        private const bool UseAlarmGuideImage = false;

        /// <summary>
        /// 현재 MMI 언어 설정에 해당하는 XML 언어 코드
        /// </summary>
        private string _languageCode = "";


        public AlarmGuideLibraryForm()
        {
            InitializeComponent();

            // 현재 MMI 언어 설정에 해당하는 XML 언어 코드를 확인한다.
            _languageCode = AlarmGuideXmlManager.GetCurrentLanguageCode();

            InitializeImageFeature();
            InitializeLanguage();
            CreateEditingGuides();
            InitializeAlarmList();

            // 화면을 처음 열었을 때는 편집 기능을 비활성화한다.
            SetEditEnabled(false);
        }

        /// <summary>
        /// 이미지 기능 사용 여부에 따라 이미지 관련 컨트롤을 표시하거나 숨긴다.
        /// </summary>
        private void SetImageFeatureVisible(bool visible)
        {
            labelImage.Visible = visible;
            pictureAlarmGuide.Visible = visible;
            labelNoImage.Visible = visible;
            labelImageCount.Visible = visible;
            buttonImagePrevious.Visible = visible;
            buttonImageNext.Visible = visible;
            buttonImageAdd.Visible = visible;
            buttonImageReplace.Visible = visible;
            buttonImageDelete.Visible = visible;
            buttonImageZoom.Visible = visible;
        }

        /// <summary>
        /// 이미지 기능 사용 여부를 화면에 적용한다.
        /// </summary>
        private void InitializeImageFeature()
        {
            SetImageFeatureVisible(UseAlarmGuideImage);

            if (UseAlarmGuideImage)
            {
                labelNoImage.BringToFront();
            }
            else
            {
                ClearCurrentImage();

                buttonImageAdd.Enabled = false;
                buttonImageReplace.Enabled = false;
                buttonImageDelete.Enabled = false;
                buttonImagePrevious.Enabled = false;
                buttonImageNext.Enabled = false;
                buttonImageZoom.Enabled = false;
            }
        }

        /// <summary>
        /// 원인, 조치 및 이미지 편집 기능의 활성화 여부를 설정한다.
        /// 
        /// 알람 및 이미지 조회 기능은 편집 활성화 여부와 관계없이 사용할 수 있다.
        /// </summary>
        private void SetEditEnabled(bool enabled)
        {
            _editEnabled = enabled;

            // 비활성화 상태에서도 내용을 읽을 수 있도록 Enabled 대신 ReadOnly를 사용한다.
            txtCause.ReadOnly = !enabled;
            txtAction.ReadOnly = !enabled;

            if (!UseAlarmGuideImage) return;

            // 현재 알람 및 이미지 상태에 맞게 버튼 상태를 다시 계산한다.
            int imageCount = _selectedAlarmId >= 0 ? GetEditingImagePaths(_selectedAlarmId).Count : 0;

            SetImageButtonEnabled(_selectedAlarmId >= 0, imageCount);
        }

        /// <summary>
        /// 현재 설정된 언어를 화면에 적용한다.
        /// </summary>
        private void InitializeLanguage()
        {
            Text = Langs.ALARM_GUIDE_LIBRARY_TITLE;
            labelAlarmList.Text = Langs.ALARM_GUIDE_ACTIVE_LIST;
            labelAlarmMessage.Text = Langs.ALARM_GUIDE_MESSAGE;
            labelCause.Text = Langs.ALARM_GUIDE_CAUSE;
            labelAction.Text = Langs.ALARM_GUIDE_ACTION;
            buttonSave.Text = Langs.ALARM_GUIDE_SAVE;
            buttonClose.Text = Langs.ALARM_GUIDE_CLOSE;
            checkEditEnabled.Text = Langs.ALARM_GUIDE_EDIT_ENABLE;

            if (!UseAlarmGuideImage) return;

            labelImage.Text = Langs.ALARM_GUIDE_IMAGE;
            buttonImageAdd.Text = Langs.ALARM_GUIDE_IMAGE_ADD;
            buttonImageReplace.Text = Langs.ALARM_GUIDE_IMAGE_REPLACE;
            buttonImageDelete.Text = Langs.ALARM_GUIDE_IMAGE_DELETE;
            buttonImagePrevious.Text = Langs.ALARM_GUIDE_IMAGE_PREVIOUS;
            buttonImageNext.Text = Langs.ALARM_GUIDE_IMAGE_NEXT;
            buttonImageZoom.Text = Langs.ALARM_GUIDE_IMAGE_ZOOM;
        }

        /// <summary>
        /// 현재 설정 언어의 XML에서 알람 원인 및 조치를 불러와
        /// 임시 편집 목록을 생성한다.
        /// </summary>
        private void CreateEditingGuides()
        {
            _editingGuides.Clear();

            List<AlarmGuideInfo> savedGuides =
                AlarmGuideXmlManager.Load(_languageCode);

            for (int i = 0; i < savedGuides.Count; i++)
            {
                AlarmGuideInfo savedGuide = savedGuides[i];

                if (savedGuide == null) continue;

                _editingGuides.Add(
                    new AlarmGuideInfo(
                        savedGuide.AlarmId,
                        savedGuide.Cause ?? "",
                        savedGuide.Action ?? ""));
            }
        }

        /// <summary>
        /// 전체 알람을 왼쪽 목록에 표시한다.
        /// </summary>
        private void InitializeAlarmList()
        {
            listAlarms.Items.Clear();

            for (int i = 0; i < Alarms.Get().Count; i++)
            {
                Alarm alarm = Alarms.Get()[i];

                if (alarm == null)
                {
                    continue;
                }

                listAlarms.Items.Add(alarm);
            }

            if (listAlarms.Items.Count > 0)
            {
                listAlarms.SelectedIndex = 0;
            }
            else
            {
                ClearAlarmGuide();
            }
        }

        /// <summary>
        /// 알람 목록에 ID와 알람 메시지를 표시한다.
        /// </summary>
        private void listAlarms_Format(object sender, ListControlConvertEventArgs e)
        {
            Alarm alarm = e.ListItem as Alarm;

            if (alarm == null)
            {
                return;
            }

            e.Value = string.Format("[{0:D2}] {1}", alarm.ID, alarm.Title ?? "");
        }

        /// <summary>
        /// 알람 선택이 변경되면 기존 입력 내용을 임시 저장하고
        /// 새로 선택한 알람 내용을 표시한다.
        /// </summary>
        private void listAlarms_SelectedIndexChanged(object sender, EventArgs e)
        {
            SaveCurrentGuideToEditingList();

            Alarm alarm = listAlarms.SelectedItem as Alarm;

            if (alarm == null)
            {
                ClearAlarmGuide();
                return;
            }

            _selectedAlarmId = alarm.ID;

            DisplayAlarmGuide(alarm);
        }

        /// <summary>
        /// 선택한 알람의 메시지, 원인 및 조치를 표시한다.
        /// </summary>
        private void DisplayAlarmGuide(Alarm alarm)
        {
            _isLoading = true;

            AlarmGuideInfo guide = FindEditingGuide(alarm.ID);

            txtAlarmMessage.Text = alarm.Title ?? "";
            txtCause.Text = NormalizeLineBreaks(guide?.Cause);
            txtAction.Text = NormalizeLineBreaks(guide?.Action);

            if (UseAlarmGuideImage)
            {
                List<string> imagePaths = GetEditingImagePaths(alarm.ID);

                _currentImageIndex = imagePaths.Count > 0 ? 0 : -1;

                DisplayCurrentImage();
            }
            else
            {
                ClearCurrentImage();
            }

            _isLoading = false;
        }

        /// <summary>
        /// 현재 이미지 편집 데이터와 미리보기 리소스를 초기화한다.
        /// </summary>
        private void ClearImageData()
        {
            DisposePreviewImage();
            _editingImagePaths.Clear();
            _modifiedImageAlarmIds.Clear();
            _currentImageIndex = -1;
        }

        /// <summary>
        /// 편집 목록에서 알람 ID에 해당하는 이미지 경로 목록을 반환한다.
        ///
        /// 처음 조회할 때 실제 저장 폴더의 이미지 목록을 복사한다.
        /// </summary>
        private List<string> GetEditingImagePaths(int alarmId)
        {
            if (!_editingImagePaths.ContainsKey(alarmId)) _editingImagePaths.Add(alarmId, AlarmGuideImageManager.GetImagePaths(alarmId));

            return _editingImagePaths[alarmId];
        }

        /// <summary>
        /// 현재 이미지 미리보기 정보만 초기화한다.
        /// </summary>
        private void ClearCurrentImage()
        {
            DisposePreviewImage();
            _currentImageIndex = -1;
            labelNoImage.Visible = false;
        }

        /// <summary>
        /// 현재 선택된 이미지의 미리보기와 버튼 상태를 갱신한다.
        /// </summary>
        private void DisplayCurrentImage()
        {
            if (!UseAlarmGuideImage)
            {
                ClearCurrentImage();
                return;
            }

            DisposePreviewImage();

            if (_selectedAlarmId < 0)
            {
                _currentImageIndex = -1;
                labelImageCount.Text = string.Format(Langs.ALARM_GUIDE_IMAGE_COUNT, 0, AlarmGuideImageManager.MaxImageCount);
                labelNoImage.Text = Langs.ALARM_GUIDE_IMAGE_NONE;
                labelNoImage.Visible = true;
                SetImageButtonEnabled(false, 0);
                return;
            }

            List<string> paths = GetEditingImagePaths(_selectedAlarmId);
            int imageCount = paths.Count;

            if (imageCount == 0)
            {
                _currentImageIndex = -1;
                labelImageCount.Text = string.Format(Langs.ALARM_GUIDE_IMAGE_COUNT, 0, AlarmGuideImageManager.MaxImageCount);
                labelNoImage.Text = Langs.ALARM_GUIDE_IMAGE_NONE;
                labelNoImage.Visible = true;
                SetImageButtonEnabled(true, 0);
                return;
            }

            if (_currentImageIndex < 0) _currentImageIndex = 0;
            if (_currentImageIndex >= imageCount) _currentImageIndex = imageCount - 1;

            pictureAlarmGuide.Image = AlarmGuideImageManager.LoadImage(paths[_currentImageIndex]);
            labelImageCount.Text = string.Format(Langs.ALARM_GUIDE_IMAGE_COUNT, _currentImageIndex + 1, imageCount);
            labelNoImage.Visible = pictureAlarmGuide.Image == null;

            SetImageButtonEnabled(true, imageCount);
        }

        /// <summary>
        /// 현재 이미지 상태에 따라 관련 버튼의 활성화 여부를 설정한다.
        /// </summary>
        private void SetImageButtonEnabled(bool alarmSelected, int imageCount)
        {
            // 이미지 변경 기능은 편집 활성화 상태에서만 사용할 수 있다.
            buttonImageAdd.Enabled = _editEnabled && alarmSelected && imageCount < AlarmGuideImageManager.MaxImageCount;
            buttonImageReplace.Enabled = _editEnabled && alarmSelected && imageCount > 0;
            buttonImageDelete.Enabled = _editEnabled && alarmSelected && imageCount > 0;

            // 이미지 조회 기능은 편집 활성화 여부와 관계없이 사용할 수 있다.
            buttonImagePrevious.Enabled = imageCount > 1 && _currentImageIndex > 0;
            buttonImageNext.Enabled = imageCount > 1 && _currentImageIndex < imageCount - 1;
            buttonImageZoom.Enabled = pictureAlarmGuide.Image != null;
        }

        /// <summary>
        /// PictureBox에 표시 중인 이미지 리소스를 해제한다.
        /// </summary>
        private void DisposePreviewImage()
        {
            if (pictureAlarmGuide.Image == null) return;

            pictureAlarmGuide.Image.Dispose();
            pictureAlarmGuide.Image = null;
        }

        /// <summary>
        /// 사용자에게 이미지 파일을 선택받아 경로를 반환한다.
        /// </summary>
        private string SelectImageFile()
        {
            if (!UseAlarmGuideImage) return "";

            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = Langs.ALARM_GUIDE_IMAGE_SELECT;
                dialog.Filter = "Image Files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp";
                dialog.Multiselect = false;

                if (dialog.ShowDialog(this) != DialogResult.OK) return "";

                string errorMessage;

                if (!AlarmGuideImageManager.ValidateImage(dialog.FileName, out errorMessage))
                {
                    MessageBox.Show(errorMessage, Langs.ALARM_GUIDE_LIBRARY_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return "";
                }

                return dialog.FileName;
            }
        }

        /// <summary>
        /// 현재 알람에 새로운 이미지를 추가한다.
        /// </summary>
        private void buttonImageAdd_Click(object sender, EventArgs e)
        {
            if (!UseAlarmGuideImage) return;

            if (!_editEnabled || _selectedAlarmId < 0) return;

            List<string> paths = GetEditingImagePaths(_selectedAlarmId);

            if (paths.Count >= AlarmGuideImageManager.MaxImageCount)
            {
                MessageBox.Show(
                    Langs.ALARM_GUIDE_IMAGE_MAX_COUNT,
                    Langs.ALARM_GUIDE_LIBRARY_TITLE,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            string selectedPath = SelectImageFile();

            if (string.IsNullOrEmpty(selectedPath)) return;

            paths.Add(selectedPath);
            _currentImageIndex = paths.Count - 1;
            _modifiedImageAlarmIds.Add(_selectedAlarmId);
            _isModified = true;

            DisplayCurrentImage();
        }

        /// <summary>
        /// 현재 표시 중인 이미지를 새 이미지로 교체한다.
        /// </summary>
        private void buttonImageReplace_Click(object sender, EventArgs e)
        {
            if (!UseAlarmGuideImage) return;

            if (!_editEnabled || _selectedAlarmId < 0 || _currentImageIndex < 0) return;

            List<string> paths = GetEditingImagePaths(_selectedAlarmId);

            if (_currentImageIndex >= paths.Count) return;

            string selectedPath = SelectImageFile();

            if (string.IsNullOrEmpty(selectedPath)) return;

            paths[_currentImageIndex] = selectedPath;
            _modifiedImageAlarmIds.Add(_selectedAlarmId);
            _isModified = true;

            DisplayCurrentImage();
        }

        /// <summary>
        /// 현재 표시 중인 이미지를 편집 목록에서 삭제한다.
        ///
        /// 저장 버튼을 누르기 전에는 실제 이미지 파일을 삭제하지 않는다.
        /// </summary>
        private void buttonImageDelete_Click(object sender, EventArgs e)
        {
            if (!UseAlarmGuideImage) return;

            if (!_editEnabled || _selectedAlarmId < 0 || _currentImageIndex < 0) return;

            List<string> paths = GetEditingImagePaths(_selectedAlarmId);

            if (_currentImageIndex >= paths.Count) return;

            DialogResult result = MessageBox.Show(
                Langs.ALARM_GUIDE_IMAGE_DELETE_CONFIRM,
                Langs.ALARM_GUIDE_LIBRARY_TITLE,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            paths.RemoveAt(_currentImageIndex);

            if (_currentImageIndex >= paths.Count) _currentImageIndex = paths.Count - 1;

            _modifiedImageAlarmIds.Add(_selectedAlarmId);
            _isModified = true;

            DisplayCurrentImage();
        }

        /// <summary>
        /// 이전 이미지를 표시한다.
        /// </summary>
        private void buttonImagePrevious_Click(object sender, EventArgs e)
        {
            if(UseAlarmGuideImage ||  _currentImageIndex <= 0) return;

            _currentImageIndex--;

            DisplayCurrentImage();
        }

        /// <summary>
        /// 다음 이미지를 표시한다.
        /// </summary>
        private void buttonImageNext_Click(object sender, EventArgs e)
        {
            if (!UseAlarmGuideImage) return;

            if (_selectedAlarmId < 0) return;

            List<string> paths = GetEditingImagePaths(_selectedAlarmId);

            if (_currentImageIndex >= paths.Count - 1) return;

            _currentImageIndex++;

            DisplayCurrentImage();
        }

        /// <summary>
        /// 현재 이미지를 별도 팝업으로 확대하여 표시한다.
        /// </summary>
        private void buttonImageZoom_Click(object sender, EventArgs e)
        {
            if (!UseAlarmGuideImage) return;

            if (pictureAlarmGuide.Image == null) return;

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
        /// 임시 편집 목록에서 알람 ID에 해당하는 데이터를 조회한다.
        /// </summary>
        private AlarmGuideInfo FindEditingGuide(int alarmId)
        {
            for (int i = 0; i < _editingGuides.Count; i++)
            {
                AlarmGuideInfo guide = _editingGuides[i];

                if (guide != null && guide.AlarmId == alarmId)
                {
                    return guide;
                }
            }

            AlarmGuideInfo newGuide = new AlarmGuideInfo(alarmId, "", "");

            _editingGuides.Add(newGuide);

            return newGuide;
        }

        /// <summary>
        /// 현재 입력 내용을 임시 편집 목록에 반영한다.
        /// </summary>
        private void SaveCurrentGuideToEditingList()
        {
            if (_selectedAlarmId < 0)
            {
                return;
            }

            AlarmGuideInfo guide = FindEditingGuide(_selectedAlarmId);

            guide.Cause = txtCause.Text ?? "";
            guide.Action = txtAction.Text ?? "";
        }

        /// <summary>
        /// 원인 내용이 변경되면 수정 상태를 기록한다.
        /// </summary>
        private void txtCause_TextChanged(object sender, EventArgs e)
        {
            if (_isLoading || !_editEnabled)
            {
                return;
            }

            _isModified = true;
        }

        /// <summary>
        /// 조치 내용이 변경되면 수정 상태를 기록한다.
        /// </summary>
        private void txtAction_TextChanged(object sender, EventArgs e)
        {
            if (_isLoading || !_editEnabled) return;

            _isModified = true;
        }

        /// <summary>
        /// 수정한 원인 및 조치 내용을 현재 설정 언어의 XML에 저장한다.
        /// </summary>
        private void buttonSave_Click(object sender, EventArgs e)
        {
            SaveCurrentGuideToEditingList();

            // 이미지 기능을 사용하는 경우에만 변경된 이미지를 저장한다.
            if (UseAlarmGuideImage)
            {
                foreach (int alarmId in _modifiedImageAlarmIds)
                {
                    List<string> paths = GetEditingImagePaths(alarmId);

                    if (AlarmGuideImageManager.SaveImages(alarmId, paths))
                    {
                        continue;
                    }

                    MessageBox.Show(
                        Langs.ALARM_GUIDE_IMAGE_SAVE_FAILED,
                        Langs.ALARM_GUIDE_LIBRARY_TITLE,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }
            }

            // 현재 설정 언어에 해당하는 XML 파일에 저장한다.
            bool saved = AlarmGuideXmlManager.Save(_languageCode, _editingGuides);

            if (!saved)
            {
                MessageBox.Show(
                    "알람 원인 및 조치 XML을 저장하지 못했습니다.",
                    Langs.ALARM_GUIDE_LIBRARY_TITLE,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (UseAlarmGuideImage)
            {
                List<int> savedAlarmIds = new List<int>(_modifiedImageAlarmIds);

                for (int i = 0; i < savedAlarmIds.Count; i++)
                {
                    int alarmId = savedAlarmIds[i];

                    _editingImagePaths[alarmId] = AlarmGuideImageManager.GetImagePaths(alarmId);
                }

                _modifiedImageAlarmIds.Clear();
                DisplayCurrentImage();
            }

            _isModified = false;

            // 저장 후 편집 상태를 해제한다.
            checkEditEnabled.Checked = false;
            SetEditEnabled(false);

            MessageBox.Show(
                Langs.ALARM_GUIDE_SAVE_COMPLETE,
                Langs.ALARM_GUIDE_LIBRARY_TITLE,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /// <summary>
        /// 라이브러리 화면을 닫는다.
        /// </summary>
        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// 저장하지 않은 수정 내용이 있으면 종료 여부를 확인한다.
        /// </summary>
        private void AlarmGuideLibraryForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_isModified)
            {
                return;
            }

            DialogResult result = MessageBox.Show(
                Langs.ALARM_GUIDE_CLOSE_CONFIRM,
                Langs.ALARM_GUIDE_LIBRARY_TITLE,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        /// <summary>
        /// 우측 상세 내용을 초기화한다.
        /// </summary>
        private void ClearAlarmGuide()
        {
            _isLoading = true;

            _selectedAlarmId = -1;
            _currentImageIndex = -1;

            txtAlarmMessage.Text = "";
            txtCause.Text = "";
            txtAction.Text = "";

            if (UseAlarmGuideImage) DisplayCurrentImage();
            else ClearCurrentImage();

            _isLoading = false;
        }

        /// <summary>
        /// 화면 종료 시 미리보기 이미지 리소스를 해제한다.
        /// </summary>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            DisposePreviewImage();

            base.OnFormClosed(e);
        }

        /// <summary>
        /// 편집 활성화 체크 상태에 따라 수정 기능을 활성화하거나 비활성화한다.
        /// </summary>
        private void checkEditEnabled_CheckedChanged(object sender, EventArgs e)
        {
            SetEditEnabled(checkEditEnabled.Checked);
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