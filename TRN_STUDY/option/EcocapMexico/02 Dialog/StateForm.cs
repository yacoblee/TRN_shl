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

namespace EcocabMexico
{
    public partial class StateForm : Form
    {
        public StateForm()
        {
            InitializeComponent();

            UpdateUI();
            UpdateScannerState(false);
            UpdateBarcode("");
            UpdatePass(false);
            UpdateRecipe("");
        }

        public void UpdateUI()
        {
            if (SV.Get.IsAutoPcbControlEnabled)
            {
                lblAutoPcb.Text = $"[AUTO PCB] ON";
                lblAutoPcb.ForeColor = Color.White;
                lblAutoPcb.BackColor = Color.DarkGreen;
            }
            else
            {
                lblAutoPcb.Text = $"[AUTO PCB] OFF";
                lblAutoPcb.ForeColor = Color.White;
                lblAutoPcb.BackColor = Color.DarkRed;
            }
            if (SV.Get.IsAutoRecipeChangeEnabled)
            {
                lblAutoRecipe.Text = $"[AUTO RECIPE] ON";
                lblAutoRecipe.ForeColor = Color.White;
                lblAutoRecipe.BackColor = Color.DarkGreen;
            }
            else
            {
                lblAutoRecipe.Text = $"[AUTO RECIPE] OFF";
                lblAutoRecipe.ForeColor = Color.White;
                lblAutoRecipe.BackColor = Color.DarkRed;
            }
        }

        public void UpdateScannerState(bool isConnected)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateScannerState(isConnected)));
                return;
            }

            if (isConnected)
            {
                lblScanner.Text = $"[SCANNER] ON";
                lblScanner.ForeColor = Color.White;
                lblScanner.BackColor = Color.DarkGreen;
            }
            else
            {
                lblScanner.Text = $"[SCANNER] OFF";
                lblScanner.ForeColor = Color.White;
                lblScanner.BackColor = Color.DarkRed;
            }
        }

        public void UpdateBarcode(string barcode)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateBarcode(barcode)));
                return;
            }

            lblBarcode.Text = $"[BARCODE] {barcode}";
        }

        public void UpdatePass(bool isPcbPass)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdatePass(isPcbPass)));
                return;
            }

            if (isPcbPass)
            {
                lblPass.Text = $"[PCB PASS] OK";
                lblPass.ForeColor = Color.White;
                lblPass.BackColor = Color.DarkGreen;
            }
            else
            {
                lblPass.Text = $"[PCB PASS] NG";
                lblPass.ForeColor = Color.White;
                lblPass.BackColor = Color.DarkRed;
            }
        }

        public void UpdateRecipe(string recipe)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateRecipe(recipe)));
                return;
            }

            lblRecipe.Text = $"[RECIPE] {recipe?.GetFileName()}";
        }
    }
}
