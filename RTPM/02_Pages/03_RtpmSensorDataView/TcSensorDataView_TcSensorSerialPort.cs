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
using System.Net;

namespace RTPM.HWStatus
{
    public partial class TcSensorDataView
    {
        public void TcSensorSerialPort_SensorPvReceive(int address, string s)
        {
            this.BeginInvoke(new ProcessTempData(SensorLinker_Received), new object[] { address, s });
        }

        private void SensorLinker_Received(int address, string message)
        {
            var isTcDouble = _main.UiSettingPage.SensorControllerNumber == 2;
            var countTcSensors = _main.UiSettingPage.SensorNumber;
            var countTcSensorsAndTsmRealSensors = countTcSensors;
            var startAddressOfTc = _main.UiSettingPage.SensorcontrollerAddress == address ? 0 : 1;

            // 듀얼 프로그램인데 tc 인덱스가 1이면 리어 부분으로 넘기고 리턴.
            if (_main.GetRearMain() != null && _main.GetProgramType() == Program.DUAL_FRONT_PROGRAMS)
            {
                if (startAddressOfTc == 1)
                {
                    _main.GetRearMain().UiTcSensorDataView.TcSensorSerialPort_SensorPvReceive(1, message + (_main.GetOtherMain().UiSettingPage.IsTsmRealProfile() ? "," + _hexsOfTsmRealTemperature : ""));
                    return;
                }
            }

            // tc sensor나 tc의 수량 설정이 달라졌으면, 초기화한다.
            if (_countTcSensors != countTcSensorsAndTsmRealSensors || _IsTcDouble != isTcDouble)
            {
                IntializeSensorDataDisplay();
                return;
            }

            // tsm real 기능을 사용하면 countTcSensorsAndTsmRealSensors의 값을 재설정한다.
            if (_main.UiSettingPage.IsTsmRealProfile())
            {
                if (!_main.Cfg.SetTSMRealUseOneLineChannel)
                {
                    if (startAddressOfTc == 0)
                    {
                        countTcSensorsAndTsmRealSensors = countTcSensors + _main.UiSettingPage.TsmRealSensorNumber;
                    }
                }
                else
                {
                    if (startAddressOfTc == 1)
                    {
                        countTcSensorsAndTsmRealSensors = _main.UiSettingPage.TsmRealSensorNumber;
                    }
                }
            }

            var splitedMessage = message.Split(',');
            var lengthOfSplitedMessage = splitedMessage.Length;

            if (!_main.UiSettingPage.ExtraSensorPlcEnabeld && countTcSensorsAndTsmRealSensors != lengthOfSplitedMessage)
            {
                if (_main.TcSerialPort != null && _main.TcSerialPort.IsOpen)
                {
                    _main.TcSerialPort.DiscardInBuffer();
                    _main.TcSerialPort.DiscardOutBuffer();
                }

                return;
            }

            var multiplied = 0m;

            if (_main.UiSettingPage._Is1stZoneEnabled|| _main?.GetOtherMain()?.UiSettingPage?._Is1stZoneEnabled == true)
            {
                multiplied = 1;
            }
            else
            {
                multiplied = 0.1m;
            }

            // dual tc가 아닌데 시작 주소가 1이면, tsm real 데이터를 갱신하고 리턴한다.
            if (!isTcDouble && startAddressOfTc == 1)
            {
                var value1 = 0m;

                for (int i = 0; i < lengthOfSplitedMessage; i++)
                {
                    try
                    {
                        //value1 = ((int) Convert.ToInt32(splitedMessage[i].Replace("?", ""), 16) * multiplied);
                        value1 = splitedMessage[i].Replace("?", "").HexToInt() * multiplied;
                    }
                    catch
                    {
                        value1 = 0m;
                    }

                    if (uiDgvTsmRealSensorTemperatureView.Rows[0].Cells.Count > (i + 1))
                    {
                        uiDgvTsmRealSensorTemperatureView.Rows[0].Cells[i + 1].Value = value1;
                    }
                }
                uiSensorCtrl2LinkDisplay.Text = "ON-Line";
                uiSensorCtrl2LinkDisplay.BackColor = Color.Green;
                return;
            }



            double[] sensorTemperaturePvs = new double[countTcSensors];
            ArrayList presentTemperatures = null;
            bool isTemperatureUclError = false;
            double sensorTemperaturePv = 0d;
            _hexsOfTsmRealTemperature = "";
            string hex = "";

            // 메시지를 분석해서 센서의 현재 온도를 확인한다.
            for (int i = 0; i < lengthOfSplitedMessage; i++)
            {
                try
                {
                    hex = splitedMessage[i].Replace("?", "");
                    sensorTemperaturePv = hex.HexToInt() * (double) multiplied;
                }
                catch (Exception ex)
                {
                    Debugs.Get.RTPM.Error(ex);
                    sensorTemperaturePv = 0d;
                    return;
                }

                if (i < countTcSensors)
                {
                    sensorTemperaturePvs[i] = sensorTemperaturePv;
                    if (!isTemperatureUclError && i < countTcSensors && 400 <= sensorTemperaturePvs[i])
                    {
                        isTemperatureUclError = true;
                    }
                }
                else
                {
                    _hexsOfTsmRealTemperature += (string.IsNullOrEmpty(_hexsOfTsmRealTemperature) ? "" : ",") + hex;
                    uiDgvTsmRealSensorTemperatureView.Rows[0].Cells[i - countTcSensors + 1].Value = sensorTemperaturePv;
                }
            }

            // 온도 상한 에러 상태 업데이트.
            _main.TempUpperError(isTemperatureUclError);

            if (_FilteredTemperatures[startAddressOfTc] == null)
            {
                _FilteredTemperatures[startAddressOfTc] = new ArrayList();
            }
            //var filteredTemperatures = _FilteredTemperatures[startAddressOfTc];

            // 프로파일 뷰 업데이트.
            for (int i = 0; i < lengthOfSplitedMessage && i < countTcSensors; i++)
            {
                var presentTemperature = sensorTemperaturePvs[i];

                if (i < _FilteredTemperatures[startAddressOfTc].Count)
                {
                    presentTemperatures = (ArrayList) _FilteredTemperatures[startAddressOfTc][i];
                    presentTemperatures.Add(presentTemperature);
                }
                else
                {
                    presentTemperatures = new ArrayList();
                    presentTemperatures.Add(presentTemperature);

                    _FilteredTemperatures[startAddressOfTc].Add(presentTemperatures);
                }

                if (_filterCount <= presentTemperatures.Count)
                {
                    double v1 = 0;

                    for (int ii = 0; ii < presentTemperatures.Count; ii++)
                    {
                        v1 += (double) presentTemperatures[ii];
                    }

                    if (_main.GetRearMain() != null)
                    {
                        SetTableSubItemText(isTcDouble, startAddressOfTc, i, v1);
                        if (startAddressOfTc == 0)
                        {
                            _main?.UiProfileDataView?.CalculateAndApplyProfileAccordingToRtpmSensorChange(i, v1);
                        }
                    }
                    else
                    {
                        v1 = SetTableSubItemText(isTcDouble, startAddressOfTc, i, v1);
                        if (!isTcDouble)
                        {
                            _main?.UiProfileDataView?.CalculateAndApplyProfileAccordingToRtpmSensorChange(i, v1);
                        }
                        else
                        {
                            if (v1 != -1)
                            {
                                _main?.UiProfileDataView?.CalculateAndApplyProfileAccordingToRtpmSensorChange(i, v1);
                            }
                        }
                    }
                    presentTemperatures.RemoveAt(0);
                }
            }

            if (startAddressOfTc == 0)
            {
                AlertTc1CommunicationError(false);
                _main?.GetOtherMain()?.UiTcSensorDataView?.AlertTc1CommunicationError(false);
            }
            else if (startAddressOfTc == 1)
            {
                AlertTc2CommunicationError(false);
            }

            if (!isTcDouble)
            {
                AlertTc2CommunicationError(true);
            }
        }


    }
}
