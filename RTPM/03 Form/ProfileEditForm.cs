using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using RTPM.Controls;

namespace RTPM.RunProfile
{
    public partial class ProfileEditForm : Form
    {
        private const string VIEW_CHECK_NAME = "chkViewCh";
        
        private const string MOVE_CHECK_NAME = "chkMoveCh";
        
        private ProfileDataView profile;
        
        private List<double>[] original = new List<double>[Pv.CHANNEL_COUNT];

        private int[] moveDistances = new int[Pv.CHANNEL_COUNT];
        
        private bool IsCalibrationAfter = false;

        public ProfileEditForm(ProfileDataView profile, bool IsCalibrationAfter, string modelName, string dir)
        {
            InitializeComponent();
            InitializeChannelControls();

            this.profile = profile;

            txtMoveDistance.SetValue(50);

            CheckBox chkView = null;
            CheckBox chkMove = null;
            for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
            {
                chkView = ((CheckBox)grpView.Controls[VIEW_CHECK_NAME + (i + 1)]);
                chkView.CheckedChanged += new EventHandler(EditDialog_ViewCheckedChanged);

                chkMove = ((CheckBox)grpMove.Controls[MOVE_CHECK_NAME + (i + 1)]);
                chkMove.CheckedChanged += new EventHandler(EditDialog_MoveCheckedChanged);
            }

            UpdateUi(IsCalibrationAfter, modelName, dir);

            this.Text = profile.MainPage.GetPrefixSide() + "EditDialog";
        }

        /// <summary>
        /// 현재 채널 수에 맞춰 선택 및 이동 버튼과 창 크기를 구성합니다.
        /// </summary>
        private void InitializeChannelControls()
        {
            int oldHeight = grpView.Height + grpMove.Height;
            SuspendLayout();
            grpView.SuspendLayout();
            grpMove.SuspendLayout();
            try
            {
                int viewBottom = InitializeChannelGroup(grpView, VIEW_CHECK_NAME);
                int moveBottom = InitializeChannelGroup(grpMove, MOVE_CHECK_NAME);
                grpView.Height = viewBottom + 12;

                int moveOffset = moveBottom + 12 - btnMoveLeft.Top;
                btnMoveLeft.Top += moveOffset;
                btnMoveRight.Top += moveOffset;
                txtMoveDistance.Top += moveOffset;
                label1.Top += moveOffset;
                grpMove.Height = btnMoveLeft.Bottom + 8;
                chkAllOfView.TabIndex = chkAllOfMove.TabIndex = 0;
                ClientSize = new Size(ClientSize.Width, ClientSize.Height + grpView.Height + grpMove.Height - oldHeight);
            }
            finally
            {
                grpMove.ResumeLayout(false);
                grpView.ResumeLayout(false);
                ResumeLayout(true);
            }
        }

        /// <summary>
        /// 현재 채널 수에 맞춰 채널 버튼을 생성하고 배치합니다.
        /// </summary>
        private static int InitializeChannelGroup(GroupBox group, string namePrefix)
        {
            int bottom = 0;
            for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
            {
                string name = namePrefix + (i + 1);
                CheckBox channel = group.Controls[name] as CheckBox;
                if (channel == null)
                {
                    channel = new CheckBox
                    {
                        Name = name,
                        Text = "CH" + (i + 1),
                        AutoSize = true,
                        Margin = new Padding(3, 4, 3, 4),
                        UseVisualStyleBackColor = true
                    };
                    group.Controls.Add(channel);
                }
                channel.Location = new Point(82 + (i % 4) * 82, 22 + (i / 4) * 24);
                channel.Size = channel.GetPreferredSize(Size.Empty);
                channel.TabIndex = i + 1;
                bottom = Math.Max(bottom, channel.Bottom);
            }
            return bottom;
        }

        private void EditDialog_Shown(object sender, EventArgs e)
        {
            this.Location = new Point(profile.MainPage.Location.X + profile.MainPage.Width - this.Width, profile.MainPage.Location.Y);
            //윈도우 창의 “시스템 메뉴(좌상단 아이콘 메뉴 / 타이틀바 우클릭 메뉴)”에서 ‘닫기(X)’ 항목을 비활성화
            MainForm.EnableMenuItem(MainForm.GetSystemMenu(this.Handle, false), MainForm.SC_CLOSE, MainForm.MF_GRAYED);
        }

        private void EditDialog_FormClosed(object sender, FormClosedEventArgs e)
        {
        }

        private void EditDialog_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (profile.MainPage.TcSerialPort != null && !profile.MainPage.UiSettingPage.ExtraSensorPlcEnabeld)
            {
                profile.MainPage.TcSerialPort.TimerStart();
            }

            if (profile.MainPage.ExtraSensorPlcLinker != null && profile.MainPage.UiSettingPage.ExtraSensorPlcEnabeld)
            {
                profile.MainPage.ExtraSensorPlcLinker.TimerStart();
            }
            this.Visible = false;
            profile.MainPage.Focus();
            e.Cancel = true;
        }

        private void BtnApply_Click(object sender, EventArgs e)
        {
            if (DialogResult.OK == NMessageBox.Show(
                $"{Langs.MESSAGE_DO_YOU_WANT_CALIBRATIONS_APPLY} \nFile [{textBox1.Text}]", 
                "RTPM", NMessageBoxButtons.OKCancel, MessageBoxIcon.Question))
            {
                if (!profile.SaveRecipe(textBox2.Text + "\\" + textBox1.Text))
                {
                    return;
                }

                double f = -profile.SettingPage.SensorPosition;
                double r = profile.SettingPage.ConveyorLength + f;
                bool change = false;
                for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
                {
                    Series s = profile.GetReferenceProfileSeries(i);
                    if (s.Points.Count > 0)
                    {
                        if (original[i] == null)
                        {
                            original[i] = new List<double>();
                        }
                        else
                        {
                            original[i].Clear();
                        }
                        for (int ii = 0; ii < s.Points.Count; ii++)
                        {
                            double d = s.Points[ii].XValue;
                            if (d >= f && d <= r)
                            {
                                original[i].Add((double)s.Points[ii].YValues[0]);
                            }
                        }
                        profile.Recipe.SetCalibrationDatas(i, original[i]);
                        change = true;
                    }
                }
                if (change)
                {
                    profile.Recipe.SetCalibrationStartTime = (double)profile.ConvertDistanceToTime((decimal)f);
                    profile.SaveRecipe(textBox2.Text + "\\" + textBox1.Text);
                    profile.SetCalibrationDataAndEnabled(true, true);
                }
                this.Close();
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (DialogResult.OK == NMessageBox.Show(Langs.MESSAGE_DO_YOU_WANT_RETURN, "RTPM", NMessageBoxButtons.OKCancel, MessageBoxIcon.Question))
            {
                OnReturnButtonClicked();
                for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
                {
                    if (((CheckBox)grpMove.Controls[MOVE_CHECK_NAME + (i + 1)]).Enabled)
                    {
                        var olddatas = profile.Recipe.GetProfileChData(i);
                        if (original[i] == null || original[i].Count == 0)
                        {
                            original[i] = olddatas.ConvertAll(x => x);
                        }
                    }
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if ((!IsCalibrationAfter && !btnReturn.Enabled) || DialogResult.OK == NMessageBox.Show(Langs.MESSAGE_DO_YOU_WANT_CANCEL, "RTPM", NMessageBoxButtons.OKCancel, MessageBoxIcon.Question))
            {
                if (IsCalibrationAfter)
                {
                    profile.ReturnRecipe();
                }
                else
                {
                    OnReturnButtonClicked();
                }
                profile.SaveRecipe();
                profile.SetCalibrationDataAndEnabled(true, true);
                this.Close();
            }
        }

        public void ChangeLanguage()
        {
            btnAccept.Text = Langs.BUTTON_APPLY;
            btnCancel.Text = Langs.BUTTON_CANCEL;
            btnReturn.Text = Langs.CALIBRATATION_EDIT_RETURN;

            grpView.Text = Langs.CALIBRATATION_EDIT_VIEW;
            grpMove.Text = Langs.CALIBRATATION_EDIT_MOVE;

            lblRecipeName.Text = Langs.CALIBRATATION_EDIT_RECIPE_NAME;
            lblSaveDirectory.Text = Langs.CALIBRATATION_EDIT_SAVE_DIRECTORY;
        }

        public void UpdateUi(bool IsCalibrationAfter, string modelName, string dir)
        {
            ChangeLanguage();

            if (profile.MainPage.TcSerialPort != null)
            {
                profile.MainPage.TcSerialPort.TimerStop();
            }

            this.IsCalibrationAfter = IsCalibrationAfter;
            textBox1.Text = modelName;
            textBox2.Text = dir;
            textBox1.Enabled = IsCalibrationAfter;

            CheckBox chkView = null;
            CheckBox chkMove = null;

            for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
            {
                chkView = ((CheckBox)grpView.Controls[VIEW_CHECK_NAME + (i + 1)]);
                chkView.Enabled = profile.IsProfileSensorEnabled(i);
                chkView.Checked = chkView.Enabled && profile.IsChEnabled(i);

                chkMove = ((CheckBox)grpMove.Controls[MOVE_CHECK_NAME + (i + 1)]);
                chkMove.Enabled = chkView.Enabled;
                chkMove.Checked = chkView.Checked;

                if (original[i] != null)
                {
                    original[i].Clear();
                    original[i] = null;
                }
            }

            for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
            {
                moveDistances[i] = 0;

                var checkBox = (CheckBox)grpMove.Controls[MOVE_CHECK_NAME + (i + 1)];
                if (checkBox.Enabled)
                {
                    var olddatas = profile.Recipe.GetProfileChData(i);
                    if (original[i] == null || original[i].Count == 0)
                    {
                        original[i] = olddatas.ConvertAll(x => x);
                    }
                }
            }
        }

        private void EditDialog_MoveCheckedChanged(object sender, EventArgs e)
        {
            //CheckBox check = (CheckBox)sender;
            bool checks = false;
            for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
            {
                if (((CheckBox)grpMove.Controls[MOVE_CHECK_NAME + (i + 1)]).Checked)
                {
                    checks = true;
                    break;
                }
            }
            btnMoveLeft.Enabled = checks;
            btnMoveRight.Enabled = checks;
        }

        private void EditDialog_ViewCheckedChanged(object sender, EventArgs e)
        {
            CheckBox check = (CheckBox)sender;
            for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
            {
                if (((CheckBox)grpView.Controls[VIEW_CHECK_NAME + (i + 1)]).Equals(check))
                {
                    profile.SetReferenceProfileSensorEnabled(i, check.Checked);
                    break;
                }
            }
        }

        private void btnMoveLeft_Click(object sender, EventArgs e)
        {
            MoveGraph(-txtMoveDistance.GetIntValue());
        }

        private void btnMoveRight_Click(object sender, EventArgs e)
        {
            MoveGraph(txtMoveDistance.GetIntValue());
        }

        private void MoveGraph(int dist)
        {
            if (dist == 0)
            {
                return;
            }

            bool change = false;

            for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
            {
                if (!((CheckBox)grpMove.Controls[MOVE_CHECK_NAME + (i + 1)]).Checked)
                {
                    continue;
                }

                var source = original[i];
                if (source == null || source.Count == 0)
                {
                    continue;
                }

                moveDistances[i] += dist;
                profile.OnSeriesMoved(i, source, moveDistances[i]);
                change = true;
            }

            if (change)
            {
                btnReturn.Enabled = true;
            }
        }

        private void OnReturnButtonClicked()
        {
            for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
            {
                if (((CheckBox)grpMove.Controls[MOVE_CHECK_NAME + (i + 1)]).Enabled)
                {
                    if (original[i] != null)
                    {
                        var temperatures = original[i].ConvertAll(x => x);
                        moveDistances[i] = 0;
                        profile.OnSeriesMoved(i, temperatures);
                        profile.Recipe.SetCalibrationDatas(i, temperatures);
                        original[i].Clear();
                        btnReturn.Enabled = false;
                    }
                }
            }
        }

        private void btnShowFolderBrowser_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderDialog = new FolderBrowserDialog();
            folderDialog.SelectedPath = textBox2.Text;
            if (folderDialog.ShowDialog() == DialogResult.OK)
            {
                textBox2.Text = folderDialog.SelectedPath;
            }
        }

        private void chkAllOfView_CheckedChanged(object s, EventArgs e)
        {
            if (s is CheckBox all)
            {
                for (int i = 1; i <= Pv.CHANNEL_COUNT; i++)
                {
                    if (grpView.Controls[VIEW_CHECK_NAME + i] is CheckBox channel)
                    {
                        if (channel.Enabled)
                        {
                            channel.Checked = all.Checked;
                        }
                    }
                }
            }
        }

        private void chkAllOfMove_CheckedChanged(object s, EventArgs e)
        {
            if (s is CheckBox all)
            {
                for (int i = 1; i <= Pv.CHANNEL_COUNT; i++)
                {
                    if (grpMove.Controls[MOVE_CHECK_NAME + i] is CheckBox channel)
                    {
                        if (channel.Enabled)
                        {
                            channel.Checked = all.Checked; 
                        }
                    }
                }
            }
        }
    }
}
