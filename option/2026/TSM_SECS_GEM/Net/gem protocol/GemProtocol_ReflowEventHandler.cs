using GEM2_STANDARD;

using System;
using System.CodeDom;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmStandardSecsGem.Main;
using TsmSecsGem.PcbReporting;
using TsmReference;


namespace TsmStandardSecsGem
{
    public partial class GemProtocol
    {
        private void RF_JobFileCreated(object s, string filePath)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { filePath });

            SendS6F11_RecipeSave(filePath.GetFileNameNoExt());

            SendS6F11_RecipeCreate(filePath.GetFileNameNoExt());
        }

        private void RF_JobFileSelected(object s, string filePath)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { filePath });
        }

        private void RF_JobFileChangedByUser(object s, string filePath)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { filePath });

            SendS6F11_RecipeSelect(filePath.GetFileNameNoExt());
        }

        private void RF_JobFileChangedByComm(object s, string filePath)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { filePath });

            SendS6F11_RecipeSelect(filePath.GetFileNameNoExt());
        }

        /// <summary>
        /// 현재 켜져 있는 MMI 원본 알람 ID 목록이다. 같은 ALID로 매핑되는 알람도 개별적으로 유지한다.
        /// </summary>
        private readonly HashSet<int> _activeAlarmSourceIds = new HashSet<int>();

        private void InitializeAlarmStateCache()
        {
            _activeAlarmSourceIds.Clear();

            var activeAlarmIds = _rf.GetActiveAlarmIds();
            if (activeAlarmIds != null)
            {
                foreach (var alarmId in activeAlarmIds)
                {
                    _activeAlarmSourceIds.Add(alarmId);
                }
            }

            _isAlarmed = _activeAlarmSourceIds.Count > 0 || _rf.Pv.IsAlarmed;
            Debugs.Get.TsmStandardSecsGem.Info(new
            {
                ActiveAlarmIds = string.Join(",", _activeAlarmSourceIds.OrderBy(x => x)),
                HasDownAlarm = HasDownAlarm()
            });
        }

        private bool HasDownAlarm()
        {
            // Current TsmStandardSecsGem field policy: only MMI LV3/LV4 alarms report equipment DOWN.
            // Optional LV1/LV2 and source-ID rules remain dormant for future agreed requirements.
            return _activeAlarmSourceIds.Any(id =>
                TsmStandardDownAlarmPolicy.IsDefaultDownLevel(_rf.GetAlarmLevel(id)));
        }

        /// <summary>
        /// Reflow 알람 변경을 S5F1과 S6F11 알람 보고로 변환한다.
        /// </summary>
        private void RF_AlarmStateChanged(object s, int id, bool isAlarmed, string text)
        {
            var alid = ToDocumentAlid(id);
            var wasDocumentAlarmActive = _activeAlarmSourceIds.Any(sourceId => ToDocumentAlid(sourceId) == alid);
            bool sourceStateChanged;

            if (isAlarmed)
            {
                sourceStateChanged = _activeAlarmSourceIds.Add(id);
            }
            else
            {
                sourceStateChanged = _activeAlarmSourceIds.Remove(id);
            }

            _isAlarmed = _activeAlarmSourceIds.Count > 0 || _rf.Pv.IsAlarmed;
            var isDocumentAlarmActive = _activeAlarmSourceIds.Any(sourceId => ToDocumentAlid(sourceId) == alid);
            var alarmLevel = _rf.GetAlarmLevel(id);

            Debugs.Get.TsmStandardSecsGem.Info(new
            {
                id,
                alid,
                isAlarmed,
                alarmLevel,
                sourceStateChanged,
                HasDownAlarm = HasDownAlarm()
            });

            SetSvValue(Svid.EqpStatus, ToU4((int)GetStandardEquipmentState()));

            if (!TsmStandardSecsGemPolicy.IsDefaultActiveAlid(alid))
            {
                Debugs.Get.TsmStandardSecsGem.Info(new { alid, Skipped = "ALID excluded from TSM Standard" });
            }
            else if (sourceStateChanged && isAlarmed && !wasDocumentAlarmActive)
            {
                SendS5F1_AlarmReport(alid, true);
                SendS6F11_AlarmSet(true, alid, text);
            }
            else if (sourceStateChanged && !isAlarmed && wasDocumentAlarmActive && !isDocumentAlarmActive)
            {
                SendS5F1_AlarmReport(alid, false);
                SendS6F11_AlarmSet(false, alid, text);
            }

            SendS6F11_EqpStatusChange();
        }

        private void RF_AlarmLevelSettingChanged(object s, int id, ALARM_LEVEL level)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new
            {
                id,
                level,
                IsActive = _activeAlarmSourceIds.Contains(id),
                HasDownAlarm = HasDownAlarm()
            });

            if (_activeAlarmSourceIds.Contains(id))
            {
                SendS6F11_EqpStatusChange();
            }
        }

        /// <summary>
        /// Reflow 운전모드 변경을 GEM-visible 장비 처리 상태로 다시 계산한다.
        /// </summary>
        private void RF_RunModeChanged(object s, REFLOW_MODE mode)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { mode, _rf.Pv.IsReflowStandby, _rf.Pv.IsAlarmed });
            SendS6F11_EqpStatusChange();
        }

        /// <summary>
        /// Reflow 본체에서 투입 PCB 객체가 생성되면 Lane별 최근 PCB 정보를 갱신한다.
        /// </summary>
        private void RF_PcbLoaded(object s, PCBInfo pcb)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { pcb = pcb == null ? "null" : pcb.ToJson() });

            lock (_pcbReportSync)
            {
                if (!_pcbReportingActive)
                {
                    if (_pcbReportMode == PcbReportMode.PcbIdRequired && pcb != null)
                        ConsumePublishedLatestPcbIdentity(pcb.LaneNo, GetPcbId(pcb));
                    return;
                }

                if (_pcbReportMode == PcbReportMode.PcbIdRequired && pcb != null)
                {
                    var pcbId = GetPcbId(pcb);
                    PcbLoadConfirmInfo pendingInfo;
                    if (TryTakePendingPcbLoadConfirm(pcb.LaneNo, out pendingInfo))
                    {
                        var pendingId = PcbEventCorrelation.NormalizePcbId(pendingInfo == null ? null : pendingInfo.PcbId);
                        if (pendingId.Length == 0 && pcbId.Length == 0)
                        {
                            if (!StorePendingPcbLoadConfirm(pcb.LaneNo, pendingInfo))
                                Debugs.Get.TsmStandardSecsGem.Error($"[PCB_LOAD_CONFIRM pending restore failed] Lane={pcb.LaneNo}");
                        }
                        else
                        {
                            if (pendingId.Length == 0)
                            {
                                pendingInfo.PcbId = pcbId;
                                pendingId = pcbId;
                            }
                            if (pcbId.Length == 0 || string.Equals(pcbId, pendingId, StringComparison.OrdinalIgnoreCase))
                            {
                                pcb.BoardInfo = pendingInfo;
                                if (pcbId.Length == 0)
                                    pcb.Barcode = pendingId;
                                pcbId = GetPcbId(pcb);
                            }
                            else
                            {
                                Debugs.Get.TsmStandardSecsGem.Error($"[PCB_LOAD identity conflict] Lane={pcb.LaneNo}, PCB={pcbId}, Pending={pendingId}");
                            }
                        }
                    }

                    ProcessPcbCorrelationBatch(_pcbEventCorrelation.ObserveLoaded(pcb, pcbId), "PCB_LOAD object");
                    ConsumePublishedLatestPcbIdentity(pcb.LaneNo, pcbId);
                }

                SetSVValue_PcbIDList();
                SendS6F11_EqpStatusChange();
            }
        }

        /// <summary>
        /// Reflow 본체에서 배출 PCB 객체가 생성되면 Lane별 최근 PCB 정보를 갱신한다.
        /// </summary>
        private void RF_PcbUnloaded(object s, PCBInfo pcb)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { pcb = pcb == null ? "null" : pcb.ToJson() });

            lock (_pcbReportSync)
            {
                if (!_pcbReportingActive)
                    return;
                if (_pcbReportMode == PcbReportMode.PcbIdRequired)
                    ProcessPcbCorrelationBatch(_pcbEventCorrelation.ObserveUnloaded(pcb, GetPcbId(pcb)), "PCB_UNLOAD object");
                SetSVValue_PcbIDList();
                SendS6F11_EqpStatusChange();
            }
        }

        private void RF_PcbExists(object s, bool pcbExists)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { pcbExists });
            lock (_pcbReportSync)
            {
                if (_pcbReportingActive)
                    SendS6F11_EqpStatusChange();
            }
        }

        /// <summary>
        /// PLC 투입 카운트 증가를 기준으로 PCB_LOAD 이벤트를 보고한다.
        /// </summary>
        private void RF_PcbIncountChanged(object s, int totalCount)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { totalCount });

            lock (_pcbReportSync)
            {
                if (!_pcbReportingActive)
                    return;

                SetSVValue_PcbCounts();
                var current = _rf.Pv.InCountOfLanes == null ? new int[0] : _rf.Pv.InCountOfLanes.ToArray();
                foreach (var change in GetLaneCountChanges(_lastInCountByLane, current, TsmStandardSecsGemPolicy.LaneCount))
                {
                    var laneNo = change.Key;
                    var previous = GetCount(_lastInCountByLane, laneNo - 1);
                    var now = DateTime.Now;
                    if (_pcbReportMode == PcbReportMode.PcbIdRequired)
                    {
                        var inputBatch = _pcbEventCorrelation.ApplyInputCount(laneNo, previous, current[laneNo - 1], now);
                        if (change.Value < 0)
                        {
                            System.Threading.Interlocked.Increment(ref _pcbReportingSessionGeneration);
                            ResetPcbLoadCorrelationSourcesAfterLaneFault(laneNo);
                        }
                        else if (change.Value > 0)
                        {
                            foreach (var item in inputBatch.Loads)
                                ConsumePublishedLatestPcbIdentity(laneNo, item.PcbId);
                            if (inputBatch.HasCorrelationError)
                            {
                                System.Threading.Interlocked.Increment(ref _pcbReportingSessionGeneration);
                                ResetPcbLoadCorrelationSourcesAfterLaneFault(laneNo);
                            }
                        }
                        ProcessPcbCorrelationBatch(inputBatch, "PCB_LOAD count");
                    }
                    else if (change.Value > 0)
                    {
                        _pcbCycleTimeTracker.AddInputs(laneNo, change.Value, now);
                        ReportCountOnlyPcbLoads(laneNo, change.Value);
                    }
                }

                CopyCounts(ref _lastInCountByLane, current);
            }
        }

        /// <summary>
        /// PLC 배출 카운트 증가를 기준으로 PCB_UNLOAD 이벤트를 보고한다.
        /// </summary>
        private void RF_PcbOutcountChanged(object s, int totalCount)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { totalCount });

            lock (_pcbReportSync)
            {
                if (!_pcbReportingActive)
                    return;

                SetSVValue_PcbCounts();
                var current = _rf.Pv.OutCountOfLanes == null ? new int[0] : _rf.Pv.OutCountOfLanes.ToArray();
                foreach (var change in GetLaneCountChanges(_lastOutCountByLane, current, TsmStandardSecsGemPolicy.LaneCount))
                {
                    var laneNo = change.Key;
                    var previous = GetCount(_lastOutCountByLane, laneNo - 1);
                    var now = DateTime.Now;
                    if (_pcbReportMode == PcbReportMode.PcbIdRequired)
                    {
                        ProcessPcbCorrelation(
                            () => _pcbEventCorrelation.ApplyOutputCount(laneNo, previous, current[laneNo - 1], now),
                            "PCB_UNLOAD count");
                    }
                    else if (change.Value > 0)
                        ReportCountOnlyPcbUnloads(laneNo, change.Value, now);
                }

                CopyCounts(ref _lastOutCountByLane, current);
            }
        }

        private void RF_PcbRemoveButtonClicked(object s, params object[] args)
        {
            int discarded;
            lock (_pcbReportSync)
            {
                System.Threading.Interlocked.Increment(ref _pcbReportingSessionGeneration);
                discarded = _pcbEventCorrelation.Clear() + _pcbCycleTimeTracker.Clear();
                ResetPcbLoadCorrelationSources();
                ClearPublishedLatestPcbIdentities();
                InitializePcbCountCache();
                _is1stPcbUnloaded = false;
                _preUnloadedPCBTime = DateTime.Now;
            }
            Debugs.Get.TsmStandardSecsGem.Info(new { PcbCorrelationCleared = discarded });
        }

        private void ProcessPcbCorrelation(Func<PcbCorrelationBatch> action, string source)
        {
            if (action == null)
                return;

            lock (_pcbReportSync)
            {
                if (_pcbReportingActive)
                    ProcessPcbCorrelationBatch(action(), source);
            }
        }

        private bool IsPcbReportingActive()
        {
            lock (_pcbReportSync)
                return _pcbReportingActive;
        }

        private bool IsPcbReportingSessionActive(long generation)
        {
            lock (_pcbReportSync)
                return _pcbReportingActive && generation == _pcbReportingSessionGeneration;
        }

        private void ProcessPcbCorrelationBatch(PcbCorrelationBatch batch, string source)
        {
            if (batch == null)
                return;

            ReportRequiredPcbLoads(batch.Loads);
            ReportRequiredPcbUnloads(batch.Unloads);

            if (batch.UnmatchedCount > 0 || batch.DiscardedCount > 0 ||
                batch.AmbiguousIdentityCount > 0 || batch.ConflictingIdentityCount > 0 ||
                batch.DuplicateIdentityCount > 0)
            {
                Debugs.Get.TsmStandardSecsGem.Error($"[{source} correlation] Unmatched={batch.UnmatchedCount}, Discarded={batch.DiscardedCount}, AmbiguousId={batch.AmbiguousIdentityCount}, ConflictingId={batch.ConflictingIdentityCount}, DuplicateId={batch.DuplicateIdentityCount}");
            }
        }

        private void ReportCountOnlyPcbLoads(int laneNo, int count)
        {
            var cvw = GetLaneCvw(laneNo);
            for (var i = 0; i < count; i++)
            {
                SetSvValue(Svid.PcbIdIn, string.Empty);
                SetSvValue(Svid.LaneNoIn, laneNo.ToString());
                SetSvValue(Svid.RailWidth, ToA(cvw, "0.0"));
                SetPcbMesContext(null);
                SendS6F11_PcbLoad(laneNo, string.Empty, cvw, null);
            }
        }

        private void ReportRequiredPcbLoads(IList<PcbCorrelationItem> items)
        {
            for (var i = 0; i < items.Count; i++)
            {
                var item = items[i];
                if (string.IsNullOrWhiteSpace(item.PcbId))
                {
                    Debugs.Get.TsmStandardSecsGem.Error($"[PCB_LOAD skipped] Empty PCB ID, Lane={item.LaneNo}, InputCount={item.InputCount}");
                    continue;
                }
                var info = GetPcbLoadConfirmInfo(item.Pcb);
                var cvw = GetLaneCvw(item.LaneNo);
                SetSvValue(Svid.PcbIdIn, item.PcbId);
                SetSvValue(Svid.LaneNoIn, item.LaneNo.ToString());
                SetSvValue(Svid.RailWidth, ToA(cvw, "0.0"));
                SetPcbMesContext(info);
                SendS6F11_PcbLoad(item.LaneNo, item.PcbId, cvw, info);
            }
        }

        private void ReportCountOnlyPcbUnloads(int laneNo, int count, DateTime detectedTime)
        {
            var loadedTimes = _pcbCycleTimeTracker.TakeOutputs(laneNo, count);
            for (var i = 0; i < loadedTimes.Count; i++)
                ReportPcbUnload(laneNo, string.Empty, null, null, loadedTimes[i], detectedTime);
        }

        private void ReportRequiredPcbUnloads(IList<PcbCorrelationItem> items)
        {
            for (var i = 0; i < items.Count; i++)
            {
                var item = items[i];
                if (string.IsNullOrWhiteSpace(item.PcbId))
                {
                    Debugs.Get.TsmStandardSecsGem.Error($"[PCB_UNLOAD skipped] Empty PCB ID, Lane={item.LaneNo}, InputCount={item.InputCount}");
                    continue;
                }
                ReportPcbUnload(item.LaneNo, item.PcbId, item.Pcb, GetPcbLoadConfirmInfo(item.Pcb), item.LoadedTime, item.DetectedTime);
            }
        }

        private void ReportPcbUnload(int laneNo, string pcbId, PCBInfo pcb, PcbLoadConfirmInfo info, DateTime loadedTime, DateTime detectedTime)
        {
            var now = detectedTime == default(DateTime) ? DateTime.Now : detectedTime;
            if (!_is1stPcbUnloaded)
            {
                _is1stPcbUnloaded = true;
                _preUnloadedPCBTime = now;
            }

            var diff = now - _preUnloadedPCBTime;
            if (diff < TimeSpan.Zero)
                diff = TimeSpan.Zero;
            _preUnloadedPCBTime = now;

            var cycle = loadedTime == default(DateTime) || loadedTime == DateTime.MinValue
                ? TimeSpan.Zero
                : now - loadedTime;
            if (cycle < TimeSpan.Zero)
                cycle = TimeSpan.Zero;
            var tactTime = diff.ToString("hh':'mm':'ss");
            var cycleTime = cycle.ToString("hh':'mm':'ss");
            var lotId = info == null ? string.Empty : (info.LotId ?? string.Empty);

            SetSvValue(Svid.PcbIdOut, pcbId ?? string.Empty);
            SetSvValue(Svid.LaneNoOut, laneNo.ToString());
            SetSvValue(Svid.LotId, lotId);
            SetSvValue(Svid.TactTime, tactTime);
            SetSvValue(Svid.CycleTime, cycleTime);
            SetPcbMesContext(info);
            SendS6F11_PcbUnload(laneNo, pcbId ?? string.Empty, lotId, tactTime, cycleTime, info);
            SendS6F11_EqpStatusChange();
        }

        /// <summary>
        /// 장비 Standby 전환 시 상태 보고와 보류된 바코드 재스캔을 처리한다.
        /// </summary>
        private async void RF_StandbyChanged(object s, bool isStandby)
        {
            await Task.Run(() =>
            {
                SendS6F11_EqpStatusChange();

                Debugs.Get.TsmStandardSecsGem.Info(new { _rf.Pv.IsReflowStandby });
                if (_rf.Pv.IsReflowStandby)
                {
                    RequestPendingRecipeChangeRescan();
                }

                Debugs.Get.TsmStandardSecsGem.Info(new { D6132_B04_IO1604 = _rf.DMemory[(int)DM.D6132_IO_16].IsBitOn(4) });
                if (_rf.Pv.IsReflowStandby && _rf.DMemory[(int)DM.D6132_IO_16].IsBitOn(4))
                {
                    RequestBarcodeRescan(1);
                }
                Debugs.Get.TsmStandardSecsGem.Info(new { D6132_B05_IO1605 = _rf.DMemory[(int)DM.D6132_IO_16].IsBitOn(5) });
                if (_rf.Pv.IsReflowStandby && _rf.DMemory[(int)DM.D6132_IO_16].IsBitOn(5))
                {
                    RequestBarcodeRescan(2);
                }
            });
        }

        /// <summary>
        /// Lane 1 투입 센서가 켜지면 Standby 조건에서 바코드 재스캔을 요청한다.
        /// </summary>
        private async void Ev_IO1604Changed(bool bit)
        {
            await Task.Run(() =>
            {
                if (bit)
                {
                    Debugs.Get.TsmStandardSecsGem.Info(new { _rf.Pv.IsReflowStandby, bit });
                    if (_rf.Pv.IsReflowStandby && bit)
                    {
                        RequestBarcodeRescan(1);
                    }
                }
            });
        }

        /// <summary>
        /// Lane 2 투입 센서가 켜지면 Standby 조건에서 바코드 재스캔을 요청한다.
        /// </summary>
        private async void Ev_IO1605Changed(bool bit)
        {
            await Task.Run(() =>
            {
                if (bit)
                {
                    Debugs.Get.TsmStandardSecsGem.Info(new { _rf.Pv.IsReflowStandby, bit });
                    if (_rf.Pv.IsReflowStandby && bit)
                    {
                        RequestBarcodeRescan(2);
                    }
                }
            });
        }

        /// <summary>
        /// 레시피 변경 후 재스캔이 필요한 Lane을 처리한다.
        /// </summary>
        private void RequestPendingRecipeChangeRescan()
        {
            foreach (var state in _pcbLoadStatesByLane.Values)
            {
                if (!state.RestartRequested)
                    continue;

                state.Reset();
                RequestBarcodeRescan(state.LaneNo);
            }
        }

        /// <summary>
        /// Lane 번호를 Reflow Lane 값으로 변환해 바코드 재스캔을 요청한다.
        /// </summary>
        private void RequestBarcodeRescan(int laneNo)
        {
            var lane = ToReflowLane(laneNo);
            if (!lane.HasValue)
                return;

            Debugs.Get.TsmStandardSecsGem.Info(new { RescanLane = laneNo });
            RescanBarcode?.Invoke(this, lane.Value);
        }

        /// <summary>
        /// 정수 Lane 번호를 장비 Lane 열거형으로 변환한다.
        /// </summary>
        private Lane? ToReflowLane(int laneNo)
        {
            if (laneNo == 1)
                return Lane.Lane1;
            if (laneNo == 2)
                return Lane.Lane2;
            if (laneNo == 3)
                return Lane.Lane3;
            return null;
        }

        private void RF_RtpmPvCooling_SlopeValueChanged(object s, int ch, float slope)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { ch, slope });
            SetRtpmMetricSvid(6400, ch, slope);
        }

        private void RF_RtpmPvCooling_PwiValueChanged(object s, int ch, float pwi)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { ch, pwi });
            SetRtpmMetricSvid(6420, ch, pwi);
        }

        private void RF_RtpmPvPeakTmp_TempValueChanged(object s, int ch, float temp)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { ch, temp });
            SetRtpmMetricSvid(6360, ch, temp);
        }

        private void RF_RtpmPvPeakTmp_PwiValueChanged(object s, int ch, float pwi)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { ch, pwi });
            SetRtpmMetricSvid(6380, ch, pwi);
        }

        private void RF_RtpmPvReflow_TimeValueChanged(object s, int ch, float time)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { ch, time });
            SetRtpmMetricSvid(6320, ch, time);
        }

        private void RF_RtpmPvReflow_PwiValueChanged(object s, int ch, float pwi)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { ch, pwi });
            SetRtpmMetricSvid(6340, ch, pwi);
        }

        private void RF_RtpmPvRampUp_SlopeValueChanged(object s, int ch, float slope)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { ch, slope });
            SetRtpmMetricSvid(6280, ch, slope);
        }

        private void RF_RtpmPvRampUp_PwiValueChanged(object s, int ch, float pwi)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { ch, pwi });
            SetRtpmMetricSvid(6300, ch, pwi);
        }

        private void RF_RtpmPvSoaking_TimeValueChanged(object s, int ch, float time)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { ch, time });
            SetRtpmMetricSvid(6240, ch, time);
        }

        private void RF_RtpmPvSoaking_PwiValueChanged(object s, int ch, float pwi)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { ch, pwi });
            SetRtpmMetricSvid(6260, ch, pwi);
        }

        private void RF_RtpmPvPreheat_SlopeValueChanged(object s, int ch, float slope)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { ch, slope });
            SetRtpmMetricSvid(6200, ch, slope);
        }

        private void RF_RtpmPvPreheat_PwiValueChanged(object s, int ch, float pwi)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { ch, pwi });
            SetRtpmMetricSvid(6220, ch, pwi);
        }

        private void SetRtpmMetricSvid(int baseSvid, int channel, float value)
        {
            if (channel < 0 || channel >= 20)
                return;

            SetSvValue((Svid)(baseSvid + channel), ToF4(value, "0.00"));
        }

        private void RF_RpmsPvChanged(object s, int id, decimal val)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { id, val });

            var svid = ResolveRpmsSvid(id, false);
            if (svid.HasValue)
                SetSvValue(svid.Value, ToU4(val));
        }

        private void RF_RtpmSensorChanged(object s, int id, float val)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { id, val });

            switch (id)
            {
                case 00: SetSvValue(Svid.RtpmPv01, ToF4(val, "0.00")); break;
                case 01: SetSvValue(Svid.RtpmPv02, ToF4(val, "0.00")); break;
                case 02: SetSvValue(Svid.RtpmPv03, ToF4(val, "0.00")); break;
                case 03: SetSvValue(Svid.RtpmPv04, ToF4(val, "0.00")); break;
                case 04: SetSvValue(Svid.RtpmPv05, ToF4(val, "0.00")); break;
                case 05: SetSvValue(Svid.RtpmPv06, ToF4(val, "0.00")); break;
                case 06: SetSvValue(Svid.RtpmPv07, ToF4(val, "0.00")); break;
                case 07: SetSvValue(Svid.RtpmPv08, ToF4(val, "0.00")); break;
                case 08: SetSvValue(Svid.RtpmPv09, ToF4(val, "0.00")); break;
                case 09: SetSvValue(Svid.RtpmPv10, ToF4(val, "0.00")); break;
                case 10: SetSvValue(Svid.RtpmPv11, ToF4(val, "0.00")); break;
                case 11: SetSvValue(Svid.RtpmPv12, ToF4(val, "0.00")); break;
                case 12: SetSvValue(Svid.RtpmPv13, ToF4(val, "0.00")); break;
                case 13: SetSvValue(Svid.RtpmPv14, ToF4(val, "0.00")); break;
                case 14: SetSvValue(Svid.RtpmPv15, ToF4(val, "0.00")); break;
                case 15: SetSvValue(Svid.RtpmPv16, ToF4(val, "0.00")); break;
                case 16: SetSvValue(Svid.RtpmPv17, ToF4(val, "0.00")); break;
                case 17: SetSvValue(Svid.RtpmPv18, ToF4(val, "0.00")); break;
                case 18: SetSvValue(Svid.RtpmPv19, ToF4(val, "0.00")); break;
                case 19: SetSvValue(Svid.RtpmPv20, ToF4(val, "0.00")); break;
            }
        }

        private void RF_RppmPvChanged(object s, int id, float val)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { id, val });

            switch (id)
            {
                case 00: SetSvValue(Svid.RppmPv01, ToU4(val)); break;
                case 01: SetSvValue(Svid.RppmPv02, ToU4(val)); break;
                case 02: SetSvValue(Svid.RppmPv03, ToU4(val)); break;
                case 03: SetSvValue(Svid.RppmPv04, ToU4(val)); break;
                case 04: SetSvValue(Svid.RppmPv05, ToU4(val)); break;
                case 05: SetSvValue(Svid.RppmPv06, ToU4(val)); break;
                case 06: SetSvValue(Svid.RppmPv07, ToU4(val)); break;
                case 07: SetSvValue(Svid.RppmPv08, ToU4(val)); break;
                case 08: SetSvValue(Svid.RppmPv09, ToU4(val)); break;
                case 09: SetSvValue(Svid.RppmPv10, ToU4(val)); break;
                case 10: SetSvValue(Svid.RppmPv11, ToU4(val)); break;
                case 11: SetSvValue(Svid.RppmPv12, ToU4(val)); break;
                case 12: SetSvValue(Svid.RppmPv13, ToU4(val)); break;
                case 13: SetSvValue(Svid.RppmPv14, ToU4(val)); break;
                case 14: SetSvValue(Svid.RppmPv15, ToU4(val)); break;
                case 15: SetSvValue(Svid.RppmPv16, ToU4(val)); break;
            }
        }

        private void RF_AirPvChanged(object s, float pre, float cur)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { pre, cur });

            SetSvValue(Svid.AirPv, ToU4(cur));
        }

        private void RF_CvwPvChanged(object s, int id, decimal pre, decimal cur)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { id, pre, cur });

            switch (id)
            {
                case 0:
                    SetSvValue(Svid.CvwPv1, ToF4(cur, "0.0"));
                    SetSvValue(Svid.RailWidth, ToA(cur, "0.0"));
                    break;
                case 1: SetSvValue(Svid.CvwPv2, ToF4(cur, "0.0")); break;
            }
        }

        private void RF_CvsPvChanged(object s, int id, float pre, float cur)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { id, pre, cur });

            switch (id)
            {
                case 0: SetSvValue(Svid.CvsPv1, ToF4(cur, "0.0")); break;
                case 1: SetSvValue(Svid.CvsPv2, ToF4(cur, "0.0")); break;
            }
        }

        private void RF_BmsPvChanged(object s, int id, float pre, float cur)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { id, pre, cur });

            var svid = ResolveBmsSvid(id, false);
            if (svid.HasValue)
                SetSvValue(svid.Value, ToU4(cur));
        }

        private void RF_TmpPvChanged(object s, int id, float pre, float cur)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { id, pre, cur });

            var svid = ResolveTemperatureSvid(id, false);
            if (svid.HasValue)
                SetSvValue(svid.Value, ToU4(cur));
        }

        private void RF_AirSvChanged(object s, float pre, float cur)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { pre, cur });

            SetSvValue(Svid.AirSv, ToU4(cur));
        }

        private void RF_CvwSvChanged(object s, int id, decimal pre, decimal cur)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { id, pre, cur });

            switch (id)
            {
                case 0: SetSvValue(Svid.CvwSv1, ToF4(cur, "0.0")); break;
                case 1: SetSvValue(Svid.CvwSv2, ToF4(cur, "0.0")); break;
            }
        }

        private void RF_CvsSvChanged(object s, int id, float pre, float cur)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { id, pre, cur });

            switch (id)
            {
                case 0: SetSvValue(Svid.CvsSv1, ToF4(cur, "0.0")); break;
                case 1: SetSvValue(Svid.CvsSv2, ToF4(cur, "0.0")); break;
            }
        }

        private void RF_BmsSvChanged(object s, int id, float pre, float cur)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { id, pre, cur });

            var svid = ResolveBmsSvid(id, true);
            if (svid.HasValue)
                SetSvValue(svid.Value, ToU4(cur));
        }

        private void RF_TmpSvChanged(object s, int id, float pre, float cur)
        {
            Debugs.Get.TsmStandardSecsGemData.Info(new { id, pre, cur });

            var svid = ResolveTemperatureSvid(id, true);
            if (svid.HasValue)
                SetSvValue(svid.Value, ToU4(cur));
        }

        private Svid? ResolveTemperatureSvid(int rfIndex, bool isSv)
        {
            if (rfIndex < 0)
                return null;

            var heatCount = GetSecsGemHeatZoneCount();
            var entryCount = GetSecsGemEntryZoneCount();
            var coolCount = GetSecsGemCoolZoneCount();
            var exitCount = GetSecsGemExitZoneCount();
            var topOnly = _rf.Pv.UseHZTopOnly;

            if (topOnly)
            {
                if (rfIndex < heatCount)
                    return (Svid)((isSv ? 2010 : 2110) + rfIndex);

                rfIndex -= heatCount;
            }
            else
            {
                var heatPhysicalCount = heatCount * 2;
                if (rfIndex < heatPhysicalCount)
                {
                    var zone = rfIndex / 2;
                    var isTop = (rfIndex % 2) == 0;
                    return (Svid)((isSv ? (isTop ? 2010 : 2030) : (isTop ? 2110 : 2130)) + zone);
                }

                rfIndex -= heatPhysicalCount;
            }

            if (entryCount > 0)
            {
                if (rfIndex == 0)
                    return isSv ? Svid.EntranceSv : Svid.EntrancePv;

                rfIndex -= entryCount;
            }

            if (coolCount > 0)
            {
                if (rfIndex >= 0 && rfIndex < coolCount)
                    return (Svid)((isSv ? 2050 : 2150) + rfIndex);

                rfIndex -= coolCount;
            }

            if (exitCount > 0 && rfIndex == 0)
                return isSv ? Svid.ExitSv : Svid.ExitPv;

            return null;
        }

        private int GetSecsGemActiveTemperatureChannelCount()
        {
            var heatCount = GetSecsGemHeatZoneCount();
            var heatPhysicalCount = _rf.Pv.UseHZTopOnly ? heatCount : heatCount * 2;

            return heatPhysicalCount
                + GetSecsGemEntryZoneCount()
                + GetSecsGemCoolZoneCount()
                + GetSecsGemExitZoneCount();
        }

        private int GetSecsGemHeatZoneCount()
        {
            var configured = SafeCount(_rf.Pv.HeatZoneCount);

            if (configured <= 0 || configured > TsmStandardSecsGemPolicy.DefaultHeatZoneCount)
                return TsmStandardSecsGemPolicy.DefaultHeatZoneCount;

            return Math.Min(configured, TsmStandardSecsGemPolicy.MaxHeatZoneCount);
        }

        private int GetSecsGemEntryZoneCount()
        {
            var configured = SafeCount(_rf.Pv.EntrZoneCount);

            if (configured <= 0)
                return TsmStandardSecsGemPolicy.DefaultEntryZoneCount;

            return 1;
        }

        private int GetSecsGemCoolZoneCount()
        {
            var configured = SafeCount(_rf.Pv.CoolZoneCount);

            if (configured <= 0 || configured > TsmStandardSecsGemPolicy.DefaultCoolZoneCount)
                return TsmStandardSecsGemPolicy.DefaultCoolZoneCount;

            return Math.Min(configured, TsmStandardSecsGemPolicy.MaxCoolZoneCount);
        }

        private int GetSecsGemExitZoneCount()
        {
            var configured = SafeCount(_rf.Pv.ExitZoneCount);

            if (configured <= 0)
                return TsmStandardSecsGemPolicy.DefaultExitZoneCount;

            return 1;
        }

        private int SafeCount(int value)
        {
            return value < 0 ? 0 : value;
        }

        private void InitializePcbCountCache()
        {
            CopyCounts(ref _lastInCountByLane, _rf.Pv.InCountOfLanes);
            CopyCounts(ref _lastOutCountByLane, _rf.Pv.OutCountOfLanes);
        }

        private void EnsurePcbCorrelationInitialized()
        {
            lock (_pcbCorrelationInitializationSync)
            {
                if (_pcbCorrelationInitialized)
                    return;

                SeedCurrentLoadedPcbs();
                _pcbCorrelationInitialized = true;
            }
        }

        private void SeedCurrentLoadedPcbs()
        {
            for (var laneIndex = 0; laneIndex < TsmStandardSecsGemPolicy.LaneCount; laneIndex++)
            {
                var pcbs = _rf.GetLoadedPCBList((Lane)(1 << laneIndex));
                if (pcbs == null)
                    continue;

                foreach (var pcb in pcbs.Where(x => x != null).OrderBy(x => x.LoadedTime))
                {
                    if (_pcbReportMode == PcbReportMode.PcbIdRequired)
                        _pcbEventCorrelation.SeedLoaded(pcb, GetPcbId(pcb));
                    else
                        _pcbCycleTimeTracker.SeedLoaded(pcb);
                }
            }
        }

        private void ObserveCurrentLoadedPcbsForCatchup()
        {
            if (_pcbReportMode != PcbReportMode.PcbIdRequired)
                return;

            for (var laneIndex = 0; laneIndex < TsmStandardSecsGemPolicy.LaneCount; laneIndex++)
            {
                var pcbs = _rf.GetLoadedPCBList((Lane)(1 << laneIndex));
                if (pcbs == null)
                    continue;

                foreach (var pcb in pcbs.Where(x => x != null).OrderBy(x => x.LoadedTime))
                {
                    var pcbId = GetPcbId(pcb);
                    ProcessPcbCorrelationBatch(_pcbEventCorrelation.ObserveLoaded(pcb, pcbId), "PCB restart catch-up");
                    ConsumePublishedLatestPcbIdentity(pcb.LaneNo, pcbId);
                }
            }
        }

        private bool HasPcbCounterDecreased()
        {
            var currentIn = _rf.Pv.InCountOfLanes;
            var currentOut = _rf.Pv.OutCountOfLanes;
            for (var i = 0; i < TsmStandardSecsGemPolicy.LaneCount; i++)
            {
                if ((currentIn != null && i < currentIn.Length && currentIn[i] < GetCount(_lastInCountByLane, i)) ||
                    (currentOut != null && i < currentOut.Length && currentOut[i] < GetCount(_lastOutCountByLane, i)))
                    return true;
            }
            return false;
        }

        private void SetSVValue_PcbCounts()
        {
            var inCounts = _rf.Pv.InCountOfLanes;
            var outCounts = _rf.Pv.OutCountOfLanes;

            SetSvValue(Svid.PcbIncount1, GetCount(inCounts, 0).ToString());
            SetSvValue(Svid.PcbIncount2, GetCount(inCounts, 1).ToString());
            SetSvValue(Svid.PcbIncount3, GetCount(inCounts, 2).ToString());
            SetSvValue(Svid.PcbOutcount1, GetCount(outCounts, 0).ToString());
            SetSvValue(Svid.PcbOutcount2, GetCount(outCounts, 1).ToString());
            SetSvValue(Svid.PcbOutcount3, GetCount(outCounts, 2).ToString());
        }

        internal static IEnumerable<KeyValuePair<int, int>> GetLaneCountChanges(int[] previous, int[] current, int laneCount)
        {
            if (current == null)
                yield break;

            var len = Math.Min(current.Length, laneCount);
            for (var i = 0; i < len; i++)
            {
                var oldValue = GetCount(previous, i);
                var delta = current[i] - oldValue;
                if (delta != 0)
                    yield return new KeyValuePair<int, int>(i + 1, delta);
            }
        }

        private static int GetCount(int[] counts, int idx)
        {
            if (counts == null || idx < 0 || idx >= counts.Length)
                return 0;
            return counts[idx];
        }

        private void CopyCounts(ref int[] destination, int[] source)
        {
            destination = source == null ? new int[0] : source.ToArray();
        }

        private PcbLoadConfirmInfo GetPcbLoadConfirmInfo(PCBInfo pcb)
        {
            return pcb == null ? null : pcb.BoardInfo as PcbLoadConfirmInfo;
        }

        private string GetPcbId(PCBInfo pcb)
        {
            if (pcb == null)
                return string.Empty;

            var confirm = pcb.BoardInfo as PcbLoadConfirmInfo;
            if (confirm != null && !string.IsNullOrEmpty(confirm.PcbId))
                return PcbEventCorrelation.NormalizePcbId(confirm.PcbId);

            var barcodeInfo = pcb.BoardInfo as BarcodeInfo;
            if (barcodeInfo != null && !string.IsNullOrEmpty(barcodeInfo.Barcode))
                return PcbEventCorrelation.NormalizePcbId(barcodeInfo.Barcode);

            if (!string.IsNullOrEmpty(pcb.Barcode))
                return PcbEventCorrelation.NormalizePcbId(pcb.Barcode);

            return string.Empty;
        }

        private void SetPcbMesContext(PcbLoadConfirmInfo info)
        {
            SetSvValue(Svid.LotId, info == null ? string.Empty : (info.LotId ?? string.Empty));
            SetSvValue(Svid.OperId, info == null ? string.Empty : (info.OperId ?? string.Empty));
            SetSvValue(Svid.ProdId, info == null ? string.Empty : (info.ProdId ?? string.Empty));
            SetSvValue(Svid.ProdName, string.Empty);

            if (info != null && !string.IsNullOrEmpty(info.RecipeName))
            {
                SetSvValue(Svid.CurrentRecipeId, info.RecipeName);
                SetSvValue(Svid.CurrentJobName, info.RecipeName);
            }
        }

        private decimal GetLaneCvw(int laneNo)
        {
            var idx = laneNo - 1;
            if (_rf.Pv.CvwPvs == null || idx < 0 || idx >= _rf.Pv.CvwPvs.Length)
                return 0;
            return _rf.Pv.CvwPvs[idx];
        }

    }
}
