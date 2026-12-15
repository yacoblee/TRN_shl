using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using System.IO;
using NamkangControls;
using TsmReference;

namespace RTPM.HWStatus
{
    public partial class TcSensorDataView
    {
        private void MmiLinker_DataReceived(string message)
        {
            //Main.//rtpmLog.Info( $"[RTPM <- MMI] {message}" );

            if (message.StartsWith(NSocketUtils.CONVEYOR_SPEED_PLC))
            {
                MmiLinker_ParseData_CvsPlc(message);
            }
            else if (message.StartsWith(NSocketUtils.REAR_CONVEYOR_SPEED_PLC))
            {
                MmiLinker_ParseData_RearCvsPlc(message);
            }
            else if (message.StartsWith(NSocketUtils.REAR_CONVEYOR_SPEED))
            {
                MmiLinker_ParseData_RearCvs(message);
            }
            else if (message.StartsWith(NSocketUtils.CONVEYOR_SPEED))
            {
                MmiLinker_ParseData_Cvs(message);
            }
            else if (message.StartsWith(NSocketUtils.N2_PPM))
            {
                MmiLinker_ParseData_Air(message);
            }
            else if (message.StartsWith(NSocketUtils.PCB_IN))
            {
                MmiLinker_ParseData_PcbIn(message);
            }
            else if (message.StartsWith(NSocketUtils.PCB_OUT))
            {
                MmiLinker_ParseData_PcbOut(message);
            }
            else if (message.StartsWith(NSocketUtils.SV_TEMP))
            {
                MmiLinker_ParseData_TmpSv(message);
            }
            else if (message.StartsWith(NSocketUtils.TEMP))
            {
                MmiLinker_ParseData_TmpPv(message);
            }
            else if (message.StartsWith(NSocketUtils.TEMP_BOTTOM))
            {
                MmiLinker_ParseData_TmpBot(message);
            }
            else if (message.StartsWith(NSocketUtils.JOB_NAME))
            {
                MmiLinker_ParseData_JobName(message);
            }
            else if (message.StartsWith(NSocketUtils.SHOW_NAVIGATOR))
            {
                MmiLinker_ParseData_ShowNavigator();
            }
            else if (message.StartsWith(NSocketUtils.SHOW_MAIN))
            {
                MmiLinker_ParseData_ShowMain();
            }
            else if (message.StartsWith(NSocketUtils.SECS_GEM))
            {
                MmiLinker_ParseData_SecsGem(message);
            }
            else if (message.StartsWith(NSocketUtils.BARCODE))
            {
                MmiLinker_ParseData_Barcode(message);
            }
            else if (message.StartsWith(NSocketUtils.RTPM_CLOSE))
            {
                MmiLinker_ParseData_RtpmClose();
            }
            //else if (message.StartsWith(NSocketUtils.REFLOW_READY)) {
            //    MmiLinker_ParseData_MmiReady(message);
            //}
        }

        private void MmiLinker_ParseData_RtpmClose()
        {
            CloseCommandReceived?.Invoke(this);
        }

        private void MmiLinker_ParseData_SecsGem(string message)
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
            SecsGemEnabled = v == 1;
        }

        private void MmiLinker_ParseData_ShowMain()
        {
            _main.ShowMain();
        }

        private void MmiLinker_ParseData_ShowNavigator()
        {
            _main.ShowNavigator();
        }

        private void MmiLinker_ParseData_PcbOut(string message)
        {
            if (!_main.UiSettingPage.ExtraSensorPlcEnabeld)
            {
                int index = 0;
                try
                {
                    index = Convert.ToInt32(message.Substring(NSocketUtils.PCB_OUT.Length));
                }
                catch (Exception ex)
                {
                    Debugs.Get.RTPM.Error(ex);
                }

                NotifyPcbTrackOut(true); // index + 1;

                if (_main.GetOtherMain() != null)
                {
                    _main.GetOtherMain().UiTcSensorDataView.NotifyPcbTrackOut(true);
                }
            }
            else
            {
                var v = message.Substring(NSocketUtils.PCB_OUT.Length);
                var varray = v.Split(new String[] { "_" }, StringSplitOptions.None);
                var value = Convert.ToInt32(varray[0]);
                var index = Convert.ToInt32(varray[1]);

                if (_main.UiSettingPage.GetPcbSensorNumber() == index && _pcbOutCount_Front != -1 && _pcbInCount_Front <= value)
                {
                    NotifyPcbTrackOut(value != _pcbOutCount_Front); // index + 1;
                }

                if (_main.GetOtherMain() != null)
                {
                    if (_main.UiSettingPage.GetPcbSensorNumber() == index && _pcbOutCount_Rear != -1 && _pcbInCount_Rear <= value)
                    {
                        _main.GetOtherMain().UiTcSensorDataView.NotifyPcbTrackOut(value != _pcbOutCount_Rear);
                    }
                }

                if (_main.UiSettingPage.GetPcbSensorNumber() == index)
                {
                    _pcbOutCount_Front = value;
                }
                else
                {
                    _pcbOutCount_Rear = value;
                }
            }
        }

        private void MmiLinker_ParseData_PcbIn(string message)
        {
            if (!_main.UiSettingPage.ExtraSensorPlcEnabeld)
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
                if (_main.GetOtherMain() != null)
                {
                    _main.GetOtherMain().UiTcSensorDataView.NotifyPcbEntered(true, index + 1);
                }
            }
            else
            {
                string v = message.Substring(NSocketUtils.PCB_IN.Length);
                string[] varray = v.Split(new String[] { "_" }, StringSplitOptions.None);
                int value = (int)Convert.ToInt32(varray[0]);
                int index = (int)Convert.ToInt32(varray[1]);

                if ((_main.UiSettingPage.GetPcbSensorNumber() == index && _pcbInCount_Front != -1 &&
                     _pcbInCount_Front != value && _pcbInCount_Front < value))
                {
                    NotifyPcbEntered(true, index);
                }

                if (_main.GetOtherMain() != null)
                {
                    if (_main.GetOtherMain().UiSettingPage.GetPcbSensorNumber() == index && _pcbInCount_Rear != -1 &&
                      _pcbInCount_Rear != value && _pcbInCount_Rear < value)
                    {
                        _main.GetOtherMain().UiTcSensorDataView.NotifyPcbEntered(true, index);
                    }
                }
                if (_main.UiSettingPage.GetPcbSensorNumber() == index)
                {
                    _pcbInCount_Front = value;
                }
                else
                {
                    _pcbInCount_Rear = value;
                }
            }
        }

        private void MmiLinker_ParseData_Air(string message)
        {
            try
            {
                var N2ValueString = message.Replace( NSocketUtils.N2_PPM, "" );

                _main.NitrogenDensity = (int) Convert.ToInt32(N2ValueString);

                if (_main.GetOtherMain() != null)
                {
                    _main.GetOtherMain().NitrogenDensity = _main.NitrogenDensity;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Socket Data Error [" + message + "]" + e.ToString());
            }
        }

        private void MmiLinker_ParseData_Cvs(string message)
        {
            try
            {
                if (!_main.UiSettingPage.ExtraSensorPlcEnabeld)
                {
                    SetConveyorSpeed((float) Convert.ToDouble(message.Replace(NSocketUtils.CONVEYOR_SPEED, "")));
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Socket Data Error [" + message + "]" + e.ToString());
            }
        }

        private void MmiLinker_ParseData_RearCvs(string message)
        {
            if (_main.GetOtherMain() != null)
            {
                try
                {
                    if (!_main.UiSettingPage.ExtraSensorPlcEnabeld)
                    {
                        _main.GetOtherMain().UiTcSensorDataView.SetConveyorSpeed((float) Convert.ToDouble(message.Replace(NSocketUtils.REAR_CONVEYOR_SPEED, "")));
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("Socket Data Error [" + message + "]" + e.ToString());
                }
            }
        }

        private void MmiLinker_ParseData_RearCvsPlc(string message)
        {
            if (_main.GetOtherMain() != null)
            {
                try
                {
                    if (_main.UiSettingPage.ExtraSensorPlcEnabeld)
                    {
                        _main.GetOtherMain().UiTcSensorDataView.SetConveyorSpeed((float) Convert.ToDouble(message.Replace(NSocketUtils.REAR_CONVEYOR_SPEED_PLC, "")));
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("Socket Data Error [" + message + "]" + e.ToString());
                }
            }
        }

        private void MmiLinker_ParseData_CvsPlc(string message)
        {
            try
            {
                if (_main.UiSettingPage.ExtraSensorPlcEnabeld)
                {
                    SetConveyorSpeed((float) Convert.ToDouble(message.Replace(NSocketUtils.CONVEYOR_SPEED_PLC, "")));
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Socket Data Error [" + message + "]" + e.ToString());
            }
        }

        private void MmiLinker_ParseData_Barcode(string message)
        {
            message = message.Substring(NSocketUtils.BARCODE.Length);
            _main.SetCurrentBarcode(message);
        }

        private void MmiLinker_ParseData_JobName(string message)
        {
            try
            {
                message = message.Substring(NSocketUtils.JOB_NAME.Length);

                if (_main.GetOtherMain() != null)
                {
                    _main.UiProfileDataView.SyncMMIFromJobName(message + "_F");
                    _main.GetOtherMain().UiProfileDataView.SyncMMIFromJobName(message + "_R");
                }
                else
                {
                    _main.UiProfileDataView.SyncMMIFromJobName(message);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Socket Data Error [" + message + "]" + e.ToString());
            }
        }

        private void MmiLinker_ParseData_TmpBot(string message)
        {
            message = message.Substring(NSocketUtils.TEMP_BOTTOM.Length);
            //Console.WriteLine("check message : " + message);
            if (message.Length % 4 == 0)
            {
                int index = 0;
                //string zoneDatas = "";
                for (int i = 0; i < message.Length; i += 4)
                {
                    //if (main.getSetting().UseMMIZoneTemp()) {
                    //  zoneDatas += (string.IsNullOrEmpty(zoneDatas) ? "" : ",") + message.Substring(i, 4);
                    //}
                    int v = 0;
                    try
                    {
                        v = (int) Convert.ToInt32(message.Substring(i, 4), 16);
                        //Console.WriteLine("bottom Value : " + v);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Socket Data Error [" + message + "]" + e.ToString());
                    }
                    _main.UiSettingPage.SetBotZoneValue(index, v);
                    index++;

                    //if (main.getSetting().UseMMIZoneTemp() && !string.IsNullOrEmpty(zoneDatas)) {
                    //  GetData(2, zoneDatas);
                    //}
                }
            }
        }

        private void MmiLinker_ParseData_TmpPv(string message)
        {
            if (!message.StartsWith(NSocketUtils.TEMP))
                return;

            message = message.Substring(NSocketUtils.TEMP.Length);

            if (message.Length % 4 == 0)
            {
                int zoneCount = message.Length / 4;

                _main.UiSettingPage.SetZoneNumber(zoneCount);
                if (_main.GetOtherMain() != null)
                {
                    _main.GetOtherMain().UiSettingPage.SetZoneNumber(zoneCount);
                }
                int index = 0;
                string zoneDatas = "";

                for (int i = 0; i < message.Length; i += 4)
                {
                    if (_main.UiSettingPage._Is1stZoneEnabled)
                    {
                        zoneDatas += (string.IsNullOrEmpty(zoneDatas) ? "" : ",") + message.Substring(i, 4);
                    }
                    int v = 0;
                    try
                    {
                        v = (int) Convert.ToInt32(message.Substring(i, 4), 16);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Socket Data Error [" + message + "]" + e.ToString());
                    }

                    if (index < _main.UiSettingPage.SensorNumber)
                    {
                        _main.UiSettingPage.SetZoneValue(index, v);
                        if (_main.GetOtherMain() != null)
                        {
                            _main.GetOtherMain().UiSettingPage.SetZoneValue(index, v);
                        }
                        index++;
                    }
                }
                if (_main.UiSettingPage._Is1stZoneEnabled && !string.IsNullOrEmpty(zoneDatas))
                {
                    string firstTemp = _main.UiSettingPage.Get1stZoneValueHex() + ",";
                    string frontzoneDatas = (_main.UiSettingPage.IsFirstTemperatureEnabled() ? firstTemp : "") + zoneDatas;

                    SensorLinker_Received(1, frontzoneDatas);

                    if (_main.GetOtherMain() != null)
                    {
                        string rearzonDatas = (_main.GetOtherMain().UiSettingPage.IsFirstTemperatureEnabled() ? _main.GetOtherMain().UiSettingPage.Get1stZoneValueHex() + "," : "") + zoneDatas;
                        _main.GetOtherMain().UiTcSensorDataView.SensorLinker_Received(1, rearzonDatas);

                    }
                }
            }
        }

        private void MmiLinker_ParseData_TmpSv(string message)
        {
            message = message.Substring(NSocketUtils.SV_TEMP.Length);
            Console.WriteLine(message);
            if (message.Length % 4 == 0)
            {
                int zoneCount = (message.Length / 4);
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

                    if (index < _main.UiSettingPage.SensorNumber)
                    {
                        _main.UiProfileDataView.AddZoneSVTemps(index, v);

                        if (_main.GetOtherMain() != null)
                        {
                            _main.GetOtherMain().UiProfileDataView.AddZoneSVTemps(index, v);
                        }

                        index++;
                    }
                }
            }
        }

    }
}
