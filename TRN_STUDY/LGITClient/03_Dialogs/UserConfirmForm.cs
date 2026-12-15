using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace LgitClient
{
    public partial class UserConfirmForm : Form
    {
        public class ItemValue
        {
            [DisplayName("NAME")]
            public string Name { get; set; }

            [DisplayName("VALUE")]
            public string Value { get; set; }
        }

        private LotInfo _info;

        private List<ItemValue> _data = new List<ItemValue>();
        private BindingSource _bindingSource = new BindingSource();

        public UserConfirmForm(LotInfo lotInfo, string nackReasonText, string button1Text, string button2Text)
        {
            InitializeComponent();

            TopMost = true;
            StartPosition = FormStartPosition.CenterScreen;

            _info = lotInfo;

            btnOk.Text = button1Text;
            btnCancel.Text = button2Text;

            // data grid view 설정.
            _bindingSource.DataSource = _data;
            dgv.DataSource = _bindingSource;

            dgv.Columns[0].ReadOnly = true;
            dgv.Columns[1].ReadOnly = true;

            dgv.Columns[0].Width = 300;
            dgv.Columns[1].Width = 300;

            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToOrderColumns = false;
            dgv.AllowUserToResizeRows = false;
            dgv.RowHeadersVisible = false;

            var jobName = _info.RecipeId;
            var jobFilePath = Pv.Get.GetJobFilePath(jobName);
            var recipeInfoList = Recipe.Load(jobFilePath);
            UpdateRcipeInfoList(recipeInfoList);

            txtLotId.Text = _info.LotId;
            txtProdId.Text = _info.ProductId;
            txtProcSeq.Text = _info.ProcessSeq.ToString();
            txtTq.Text = _info.TotalQty.ToString();
            txtPq.Text = _info.ProcessingQty.ToString();
            txtLotType.Text = _info.LotRunningType.ToString();
            txtRecipeId.Text = _info.RecipeId;
        }

        private void UpdateRcipeInfoList(Dictionary<string, string> infos)
        {
            if (infos == null)
            {
                var dlg = new MsgBox("ERROR", "레시피 정보가 없습니다.", "OK");
                dlg.ShowDialog();
                return;
            }

            _data.Clear();

            var converted = infos.Select(x => new ItemValue()
            {
                Name = x.Key,
                Value = x.Value,
            }).ToList();

            _data.AddRange(converted);

            _bindingSource.ResetBindings(false);
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
