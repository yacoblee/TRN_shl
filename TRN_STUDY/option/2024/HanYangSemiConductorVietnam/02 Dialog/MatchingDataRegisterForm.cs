using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;

namespace HanYangSemiConductorVietnam
{
    public partial class MatchingDataRegisterForm : Form
    {
        public class GridItem
        {
            [DisplayName("Used")]
            public bool Used { get; set; }

            [DisplayName("Matching Barcode")]
            public string Barcode { get; set; }

            [DisplayName("Matching Recipe")]
            public string Recipe { get; set; }
        }

        private List<GridItem> _displayData = new List<GridItem>();
        private BindingSource _bindingSource = new BindingSource();

        public MatchingDataRegisterForm(string[] jobList)
        {
            InitializeComponent();

            cmbMatchingRecipe.Items.AddRange(jobList);

            #region DataGridView
            for (int i = 0; i < SV.Get.MatchingData?.Count; i++) {
                var data = SV.Get.MatchingData.ElementAt(i);
                _displayData.Add(new GridItem() {
                    Barcode = data.Key,
                    Recipe = data.Value,
                });
            }
            _bindingSource.DataSource = _displayData;
            dgv.DataSource = _bindingSource;

            dgv.Columns[0].ReadOnly = false;
            dgv.Columns[1].ReadOnly = true;
            dgv.Columns[2].ReadOnly = true;

            dgv.Columns[0].Width = 50;
            dgv.Columns[1].Width = 200;
            dgv.Columns[2].Width = 500;

            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToOrderColumns = true;
            dgv.AllowUserToResizeColumns = true;
            dgv.RowHeadersVisible = false;

            _bindingSource.ResetBindings(false);
            #endregion
        }

        protected override void OnShown(EventArgs e)
        {
            Text = Langs.matching_data_register_dialog;

            LblMatchingBarcode.Text = Langs.matching_barcode;
            LblMatchingRecipe.Text = Langs.matching_recipe;

            btnAdd.Text = TsmLangs.Add;
            BtnSelectAll.Text = TsmLangs.SelectAll;
            BtnDeselectAll.Text = TsmLangs.Deselect_All;
            btnDelete.Text = TsmLangs.Delete;

            btnAccept1.Text = TsmLangs.OK;
            btnCancel1.Text = TsmLangs.Cancel;

            base.OnShown(e);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtMatchingBarcode.Text.IsNullOrEmpty()) {
                MsgBox2.ShowDialog(this, "ERROR", Langs.msg2, TsmLangs.OK);
                Logs.Get.HanYangSC.Info(Langs.msg2);
                return;
            }
            if (cmbMatchingRecipe.SelectedItem?.ToString()?.IsNullOrEmpty() ?? true) {
                MsgBox2.ShowDialog(this, "ERROR", Langs.msg1, TsmLangs.OK);
                Logs.Get.HanYangSC.Info(Langs.msg1);
                return;
            }
            if (_displayData.Select(x => x.Barcode).Contains(txtMatchingBarcode.Text)) {
                MsgBox2.ShowDialog(this, "ERROR", Langs.msg3, TsmLangs.OK);
                Logs.Get.HanYangSC.Info(Langs.msg3);
                return;
            }

            _displayData.Add(new GridItem() {
                Used = false,
                Barcode = txtMatchingBarcode.Text,
                Recipe = cmbMatchingRecipe.SelectedItem.ToString(),
            });
            _bindingSource.ResetBindings(false);
            Logs.Get.HanYangSC.Info($"Matching barcode added : {txtMatchingBarcode.Text} : {cmbMatchingRecipe.SelectedItem}");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var checkedList = _displayData.Where(x => x.Used)?.ToList();

            for (int i = 0; i < checkedList?.Count; i++) {
                var key = checkedList[i].Barcode;
                if (SV.Get.MatchingData.ContainsKey(key)) {
                    SV.Get.MatchingData.TryRemove(key);
                }
                _displayData.Remove(checkedList[i]);
                Logs.Get.HanYangSC.Info($"Matching barcode deleted : {checkedList[i].Barcode} : {checkedList[i].Recipe}");
            }
            _bindingSource.ResetBindings(false);
        }

        private void btnAccept1_Click(object sender, EventArgs e)
        {
            var result = MsgBox2.ShowDialog(this, "TSM", TsmLangs.ApplyThisSettings, TsmLangs.Yes, TsmLangs.No);
            if (result == TsmLangs.No) {
                return;
            }

            SV.Get.MatchingData = _displayData.ToDictionary(x => x.Barcode, x => x.Recipe);
            SV.Set();
            Logs.Get.HanYangSC.Info($"Matching data saved : {SV.Get.MatchingData.ToJson()}");

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
