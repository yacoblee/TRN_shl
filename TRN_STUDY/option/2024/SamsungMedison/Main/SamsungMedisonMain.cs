using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;

using static System.Net.Mime.MediaTypeNames;

namespace SamsungMedison
{
    public class SamsungMedisonMain
    {
        private ToolStripMenuItem MenuMain;
        private IRF _rf;

        public SamsungMedisonMain(IRF rf)
        {
            _rf = rf;

            InitMenuMain();
        }

        public void Dispose()
        {
            DisposeMenuMain();
        }

        public void SetMenuEnabled(bool enabled)
        {
            if(MenuMain != null) MenuMain.Enabled = enabled;
        }

        private void InitMenuMain()
        {
            DisposeMenuMain();

            if (MenuMain == null)
            {
                MenuMain = new ToolStripMenuItem("[Samsung Medison]");
                MenuMain.Click += MenuMain_Click;
                
                _rf.AddMenu(MenuMain); 
            }
        }

        private void DisposeMenuMain()
        {
            if (MenuMain != null)
            {
                _rf.RemoveMenu(MenuMain);
                
                MenuMain.Click -= MenuMain_Click;
                MenuMain.Dispose();
                MenuMain = null;
            }
        }

        private void MenuMain_Click(object sender, EventArgs e)
        {
            var dlg = new SettingDialog();
            dlg.ShowDialog(_rf.MainForm);
            dlg.Dispose();
        }

    }
}
