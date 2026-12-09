using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using TsmReference;

namespace TsmStandardSecsGem.UI
{
    public partial class AlarmDownPolicyDialog : Form
    {
        private readonly IRF _rf;
        private readonly HashSet<int> _additionalAlarmIds;
        private AlarmSnapshot[] _alarmSnapshots = new AlarmSnapshot[0];

        public bool IncludeLevel1 { get; private set; }

        public bool IncludeLevel2 { get; private set; }

        public int[] AdditionalAlarmIds { get; private set; }

        public AlarmDownPolicyDialog(
            IRF rf,
            bool includeLevel1,
            bool includeLevel2,
            IEnumerable<int> additionalAlarmIds)
        {
            _rf = rf;
            _additionalAlarmIds = new HashSet<int>(
                TsmStandardDownAlarmPolicy.NormalizeAdditionalAlarmIds(additionalAlarmIds));

            InitializeComponent();
            ApplyLanguage();

            chkLevel1.Checked = includeLevel1;
            chkLevel2.Checked = includeLevel2;
            chkLevel3.Checked = true;
            chkLevel4.Checked = true;
            ShowInTaskbar = false;
        }

        private void ApplyLanguage()
        {
            Text = L("DownAlarmDialogTitle", "Equipment DOWN Alarm Policy");
            lblDescription.Text = L(
                "DownAlarmDescription",
                "MMI Level 3 and Level 4 alarms always report equipment DOWN. Optional levels and selected source alarm IDs are additive.");
            lblLevels.Text = L("DownAlarmLevels", "DOWN alarm levels");
            chkLevel1.Text = L("DownAlarmLevel1", "Level 1 (optional)");
            chkLevel2.Text = L("DownAlarmLevel2", "Level 2 (optional)");
            chkLevel3.Text = L("DownAlarmLevel3", "Level 3 (fixed)");
            chkLevel4.Text = L("DownAlarmLevel4", "Level 4 (fixed)");
            lblFilter.Text = L("DownAlarmFilter", "Filter");
            btnRefresh.Text = L("DownAlarmRefresh", "Refresh");
            btnOK.Text = L("SettingsButtonOK", "OK");
            btnCancel.Text = L("SettingsButtonCancel", "Cancel");
            colAdditionalDown.HeaderText = L("DownAlarmAdditionalColumn", "Additional DOWN");
            colAlarmId.HeaderText = L("DownAlarmIdColumn", "ID");
            colAlarmText.HeaderText = L("DownAlarmTextColumn", "MMI Alarm Text");
            colMmiLevel.HeaderText = L("DownAlarmLevelColumn", "MMI Level");
            colActive.HeaderText = L("DownAlarmActiveColumn", "Active");
            colEffectiveRule.HeaderText = L("DownAlarmRuleColumn", "Effective DOWN Rule");
        }

        private static string L(string key, string fallback)
        {
            var value = Langs.ResourceManager.GetString(key, Langs.Culture);
            return string.IsNullOrEmpty(value) ? fallback : value;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            RefreshAlarmSnapshots();
        }

        private void RefreshAlarmSnapshots()
        {
            try
            {
                _alarmSnapshots = _rf == null
                    ? new AlarmSnapshot[0]
                    : (_rf.GetAlarmSnapshots() ?? new AlarmSnapshot[0]);
            }
            catch (Exception ex)
            {
                Debugs.Get.TsmStandardSecsGem.Error(ex);
                _alarmSnapshots = new AlarmSnapshot[0];
            }

            RebuildAlarmGrid();
        }

        private void RebuildAlarmGrid()
        {
            var filter = (txtFilter.Text ?? string.Empty).Trim();
            var alarmById = _alarmSnapshots
                .GroupBy(item => item.ID)
                .ToDictionary(group => group.Key, group => group.First());

            foreach (var missingId in _additionalAlarmIds.Where(id => !alarmById.ContainsKey(id)).ToArray())
            {
                alarmById[missingId] = new AlarmSnapshot
                {
                    ID = missingId,
                    Title = "(not present in current MMI alarm list)",
                    Level = ALARM_LEVEL.DISABLE,
                    IsActive = false,
                };
            }

            var rows = alarmById.Values
                .Where(item => MatchesFilter(item, filter))
                .OrderBy(item => item.ID)
                .ToArray();

            gridAlarms.Rows.Clear();
            foreach (var alarm in rows)
            {
                var rowIndex = gridAlarms.Rows.Add(
                    _additionalAlarmIds.Contains(alarm.ID),
                    alarm.ID,
                    alarm.Title ?? string.Empty,
                    alarm.Level.ToString(),
                    alarm.IsActive ? "ON" : string.Empty,
                    GetEffectiveRule(alarm));

                var row = gridAlarms.Rows[rowIndex];
                row.Tag = alarm;

                if (TsmStandardDownAlarmPolicy.IsDefaultDownLevel(alarm.Level))
                {
                    row.Cells[colAdditionalDown.Index].ReadOnly = true;
                    row.Cells[colAdditionalDown.Index].Style.BackColor = System.Drawing.SystemColors.Control;
                }
            }

            lblCount.Text = string.Format(
                L("DownAlarmCount", "{0} / {1} alarms"),
                rows.Length,
                alarmById.Count);
        }

        private static bool MatchesFilter(AlarmSnapshot alarm, string filter)
        {
            if (string.IsNullOrEmpty(filter))
                return true;

            return alarm.ID.ToString().IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0
                || (alarm.Title ?? string.Empty).IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0
                || alarm.Level.ToString().IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private string GetEffectiveRule(AlarmSnapshot alarm)
        {
            if (TsmStandardDownAlarmPolicy.IsDefaultDownLevel(alarm.Level))
                return string.Format(L("DownAlarmRuleDefault", "Default {0}"), alarm.Level);

            if (chkLevel1.Checked && alarm.Level == ALARM_LEVEL.LV1)
                return L("DownAlarmRuleLevel1", "Optional LV1");

            if (chkLevel2.Checked && alarm.Level == ALARM_LEVEL.LV2)
                return L("DownAlarmRuleLevel2", "Optional LV2");

            if (_additionalAlarmIds.Contains(alarm.ID))
                return L("DownAlarmRuleSelectedId", "Selected ID");

            return string.Empty;
        }

        private void RefreshEffectiveRules()
        {
            foreach (DataGridViewRow row in gridAlarms.Rows)
            {
                var alarm = row.Tag as AlarmSnapshot;
                if (alarm != null)
                    row.Cells[colEffectiveRule.Index].Value = GetEffectiveRule(alarm);
            }
        }

        private void SaveVisibleSelections()
        {
            foreach (DataGridViewRow row in gridAlarms.Rows)
            {
                var alarm = row.Tag as AlarmSnapshot;
                if (alarm == null)
                    continue;

                var selected = Convert.ToBoolean(row.Cells[colAdditionalDown.Index].Value ?? false);
                if (selected)
                    _additionalAlarmIds.Add(alarm.ID);
                else
                    _additionalAlarmIds.Remove(alarm.ID);
            }
        }

        private void gridAlarms_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gridAlarms.IsCurrentCellDirty)
                gridAlarms.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void gridAlarms_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colAdditionalDown.Index)
                return;

            var row = gridAlarms.Rows[e.RowIndex];
            var alarm = row.Tag as AlarmSnapshot;
            if (alarm == null)
                return;

            var selected = Convert.ToBoolean(row.Cells[colAdditionalDown.Index].Value ?? false);
            if (selected)
                _additionalAlarmIds.Add(alarm.ID);
            else
                _additionalAlarmIds.Remove(alarm.ID);

            row.Cells[colEffectiveRule.Index].Value = GetEffectiveRule(alarm);
        }

        private void chkOptionalLevel_CheckedChanged(object sender, EventArgs e)
        {
            RefreshEffectiveRules();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            SaveVisibleSelections();
            RebuildAlarmGrid();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            SaveVisibleSelections();
            RefreshAlarmSnapshots();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            SaveVisibleSelections();
            IncludeLevel1 = chkLevel1.Checked;
            IncludeLevel2 = chkLevel2.Checked;
            AdditionalAlarmIds = TsmStandardDownAlarmPolicy.NormalizeAdditionalAlarmIds(_additionalAlarmIds);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
