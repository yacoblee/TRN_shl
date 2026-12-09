using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Collections;
using System.IO;
using RPPM.Language;
using NamkangControls;
using System.Diagnostics;
using TsmReference;

namespace RPPM
{
    public partial class ProfilePage
    {
        public void RppmSerialPort_ErrorReceived(bool disconnected)
        {
            this?.Invoke(new Action(() =>
             {
                 NotifyPlcLinked(disconnected);
             }));
        }

        public void RppmSerialPort_DataReceived(int cycle, string s)
        {
            BeginInvoke(new ProcessTempData(ParseMessageForPlcPort), new object[] { cycle, s });
        }

        public void MmiSocket_DataReceived(string s)
        {
            BeginInvoke(new ProcessData(ParseMessageForMmiLinker), new object[] { s });
        }

        private void ParseMessageForPlcPort(int activeChannel, string message)
        {
            var hexData = message.Split( ',' );
            var channelInProgress = 0;

            if (hexData.Length != _main.SettingPage.SensorNo)
                return;

            for (int i = 0; i < _main.SettingPage.SensorNo; i++)
            {
                if (activeChannel.IsBitOn(i))
                {
                    channelInProgress = i;
                }
            }

            var decData = new int[hexData.Length];
            for (int i = 0; i < hexData.Length; i++)
            {
                decData[i] = hexData[i].HexToInt();
            }

            NotifyDensityAnalysisChannelChanged(activeChannel);

            NotifySensorDataReceived(activeChannel, hexData.Length, decData);

            RedrawSerise();

            AddMinMaxDataPointsAndInspectSpec(channelInProgress);

        }

        private void NotifySensorDataReceived(int channel, int dataLength, int[] decData)
        {
            // fixed first and second points.
            NotifySensorDataChanged(0, 10000);
            NotifySensorDataChanged(1, 10000);

            if (_isReceivedFromPLCAtFirstTime)
            {
                // init
                _isReceivedFromPLCAtFirstTime = false;
                for (int i = 0; i < dataLength; i++)
                {
                    NotifySensorDataChanged(i + 2, 10000);
                }
            }
            else
            {
                // update
                var sentMsg = new StringBuilder();

                for (int i = 0; i < dataLength; i++)
                {
                    sentMsg.Append(decData[i]);
                    sentMsg.Append(",");

                    if (channel.IsBitOn(i))
                    {
                        NotifySensorDataChanged(i + 2, decData[i]);
                    }
                }

                if (sentMsg.Length > 1)
                {
                    sentMsg.Remove(sentMsg.Length - 1, 1);
                }

                _main.SendSensorData(sentMsg.ToString());
            }

            NotifySensorDataChanged(dataLength + 2, 10000);
        }

        private void ParseMessageForMmiLinker(string message)
        {
            if (message.StartsWith(NSocketUtils.CONVEYOR_SPEED))
            {
                try
                {
                    NotifyConveyorSpeedChanged((float) Convert.ToDouble(message.Replace(NSocketUtils.CONVEYOR_SPEED, "")));
                }
                catch (Exception e)
                {
                    Console.WriteLine("Socket Data Error [" + message + "]" + e.ToString());
                }
            }
            else if (message.StartsWith(NSocketUtils.N2_PPM))
            {
                try
                {
                    _main.NitrogenDensity = message.Replace(NSocketUtils.N2_PPM, "").ToFloat();
                    uiN2DensityDisplay.Text = _main.NitrogenDensity.ToString();
                }
                catch (Exception e)
                {
                    Console.WriteLine("Socket Data Error [" + message + "]" + e.ToString());
                }
            }
            else if (message.StartsWith(NSocketUtils.CURRENT_PPM))
            {
                try
                {
                    string currentppm = message.Replace( NSocketUtils.CURRENT_PPM, "" );
                    uiFlowrateConsumptionDisplay.Text = currentppm;
                }
                catch (Exception e)
                {
                    Console.WriteLine("Socket Data Error [" + message + "]" + e.ToString());
                }
            }
            else if (message.StartsWith(NSocketUtils.TOTAL_PPM))
            {
                try
                {
                    string totalppm = message.Replace( NSocketUtils.TOTAL_PPM, "" );
                    // Delete unknown character and add unit.
                    totalppm = totalppm.Remove(totalppm.Length - 1, 1) + "kl";
                    uiTotalFlowrateConsumptionDisplay.Text = totalppm;
                }
                catch (Exception e)
                {
                    Console.WriteLine("Socket Data Error [" + message + "]" + e.ToString());
                }
            }
            else if (message.StartsWith(NSocketUtils.PCB_IN))
            {
                int index = 0;
                try
                {
                    index = (int) Convert.ToInt32(message.Substring(NSocketUtils.PCB_IN.Length)); // 0, 1, 2, 3 
                }
                catch (Exception e)
                {
                    Console.WriteLine("Socket Data Error [" + message + "]" + e.ToString());
                }
                NotifyPcbEntered(true, index + 1); // index + 1;
            }
            else if (message.StartsWith(NSocketUtils.PCB_OUT))
            {
                int index = 0;
                try
                {
                    index = (int) Convert.ToInt32(message.Substring(NSocketUtils.PCB_OUT.Length));
                }
                catch (Exception e)
                {
                    Console.WriteLine("Socket Data Error [" + message + "]" + e.ToString());
                }
            }
            else if (message.StartsWith(NSocketUtils.TEMP))
            {
                message = message.Substring(NSocketUtils.TEMP.Length);
                //Console.WriteLine(message + " :" + message.Length);
                if (message.Length % 4 == 0)
                {
                    int zoneCount = message.Length / 4;
                    _main.SettingPage.SetZoneSize(zoneCount);
                    int index = 0;
                    for (int i = 0; i < message.Length; i += 4)
                    {
                        int v = 0;
                        try
                        {
                            v = (int) Convert.ToInt32(message.Substring(i, 4), 16);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine("Socket Data Error [" + message + "]" + e.ToString());
                        }
                        _main.SettingPage.SetZoneValue(index, v);

                        index++;
                    }
                }
            }
            else if (message.StartsWith(NSocketUtils.JOB_NAME))
            {
                message = message.Substring(NSocketUtils.JOB_NAME.Length);
                //main.getRunProfiles().SetModel(message);
            }
            else if (message.StartsWith(NSocketUtils.SHOW_NAVIGATOR))
            {
                _main.ChangeMultiTaskWindow();
            }
            else if (message.StartsWith(NSocketUtils.SHOW_MAIN))
            {
                _main.ChangeMainWindow();
            }
            else if (message.StartsWith(NSocketUtils.SECS_GEM))
            {
                int v = 0;
                try
                {
                    v = (int) Convert.ToInt32(message.Substring(NSocketUtils.SECS_GEM.Length));
                }
                catch (Exception e)
                {
                    Console.WriteLine("Socket Data Error [" + message + "]" + e.ToString());
                }
                isSecsGemEnabled = v == 1;
            }
            else if (message.StartsWith(NSocketUtils.BARCODE))
            {
                message = message.Substring(NSocketUtils.BARCODE.Length);
                _main.ReadingBarcode = message;
            }
            else if (message.StartsWith(NSocketUtils.RPPM_CLOSE))
            {
                CloseCommandReceived?.Invoke(this);
            }
        }
    }
}
