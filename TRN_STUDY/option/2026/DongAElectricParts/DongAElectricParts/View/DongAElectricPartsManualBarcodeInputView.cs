using DongAElectricParts.Config;
using DongAElectricParts.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DongAElectricParts.View
{
    public partial class DongAElectricPartsManualBarcodeInputView : Form
    {
        public event EventHandler<string> ManualBarcodeEntered;

        public CultureInfo CultureInfo { get; set; }

        public DongAElectricPartsManualBarcodeInputView()
        {
            InitializeComponent();
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            string trimString = TxtBarcode.Text.Trim();
            if (trimString == null || trimString == "") { return; }
            // 0글자 입력시 return
            if (TxtBarcode.Text.Length < 1) { return; }
            // 공백으로 시작시 return
            if (TxtBarcode.Text[0] == ' ' || TxtBarcode.Text[0] == '　') { return; }
            // 모델 코드 길이보단 길어야함
            if (TxtBarcode.Text.Length < DongAElectricPartsConfig.Get.ModelStringLength) { return; }

            if (CultureInfo != null) { Langs.Culture = CultureInfo; }
            if (MessageBox.Show(Langs.WouldYouLikeToEnterThisBarcodeManually, "Info", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                OnManualBarcodeEntered(TxtBarcode.Text);
                Close();
            }
        }

        private void OnManualBarcodeEntered(string barcode)
        {
            ManualBarcodeEntered?.Invoke(this, barcode);
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
