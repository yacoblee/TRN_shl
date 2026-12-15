using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NamkangControls;
using System.Collections;
using TsmReference;
using Microsoft.WindowsAPICodePack.Dialogs;

namespace RTPM.Recipe
{
    public partial class RecipeSettingView
    {

        private void uiBtnChangeImage_Click(object sender, EventArgs e)
        {
            LoadImage();
        }

        private void LoadImage()
        {
            // 불러오려는 파일을 물어본다.
            var dlg = new CommonOpenFileDialog();
            dlg.InitialDirectory = ".";
            dlg.IsFolderPicker = false;
            dlg.Filters.Add(new CommonFileDialogFilter("Image Files", "*.jpg; *.png; *.bmp; *.gif; *.tiff; *.tif;*.ico;*.wmf"));
            if (dlg.ShowDialog() == CommonFileDialogResult.Ok)
            {
                var imageFilePath = dlg.FileName;
                // 불러오려는 파일을 선택하면 PictureBox에 파일을 불러온다.
                LoadImageFile(imageFilePath);
            }
        }

        private void InitImage()
        {
            if (PREF.Get().ImageFilePath.IsNullOrEmpty() || !PREF.Get().ImageFilePath.FileExists())
            {
                this.uiPbxReferencePicture.Image = Properties.Resources.recipe;
            }
            else
            {
                LoadImageFile(PREF.Get().ImageFilePath);
            }
        }

        private void LoadImageFile(string imageFilePath)
        {
            PREF.Get().ImageFilePath = imageFilePath;
            PREF.Set();

            uiPbxReferencePicture.Load(imageFilePath);
        }

    }
}
