using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Runtime.InteropServices;
using NamkangControls;
using TsmReference;
using RTPM.Controls;
using Excel = Microsoft.Office.Interop.Excel;
using System.Reflection;
using RTPM._02_Pages._03_RtpmSensorDataView;

namespace RTPM.RunProfile
{
    public partial class ProfileDataView
    {
        public void SetSimulation(bool useSimulation)
        {
            uiBtnSaveProfileData.Visible = useSimulation;
            uiBtnShowTcSensorEditor.Visible = useSimulation;
        }

        public void SetZoneDisplay(bool useZoneDisplay)
        {
            if (useZoneDisplay == false)
            {
                dgvGraphOptions.Rows[2].Cells[0].Value = false;
                dgvGraphOptions.Rows[3].Cells[0].Value = false;
                dgvGraphOptions.Rows[4].Cells[0].Value = false;

                dgvGraphOptions.Rows[2].Visible = false;
                dgvGraphOptions.Rows[3].Visible = false;
                dgvGraphOptions.Rows[4].Visible = false;

                ReDrawZoneSerise();
            }
            else
            {
                dgvGraphOptions.Rows[2].Visible = true;
                dgvGraphOptions.Rows[3].Visible = true;
                dgvGraphOptions.Rows[4].Visible = true;
            }
        }

    }
}
