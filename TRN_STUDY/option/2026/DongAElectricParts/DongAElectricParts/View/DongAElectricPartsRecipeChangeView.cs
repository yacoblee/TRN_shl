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
    public partial class DongAElectricPartsRecipeChangeView : Form
    {
        private List<string> _recipeNames { get; set; }

        public string SelectedRecipeName { get; set; } = "";

        public CultureInfo CultureInfo { get; set; }

        public DongAElectricPartsRecipeChangeView(List<string> recipeNames)
        {
            InitializeComponent();

            LstRecipeNames.Items.Clear();
            if (recipeNames != null && recipeNames.Count > 0)
            {
                _recipeNames = recipeNames;
                LstRecipeNames.Items.AddRange(recipeNames.ToArray());
                LstRecipeNames.SelectedIndex = 0;
                LblRecipeName.Text = $"{Langs.RecipeName}:";
                LblSelectedRecipeName.Text = recipeNames[0];
                LblText.Text = Langs.WouldYouLikeToSwitchToThisRecipe;
            }
        }

        private void DongAElectricPartsRecipeChangeView_Load(object sender, EventArgs e)
        {
            if (CultureInfo != null)
            {
                Langs.Culture = CultureInfo;
                if (Langs.Culture.Equals(CultureInfo.GetCultureInfo("ko-KR")))
                {
                    LblRecipeName.Size = new Size(190, 50);
                    LblSelectedRecipeName.Location = new Point(208, 169);
                    LblSelectedRecipeName.Size = new Size(547, 50);
                }
                else
                {
                    LblRecipeName.Size = new Size(260, 50);
                    LblSelectedRecipeName.Location = new Point(278, 169);
                    LblSelectedRecipeName.Size = new Size(477, 50);
                }
            }
        }
        private void DongAElectricPartsRecipeChangeView_FormClosing(object sender, FormClosingEventArgs e)
        {
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (_recipeNames != null && _recipeNames.Count > 0)
            {
                SelectedRecipeName = LstRecipeNames.SelectedItem.ToString();
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        public void UpdateUiBtnOk(bool pcbExist, string text = "")
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => { UpdateUiBtnOk(pcbExist, text); }));
                return;
            }

            if (text != "") { BtnOk.Text = text; }
            else { BtnOk.Text = "OK"; }
            BtnOk.Enabled = pcbExist;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void LstRecipeNames_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (LstRecipeNames.SelectedItem != null)
            {
                string recipeName = LstRecipeNames.SelectedItem.ToString();
                LblSelectedRecipeName.Text = recipeName;
            }
        }

    }
}
