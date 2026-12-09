using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TSM_Reflow.Controls;
using TsmReference;

namespace TSM_Reflow.Environment
{
    public partial class AdvancedForm
    {
        void HO_HideTab( bool hide )
        {
            if( hide )
            {
                if( tabControl.Controls.Contains( tabHoMonitor ) )
                {
                    SuspendLayout();
                    tabControl.Controls.Remove( tabHoMonitor );
                    ResumeLayout();
                }
            }
            else
            {
                if( !tabControl.Controls.Contains( tabHoMonitor ) )
                {
                    SuspendLayout();
                    tabControl.Controls.Add( tabHoMonitor );
                    ResumeLayout();
                }
            }
        }

        void HO_SetLanguage()
        {
            tabHoMonitor.Text = Langs.HOMonitor;
            HO_lblOption.Text = Langs.HOMonitorOption;
            HO_chkHideUI.Text = Langs.RPMS_chkHideUI;
        }

        void HO_UpdateUI()
        {
            HO_chkHideUI.Checked = !PREF2.Get.HO_IsVisible;
        }

        void HO_ApplySettings()
        {
            PREF2.Get.HO_IsVisible = !HO_chkHideUI.Checked;
            PREF2.Set();
        }
    }
}
