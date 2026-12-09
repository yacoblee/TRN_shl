using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace TsmReference
{
    public class LIB
    {
        public static OpenFileDialog GetOpenFileDialog(string logDir)
        {
            if (!Directory.Exists(logDir))
            {
                Directory.CreateDirectory(logDir);
            }

            var dialog = new OpenFileDialog();
            if (!string.IsNullOrEmpty(logDir))
            {
                dialog.InitialDirectory = logDir;
            }

            dialog.CheckPathExists = true;
            dialog.ShowReadOnly = false;
            dialog.ReadOnlyChecked = true;
            dialog.CheckFileExists = false;
            dialog.Filter = "Log (*.Log)|*.Log";
            dialog.ValidateNames = false;

            return dialog;
        }

        public static FolderBrowserDialog GetFolderBrowserDialog()
        {
            return new FolderBrowserDialog
            {
                ShowNewFolderButton = true,
            };
        }
    }
}
