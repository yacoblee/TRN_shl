using IljinElectronicsIcheon.Data;
using IljinElectronicsIcheon.Lib;
using IljinElectronicsIcheon.Model;
using IljinElectronicsIcheon.View;
using RTSMProtocol;
using SEMThailand;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using TsmReference;

namespace TSM_Reflow
{
    public partial class Main
    {
        // 25.11.04 대현 추가
        private IljinModel _iljin;
        private IljinView _iljinView;

        private int _iljinAlarm = 0;

        private string _iljinMainBarcode = "";
        private string _iljinSubBarcode1 = "";
        private string _iljinSubBarcode2 = "";
        private bool _iljinIsOK = false;
        private bool _iljinSendSubBarcode1 = false;

        private void ApplyIljinElectronicsIcheon()
        {
            if (PREF2.Get.IsIljinElectronicsIcheon)
            {
                InitializeIljinElectronicsIcheon();
            }
            else
            {
                DisposeIljinElectronicsIcheon();
            }
        }

        private void InitializeIljinElectronicsIcheon()
        {
            if (_iljin == null)
            {
                if (!PREF.Get().IsSetNavigatorMode)
                {
                    PREF.Get().IsSetNavigatorMode = true;
                }

                if (PREF.Get().IsSetNavigatorMode)
                {
                    WindowState = FormWindowState.Normal;
                }

                if (broadcastSocket != null)
                {
                    broadcastSocket.NavigatorMode = PREF.Get().IsSetNavigatorMode;
                }

                uiMenu_MultiTasking.ForeColor = PREF.Get().IsSetNavigatorMode ? System.Drawing.Color.Green : System.Drawing.Color.Black;

                SetNavigatorMode();

                DisposeIljinElectronicsIcheon();

                IljinConfig iljinConfig = IljinConfig.Load();
                _iljin = new IljinModel(iljinConfig);
                _iljin.AlarmOccurred += OnIljinMesAlarmOccurred;
                _iljin.AlarmRemoved += OnIljinAlarmRemoved;
                _iljin.MesDataReceived += OnIljinMesDataReceived;
                _iljin.CognexDataReceived += OnIljinCognexDataReceived;

                if (_iljin.IsAlarmState)
                {
                    _iljinAlarm = _iljinAlarm.SetBit(0);
                    _plcPort?.Write(DM.D1203_PV_AL_ERROR_SCANNER2, _iljinAlarm);
                }

                _iljinView = new IljinView(_iljin);
                _iljinView.StartPosition = FormStartPosition.Manual;
                var screen = Screen.PrimaryScreen.WorkingArea;
                var ww = this.Width;
                var hh = this.Height;
                _iljinView.Width = screen.Width - ww;
                _iljinView.Height = screen.Height;
                int formWidth = _iljinView.Width;
                int formHeight = _iljinView.Height;
                int offset = 1;
                int x = screen.Right - formWidth + offset;
                int y = screen.Top;
                _iljinView.Location = new System.Drawing.Point(x, y);
                _iljinView.Show();
                _iljinView.BringToFront();
            }
        }



        private void IljinElectronicsIcheonRemoveAlarm()
        {
            if (PREF2.Get.IsIljinElectronicsIcheon)
            {
                _iljinAlarm = _iljinAlarm.ResetBit(0);
                _plcPort?.Write(DM.D1203_PV_AL_ERROR_SCANNER2, _iljinAlarm);
                if (_iljin.IsAlarmState)
                {
                    // MES가 알람 상태일 경우(PC에서 눌렀을 경우) - true (처리)
                    // MES에서 눌렀을 경우 - false (처리안함)
                    _iljin?.RemoveAlarm();
                }
            }
        }

        private void OnIljinAlarmRemoved(object sender, EventArgs e)
        {
            Notice($"MES Alarm Removed.");

            ResetAlarm();
        }
        private void OnIljinCognexDataReceived(object sender, string mainBarcode)
        {
            if (mainBarcode != "NG" && mainBarcode.Length < 12) { return; }

            if (_iljin.Cognex.UseBarcode)
            {
                // 바코드 Read 성공
                Notice($"Barcode Read: {mainBarcode}");

                // NG일 경우
                if (mainBarcode == "NG")
                {
                    _iljin.WriteAlarm(new IljinAlarm(IljinAlarmInfo.BarcodeReadError, "Barcode Read NG"));
                    return;
                }

                // NG가 아닐 경우
                if (int.TryParse(mainBarcode.Substring(7, 4), out int cnt))
                {
                    _iljin.ClearBarcodeText();
                    cnt++;
                    string subBarcode1 = mainBarcode;
                    string subBarcode2 = mainBarcode.Replace(mainBarcode.Substring(7, 4), cnt.ToString("0000"));


                    _iljin.UpdateBarcodeData(mainBarcode);

                    // 기존 알람이 있으면 NG
                    bool isOK = false;
                    if (!PV.Get.IsAlarmed) { isOK = true; }

                    _iljinMainBarcode = mainBarcode;
                    _iljinSubBarcode1 = subBarcode1;
                    _iljinSubBarcode2 = subBarcode2;
                    _iljinIsOK = isOK;

                    // XML 파일 저장
                    Notice($"XML File Save");
                    var data = CreateWorkResultDetailInfo();
                    if (data == null)
                    {
                        _iljin.WriteAlarm(new IljinAlarm(IljinAlarmInfo.XMLSaveError, "XML Save Error"));
                        return;
                    }

                    // 260721 jdh 바코드1,2 둘다 저장하게 수정
                    SaveXml(workResultModel: PREF.Get().SetType, workResultIsOK: isOK, data, _iljinSubBarcode1);
                    SaveXml(workResultModel: PREF.Get().SetType, workResultIsOK: isOK, data, _iljinSubBarcode2);

                    if (_iljin.Mes.UseMes)
                    {
                        if (!_iljin.Mes.IsConnected)
                        {
                            // Disconnect 상태면 알람
                            _iljin.WriteAlarm(new IljinAlarm(IljinAlarmInfo.MesNotConnected, "MES Not Connected"));
                            return;
                        }
                        // M3명령어 전송
                        Notice($"M3 Command Send: {subBarcode1}");
                        // Barcode2 한번만 보내야함
                        _iljinSendSubBarcode1 = true;
                        _iljin.SendMes(mainBarcode, subBarcode1, isOK);
                    }
                }
            }
        }
        private void OnIljinMesDataReceived(object sender, string e)
        {
            if (_iljinSendSubBarcode1) { Notice($"SubBarcode1({_iljinSubBarcode1}) Return OK"); }
            else { Notice($"SubBarcode2({_iljinSubBarcode2}) Command Return OK"); }

            if (_iljin.Mes.UseMes)
            {
                // M3/L1250/123456700017/123456700017/TOP/20260319005300/OK/GOOD/OK/정상처리/
                if (_iljinSendSubBarcode1)
                {
                    _iljinSendSubBarcode1 = false;
                    Notice($"M3 Command Send: {_iljinSubBarcode2}");
                    _iljin.SendMes(_iljinMainBarcode, _iljinSubBarcode2, _iljinIsOK);
                }
            }
        }
        private List<IljinWorkResultDetailInfo> CreateWorkResultDetailInfo()
        {
            List<IljinWorkResultDetailInfo> data = new List<IljinWorkResultDetailInfo>();
            try
            {
                bool isKorean = false;
                if (PREF.Get().Language == 1) { isKorean = true; }

                data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = isKorean ? $"사용자 레벨" : $"User Level", WorkResultItemValue = IsLogin ? IsManager ? Langs.MANAGER : Langs.OPERATOR : Langs.MENU_LOGOUT, WorkResultItemUnit = $"" });
                data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = isKorean ? $"사용자 ID" : $"User ID", WorkResultItemValue = IsLogin ? PREF.Get().SetUserID : "", WorkResultItemUnit = $"" });
                data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = isKorean ? $"파일 이름" : $"FileName", WorkResultItemValue = PREF.Get().SetCurrentJobFileName, WorkResultItemUnit = $"" });
                data.Add(new IljinWorkResultDetailInfo()
                {
                    WorkResultItem = isKorean ? $"가동 상태" : $"Mode",
                    WorkResultItemValue = _runState == RUN_AUTO ? Langs.RUN_MODE_STATUS_AUTO : _runState == RUN_AUTOSTOP ? Langs.RUN_MODE_STATUS_AUTOSTOP :
                                          _runState == RUN_MANUAL ? Langs.RUN_MODE_STATUS_MANUAL : _runState == RUN_CLEAN ? Langs.RUN_MODE_STATUS_CLEAN : Langs.RUN_MODE_STATUS_STOP,
                    WorkResultItemUnit = $""
                });
                data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = isKorean ? $"누적 전력" : $"Total Elec.Power", WorkResultItemValue = uiConsumptionMonitor != null ? uiConsumptionMonitor.GetTotalElectricEnergy().ToString() : "0", WorkResultItemUnit = $"kWh" });
                data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = isKorean ? $"순시 전력" : $"Instantaneous Power", WorkResultItemValue = uiConsumptionMonitor != null ? uiConsumptionMonitor.GetCurrentElectricEnergy().ToString() : "0", WorkResultItemUnit = $"kW" });
                data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = isKorean ? $"누적 유량" : $"Total FlowRate", WorkResultItemValue = uiConsumptionMonitor != null ? uiConsumptionMonitor.GetTotalFlux().ToString() : "0", WorkResultItemUnit = $"" });
                data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = isKorean ? $"순시 유량" : $"Instantaneous FlowRate", WorkResultItemValue = uiConsumptionMonitor != null ? uiConsumptionMonitor.GetCurrentFlux().ToString() : "0", WorkResultItemUnit = $"" });

                data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = IsN2() ? "N2" : "Air", WorkResultItemValue = $"{PV.Get.AirPv}", WorkResultItemUnit = IsPPM() ? "PPM" : "%" });

                data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = isKorean ? $"투입 수량" : $"PWB IN", WorkResultItemValue = uiInCountDisplay != null ? uiInCountDisplay.GetAllValue().ToString() : "0", WorkResultItemUnit = $"EA" });
                data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = isKorean ? $"생산 수량" : $"PWB OUT", WorkResultItemValue = uiOutCountDisplay != null ? uiOutCountDisplay.GetAllValue().ToString() : "0", WorkResultItemUnit = $"EA" });
                data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = isKorean ? $"기판 정지" : $"PWB STOP", WorkResultItemValue = PV.Get.D286PcbStopErrorCheckTime.ToString(), WorkResultItemUnit = $"EA" });

                if (BMS_NAMES != null && uiInverterMonitor != null)
                {
                    var bmsPvs = uiInverterMonitor.GetBmsPvs();
                    for (int i = 0; i < BMS_NAMES.Length; i++)
                    {
                        data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = $"{BMS_NAMES[i]}", WorkResultItemValue = $"{bmsPvs[i]}", WorkResultItemUnit = $"Hz" });
                    }
                }
                if (CVS_NAMES != null && CtrConveyorInfoView != null)
                {
                    for (int i = 0; i < CVS_NAMES.Length; i++)
                    {
                        var cvsPv = CtrConveyorInfoView.GetCvsPv(i);
                        data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = $"{CVS_NAMES[i]}", WorkResultItemValue = $"{cvsPv}", WorkResultItemUnit = $"" });
                    }
                }
                if (CVW_NAMES != null && CtrConveyorInfoView != null)
                {
                    for (int i = 0; i < CVW_NAMES.Length; i++)
                    {
                        var cvwPv = CtrConveyorInfoView.GetCvwPv(i);
                        data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = $"{CVW_NAMES[i]}", WorkResultItemValue = $"{cvwPv}", WorkResultItemUnit = $"" });
                    }
                }
                if (PREF.Get().AcwUsed)
                {
                    for (var i = 0; i < PREF.Get().AcwCnt; i++)
                    {
                        data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = $"{PREF.Get().AcwNames[i]}", WorkResultItemValue = $"{PV.Get.AcwPvs[i]}", WorkResultItemUnit = $"" });
                    }
                }

                int tempCount = GaugeHeatZone != null ? GaugeHeatZone.Length : 0;
                if (tempCount > 0)
                {
                    bool top = false;
                    for (int i = 0; i < tempCount; i++)
                    {
                        top = i % 2 == 0;

                        data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = (top ? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName) + (isKorean ? $" 설정값" : $" SV") + (i / 2 + 1), WorkResultItemValue = $"{GaugeHeatZone[i].SV}", WorkResultItemUnit = $"℃" });
                        data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = (top ? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName) + (isKorean ? $" 현재값" : $" PV") + (i / 2 + 1), WorkResultItemValue = $"{GaugeHeatZone[i].PV}", WorkResultItemUnit = $"℃" });
                    }
                }
                if (GaugeEntryZone != null)
                {
                    data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = $"{PREF.Get().SetZoneFrontName}" + (isKorean ? " 설정값" : " SV"), WorkResultItemValue = $"{GaugeEntryZone.SV}", WorkResultItemUnit = $"℃" });
                    data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = $"{PREF.Get().SetZoneFrontName}" + (isKorean ? " 현재값" : " PV"), WorkResultItemValue = $"{GaugeEntryZone.PV}", WorkResultItemUnit = $"℃" });
                }
                int coolCount = GaugeCoolZone != null ? GaugeCoolZone.Length : 0;
                if (coolCount > 0)
                {
                    for (int i = 0; i < coolCount; i++)
                    {
                        data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = $"{PREF.Get().SetZoneCoolName}" + (isKorean ? " 설정값" : " SV") + (i + 1), WorkResultItemValue = $"{GaugeCoolZone[i].SV}", WorkResultItemUnit = $"℃" });
                        data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = $"{PREF.Get().SetZoneCoolName}" + (isKorean ? " 현재값" : " PV") + (i + 1), WorkResultItemValue = $"{GaugeCoolZone[i].PV}", WorkResultItemUnit = $"℃" });
                    }
                }
                if (PREF2.Get.UseExitZone)
                {
                    if (GaugeExitZone != null)
                    {
                        data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = $"{PREF2.Get.ExitZoneName}" + (isKorean ? " 설정값" : " SV"), WorkResultItemValue = $"{GaugeExitZone.SV}", WorkResultItemUnit = $"℃" });
                        data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = $"{PREF2.Get.ExitZoneName}" + (isKorean ? " 현재값" : " PV"), WorkResultItemValue = $"{GaugeExitZone.PV}", WorkResultItemUnit = $"℃" });
                    }
                }
                if (PREF.Get().CompanyIndex == (int)PREF.COMPANY.SAMSUNG_MOBILE && PREF.Get().SetUseUPS)
                {
                    data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = $"UPS", WorkResultItemValue = $"{PV.Get.UpsValue}", WorkResultItemUnit = $"" });
                }

                if (PREF2.Get.UseFmsTempMonitoring && UiMainMid_PnlModeAndTime != null)
                {
                    for (int i = 1; i <= FmsTmpSettings.Get.Count; i++)
                    {
                        data.Add(new IljinWorkResultDetailInfo() { WorkResultItem = $"FMS Temperature {i}", WorkResultItemValue = $"{UiMainMid_PnlModeAndTime?.GetFmsTmp(i - 1)}", WorkResultItemUnit = $"℃" });
                    }
                }
            }
            catch (Exception ex)
            {
                data = null;
                Debugs.Get.MMI.Error(ex);
            }
            return data;
        }


        private void OnIljinMesAlarmOccurred(object sender, IljinAlarm alarm)
        {
            IljinAlarmOccurred();
        }
        private void IljinAlarmOccurred()
        {
            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { IljinAlarmOccurred(); }));
                    return;
                }

                // [알람 발생시]
                // 1. 알람 내용 표시
                // 2. 경광등, 부저등으로 작업자에게 알림
                // 3. 기존 동작은 진행
                Notice($"MES Alarm Occurred.");

                _iljinAlarm = _iljinAlarm.SetBit(0);
                _plcPort?.Write(DM.D1203_PV_AL_ERROR_SCANNER2, _iljinAlarm);
            }
            catch (Exception) { }
        }

        // 260721 jdh
        public void SaveXml(string workResultModel, bool workResultIsOK, List<IljinWorkResultDetailInfo> workResultDetailInfoList, string barcode)
        {
            string xmlPath = $"{Application.StartupPath}\\MES\\XML";
            if (_iljin.XmlFileSavePath != null && _iljin.XmlFileSavePath != "")
            {
                if (!Directory.Exists(_iljin.XmlFileSavePath))
                {
                    // 설정된 경로가 사라지면 기존 경로 사용
                    xmlPath = $"{Application.StartupPath}\\MES\\XML";
                    _iljin.XmlFileSavePath = "";
                }
                else
                {
                    xmlPath = $"{_iljin.XmlFileSavePath}";
                }
            }

            if (!Directory.Exists(xmlPath)) { Directory.CreateDirectory(xmlPath); }

            DateTime now = DateTime.Now;

            // 설정된 경로가 있을 경우 2중으로 저장
            if (xmlPath != $"{Application.StartupPath}\\MES\\XML")
            {
                if (!Directory.Exists($"{Application.StartupPath}\\MES\\XML")) { Directory.CreateDirectory($"{Application.StartupPath}\\MES\\XML"); }

                using (XmlWriter writer = XmlWriter.Create($"{Application.StartupPath}\\MES\\XML\\{_iljin.Mes.EquipmentId}_{barcode}_{now:yyyyMMddHHmmss}.XML"))
                {
                    writer.WriteStartDocument();

                    writer.WriteStartElement("ILJIN");
                    writer.WriteAttributeString("Type", "LIDAR");

                    // WorkResultInfo
                    writer.WriteStartElement("WorkResultInfo");
                    writer.WriteElementString("MachineID", _iljin.Mes.EquipmentId);
                    writer.WriteElementString("MachineNM", "리플로워");
                    writer.WriteElementString("Barcode", barcode);
                    writer.WriteElementString("Side", _iljin.Mes.Side);
                    writer.WriteElementString("WorkStartDateTime", $"{now:yyyy-MM-dd HH:mm:ss.fff}");
                    writer.WriteElementString("WorkResultDateTime", $"{now:yyyy-MM-dd HH:mm:ss.fff}");
                    writer.WriteElementString("WorkResultModel", workResultModel);
                    writer.WriteElementString("WorkResult", workResultIsOK ? "OK" : "NG");
                    writer.WriteEndElement();

                    // WorkResultDetailInfo
                    for (int i = 0; i < workResultDetailInfoList.Count; i++)
                    {
                        writer.WriteStartElement("WorkResultDetailInfo");
                        writer.WriteAttributeString("WorkResultKey", $"{now:yyyyMMddHHmmssfff}");
                        writer.WriteAttributeString("WorkResultItem", $"{workResultDetailInfoList[i].WorkResultItem}");
                        writer.WriteAttributeString("WorkResultItemValue", $"{workResultDetailInfoList[i].WorkResultItemValue}");
                        writer.WriteAttributeString("WorkResultItemUnit", $"{workResultDetailInfoList[i].WorkResultItemUnit}");
                        writer.WriteEndElement();
                    }

                    writer.WriteEndElement(); // ILJIN
                    writer.WriteEndDocument();
                }
            }

            // XML 저장
            using (XmlWriter writer = XmlWriter.Create($"{xmlPath}\\{_iljin.Mes.EquipmentId}_{barcode}_{now:yyyyMMddHHmmss}.XML"))
            {
                writer.WriteStartDocument();

                writer.WriteStartElement("ILJIN");
                writer.WriteAttributeString("Type", "LIDAR");

                // WorkResultInfo
                writer.WriteStartElement("WorkResultInfo");
                writer.WriteElementString("MachineID", _iljin.Mes.EquipmentId);
                writer.WriteElementString("MachineNM", "리플로워");
                writer.WriteElementString("Barcode", barcode);
                writer.WriteElementString("Side", _iljin.Mes.Side);
                writer.WriteElementString("WorkStartDateTime", $"{now:yyyy-MM-dd HH:mm:ss.fff}");
                writer.WriteElementString("WorkResultDateTime", $"{now:yyyy-MM-dd HH:mm:ss.fff}");
                writer.WriteElementString("WorkResultModel", workResultModel);
                writer.WriteElementString("WorkResult", workResultIsOK ? "OK" : "NG");
                writer.WriteEndElement();

                // WorkResultDetailInfo
                for (int i = 0; i < workResultDetailInfoList.Count; i++)
                {
                    writer.WriteStartElement("WorkResultDetailInfo");
                    writer.WriteAttributeString("WorkResultKey", $"{now:yyyyMMddHHmmssfff}");
                    writer.WriteAttributeString("WorkResultItem", $"{workResultDetailInfoList[i].WorkResultItem}");
                    writer.WriteAttributeString("WorkResultItemValue", $"{workResultDetailInfoList[i].WorkResultItemValue}");
                    writer.WriteAttributeString("WorkResultItemUnit", $"{workResultDetailInfoList[i].WorkResultItemUnit}");
                    writer.WriteEndElement();
                }

                writer.WriteEndElement(); // ILJIN
                writer.WriteEndDocument();
            }
        }

        private void DisposeIljinElectronicsIcheon()
        {
            if (_iljinView != null)
            {
                if (_iljinView.IsHandleCreated)
                {
                    _iljinView.Close();
                }
                _iljinView.Dispose();
            }
            if (_iljin != null)
            {
                _iljin.AlarmOccurred -= OnIljinMesAlarmOccurred;
                _iljin.AlarmRemoved -= OnIljinAlarmRemoved;
                _iljin.MesDataReceived -= OnIljinMesDataReceived;
                _iljin.CognexDataReceived -= OnIljinCognexDataReceived;
                _iljin = null;
            }
        }
    }
    public struct IljinWorkResultDetailInfo
    {
        public string WorkResultItem;
        public string WorkResultItemValue;
        public string WorkResultItemUnit;
    }
}
