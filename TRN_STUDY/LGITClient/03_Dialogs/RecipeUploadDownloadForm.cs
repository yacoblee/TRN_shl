using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Xml.Linq;
using TsmReference;

namespace LgitClient
{
    public partial class RecipeUploadDownloadForm : Form
    {
        public class RecipeShowItem
        {
            [DisplayName("사용")]
            public bool Used { get; set; } = true;

            [DisplayName("이름")]
            public string Name { get; set; }

            [DisplayName("값")]
            public string Value { get; set; }
        }

        private IMain _iMain;
        private bool _isDownload;
        private List<RecipeShowItem> _data = new List<RecipeShowItem>();
        private BindingSource _bindingSource = new BindingSource();

        public Dictionary<string, string> SelectedRecipeItems = new Dictionary<string, string>();
        public string SelectedRecipeId { get; set; }

        public RecipeUploadDownloadForm(IMain iMain, bool isDownload)
        {
            InitializeComponent();
            TopMost = true;
            StartPosition = FormStartPosition.CenterScreen;

            Text = "Recipe Upload/Download Lost Setting";
            ControlBox = false;
            ShowIcon = false;

            _iMain = iMain;
            _isDownload = isDownload;

            if (_isDownload)
            {
                btnOk.Text = "다운로드 요청";
                btnCancel.Text = "적용";
                btnClose.Text = "닫기";
                btnClose.Visible = true;
            }
            else
            {
                btnOk.Text = "확인";
                btnCancel.Text = "취소";
                btnClose.Visible = false;
            }

            _bindingSource.DataSource = _data;

            dgv.DataSource = _bindingSource;

            dgv.Columns[0].ReadOnly = _isDownload;
            dgv.Columns[1].ReadOnly = true;
            dgv.Columns[2].ReadOnly = true;

            dgv.Columns[0].Width = 50;
            dgv.Columns[1].Width = 200;
            dgv.Columns[2].Width = 300;

            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToOrderColumns = false;
            dgv.AllowUserToResizeRows = false;
            dgv.RowHeadersVisible = false;

        }


        private void cmbRecipeID_SelectedIndexChanged(object sender, EventArgs e)
        {
            var jobName = cbbRecipeID.SelectedItem.ToString();
            var jobFilePath = Pv.Get.GetJobFilePath(jobName);
            var recipeInfoList = Recipe.Load(jobFilePath);
            UpdateRcipeInfoList(jobName, recipeInfoList);
        }

        private void cmbRecipeID_DropDown(object sender, EventArgs e)
        {
            var jobList = Pv.Get.GetJobNameList();

            cbbRecipeID.Items.Clear();
            cbbRecipeID.Items.AddRange(jobList);
        }

        private void UpdateRcipeInfoList(string ppid, Dictionary<string, string> infos)
        {
            _data.Clear();

            var converted = infos.Select(x => new RecipeShowItem()
            {
                Used = UploadRecipeParameterListSv.Get.UploadParameterList.TryGet(ppid)?.ContainsKey(x.Key) ?? true,
                Name = x.Key,
                Value = x.Value,
            }).ToList();

            _data.AddRange(converted);

            _bindingSource.ResetBindings(false);
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (_isDownload)
            {
                if (cbbRecipeID.SelectedItem == null)
                {
                    new MsgBox("ERROR", "Recipe ID가 선택되지 않았습니다.", "OK").ShowDialog();
                    return;
                }
                SelectedRecipeId = cbbRecipeID.SelectedItem.ToString();
                DialogResult = DialogResult.Yes;
            }
            else
            {
                var result = MessageBox.Show("설정을 완료하시겠습니까?", "TSM", MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                    return;
                if (cbbRecipeID.SelectedItem == null)
                {
                    new MsgBox("ERROR", "Recipe ID가 선택되지 않았습니다.", "OK").ShowDialog();
                    return;
                }
                SelectedRecipeId = cbbRecipeID.SelectedItem.ToString();
                SelectedRecipeItems = _data.Where(x => x.Used).ToDictionary(x => x.Name, x => x.Value);

                DialogResult = DialogResult.OK;
            }
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (_isDownload)
            {
                if (cbbRecipeID.SelectedItem == null)
                {
                    new MsgBox("ERROR", "Recipe ID가 선택되지 않았습니다.", "OK").ShowDialog();
                    return;
                }
                var dlg = new MsgBox("Host Recipe 적용 Confirm !!!", "Host Recipe Parameter Value를 적용하시겠습니까?", "예", "아니요");
                var res = dlg.ShowDialog();
                if (res == MsgBoxResult.B1)
                {
                    SelectedRecipeId = cbbRecipeID.SelectedItem.ToString();
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    return;
                }
            }
            else
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            _data?.ForEach(x => x.Used = true);
            _bindingSource?.ResetBindings(false);
        }

        private void btnDeselectAll_Click(object sender, EventArgs e)
        {
            _data?.ForEach(x => x.Used = false);
            _bindingSource?.ResetBindings(false);
        }

    }
}
