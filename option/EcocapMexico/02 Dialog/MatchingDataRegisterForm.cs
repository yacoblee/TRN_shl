using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;

namespace EcocabMexico._02_Dialog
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
        private CheckBox[] chkbarcodeDigits = new CheckBox[18];

        public MatchingDataRegisterForm(string[] jobList)
        {
            InitializeComponent();

            for (int i = 0; i < chkbarcodeDigits.Length; i++)
            {
                chkbarcodeDigits[i] = new CheckBox()
                {
                    Dock = DockStyle.Fill,
                    Text = $"{i + 1}",
                    Font = new Font("맑은 고딕", 12, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Appearance = Appearance.Button,
                    Checked = SV.Get.BarcodeDigits[i],
                    ForeColor = SV.Get.BarcodeDigits[i] ? Color.White : Color.Black,
                    BackColor = SV.Get.BarcodeDigits[i] ? Color.DarkRed : SystemColors.Control,
                    Margin = new Padding(0),
                };
                chkbarcodeDigits[i].CheckedChanged += MatchingDataRegisterForm_CheckedChanged;
                tlpBarcodeDigit.Controls.Add(chkbarcodeDigits[i], i, 0);
            }

            cmbMatchingRecipe.Items.AddRange(jobList);

            for (int i = 0; i < SV.Get.MatchingData?.Count; i++)
            {
                var data = SV.Get.MatchingData.ElementAt(i);
                _displayData.Add(new GridItem()
                {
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
            dgv.Columns[2].Width = dgv.Width - 250;

            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToOrderColumns = true;
            dgv.AllowUserToResizeColumns = true;
            dgv.RowHeadersVisible = false;

            _bindingSource.ResetBindings(false);
        }

        private void MatchingDataRegisterForm_CheckedChanged(object sender, EventArgs e)
        {
            var chk = (CheckBox) sender;
            if (chk.Checked)
            {
                chk.ForeColor = Color.White;
                chk.BackColor = Color.DarkRed;
            }
            else
            {
                chk.ForeColor = Color.Black;
                chk.BackColor = SystemColors.Control;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtMatchingBarcode.Text.IsNullOrEmpty())
            {
                ShowErrorDialog(Langs.msg6);
                return;
            }
            if (cmbMatchingRecipe.SelectedItem.ToString().IsNullOrEmpty())
            {
                ShowErrorDialog(Langs.msg5);
                return;
            }
            if (_displayData.Select(x => x.Barcode).Contains(txtMatchingBarcode.Text))
            {
                ShowErrorDialog(Langs.msg7);
                return;
            }
            _displayData.Add(new GridItem()
            {
                Used = false,
                Barcode = txtMatchingBarcode.Text,
                Recipe = cmbMatchingRecipe.SelectedItem.ToString(),
            });
            _bindingSource.ResetBindings(false);
        }
        private void ShowErrorDialog(string msg)
        {
            var dlg = new MsgBox2("ERROR", msg, TsmLangs.OK);
            dlg.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var checkedList = _displayData.Where(x => x.Used)?.ToList();

            for (int i = 0; i < checkedList?.Count; i++)
            {
                var key = checkedList[i].Barcode;
                if (SV.Get.MatchingData.ContainsKey(key))
                {
                    SV.Get.MatchingData.TryRemove(key);
                }
                _displayData.Remove(checkedList[i]);
            }
            _bindingSource.ResetBindings(false);
        }

        private void btnAccept1_Click(object sender, EventArgs e)
        {
            var dlg = new MsgBox2("TSM", TsmLangs.ApplyThisSettings, TsmLangs.Yes, TsmLangs.No);
            var result = dlg.ShowDialog2(this);
            if (result == TsmLangs.No)
            {
                return;
            }

            SV.Get.BarcodeDigits = chkbarcodeDigits.Select(x => x.Checked).ToArray();
            SV.Get.MatchingData = _displayData.ToDictionary(x => x.Barcode, x => x.Recipe);
            SV.Set();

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
