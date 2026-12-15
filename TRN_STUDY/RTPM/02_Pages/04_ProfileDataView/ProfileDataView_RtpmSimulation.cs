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
using Microsoft.Office.Interop.Excel;

namespace RTPM.RunProfile
{
    public partial class ProfileDataView
    {
        private void uiBtnSaveProfileData_Click(object sender, EventArgs e)
        {
            SaveRtpmSimulationData();
        }

        private void SaveRtpmSimulationData()
        {
            // Get Reflow Setting data.
            var reflowSvName = "";
            var reflowSvData = "";
            for (int i = 0; i < _reflowZoneSvs.Count; i++)
            {
                reflowSvName += $"SV {i + 1:00},";
                reflowSvData += $"{_reflowZoneSvs[i]},";
            }

            // Get Reflow Present data.
            var reflowPvName = "";
            var reflowPvData = "";
            for (int i = 0; i < _reflowZonePvs.Count; i++)
            {
                reflowPvName += $"PV {i + 1:00},";
                reflowPvData += $"{_reflowZonePvs[i]},";
            }

            // Get RTPM sensor data.
            var rtpmSensorName = "";
            var rtpmSensorData = "";

            for (int i = 0; i < _temperatures_rtpmSensors.Count; i++)
            {
                rtpmSensorName += $"Sensor {i + 1:00},";
                rtpmSensorData += $"{_temperatures_rtpmSensors[i]},";
            }

            // Get profile TC data format.
            var profileData = new StringBuilder();
            var name1 = "";
            var name2 = "";

            for (int ch = 0; ch < _ProfileTcData.Length; ch++)
            {
                if (_ProfileTcData[ch] != null)
                {
                    name1 += $"CH{ch + 1:00},";
                    name2 += $"TC{ch + 1:00},";
                }
            }
            
            profileData.AppendLine(name1 + name2);

            var profileChData = _main.Recipe.GetProfileChDataAll();

            //2026-02-03 14:13 System.NullReferenceException 발생 수정
            if (_ProfileTcData[0] != null)
            {
                for (int i = 0; i < _ProfileTcData[0].Count; i++)
                {
                    var data1 = "";
                    var data2 = "";
                    for (int ch = 0; ch < _ProfileTcData.Length; ch++)
                    {
                        if (_ProfileTcData[ch] != null)
                        {
                            data1 += $"{Math.Round(profileChData[ch][i], 2)},";
                            data2 += $"{Math.Round(_ProfileTcData[ch][i], 2)},";
                        }
                    }
                    profileData.AppendLine(data1 + data2);
                }
            }

            var writeData = new StringBuilder();
            writeData.AppendLine(reflowSvName);
            writeData.AppendLine(reflowSvData);
            writeData.AppendLine();
            writeData.AppendLine(reflowPvName);
            writeData.AppendLine(reflowPvData);
            writeData.AppendLine();
            writeData.AppendLine(rtpmSensorName);
            writeData.AppendLine(rtpmSensorData);
            writeData.AppendLine();
            writeData.AppendLine(profileData.ToString());

            var now = DateTime.Now;
            TFile.AppendLine(Encoding.UTF8, $@"RtpmSimulation\RtpmSimulation_{DateTime.Now:yyMMdd_HHmmss}.csv", writeData.ToString());
        }
    }
}
