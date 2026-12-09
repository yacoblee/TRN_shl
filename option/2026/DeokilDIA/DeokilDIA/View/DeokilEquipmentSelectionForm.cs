using DeokilDIA.Model;
using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeokilDIA.View
{
    public sealed class DeokilEquipmentSelectionForm : Form
    {
        private readonly DeokilMesModel _mes;
        private readonly ComboBox _equipmentComboBox;
        private readonly Label _statusLabel;
        private readonly Button _confirmButton;
        private readonly Button _cancelButton;
        private readonly bool _useDynamicMesEquipmentSelection;
        private bool _verificationPending;

        public string SelectedEquipmentId { get; private set; } = "";
        public string FailureMessage { get; private set; } = "";

        public DeokilEquipmentSelectionForm(DeokilMesModel mes)
        {
            _mes = mes ?? throw new ArgumentNullException(nameof(mes));
            _useDynamicMesEquipmentSelection = _mes.WorkflowState.DynamicEquipmentSelection.IsConfigured;

            Text = "Deokil DIMES Equipment Selection";
            Name = "DeokilEquipmentSelectionForm";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(620, 330);
            Font = new Font("맑은 고딕", 10F, FontStyle.Regular, GraphicsUnit.Point, 129);
            AutoScaleMode = AutoScaleMode.Font;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(20)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));

            var instructionLabel = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Text = _useDynamicMesEquipmentSelection
                    ? "Select a Reflow from the MES equipment list. Login completes after selection acknowledgment and TR95001 verification."
                    : "MES login response received. Select an approved Reflow.\r\n" +
                      "Login completes after TR95001 equipment verification.",
                TextAlign = ContentAlignment.MiddleLeft
            };
            root.Controls.Add(instructionLabel, 0, 0);

            var fields = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                Margin = new Padding(0),
                Padding = new Padding(0, 6, 0, 6)
            };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

            fields.Controls.Add(CreateFieldLabel("Operator"), 0, 0);
            fields.Controls.Add(CreateValueLabel(
                $"{_mes.LoginEmployeeId} {_mes.LoginEmployeeName}".Trim()), 1, 0);
            fields.Controls.Add(CreateFieldLabel("Approved Reflow"), 0, 1);

            _equipmentComboBox = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = nameof(DeokilMesEquipmentInfo.DisplayText),
                Margin = new Padding(3, 5, 3, 5)
            };
            foreach (DeokilMesEquipmentInfo equipment in (_useDynamicMesEquipmentSelection
                ? _mes.EquipmentList : _mes.RegisteredEquipmentList)
                .OrderBy(item => item.EquipmentId, StringComparer.OrdinalIgnoreCase))
            {
                _equipmentComboBox.Items.Add(equipment);
            }
            SelectConfiguredEquipment();
            fields.Controls.Add(_equipmentComboBox, 1, 1);

            fields.Controls.Add(CreateFieldLabel("Verification Status"), 0, 2);
            _statusLabel = CreateValueLabel("Select equipment, then click Verify.");
            _statusLabel.ForeColor = Color.DarkSlateGray;
            fields.Controls.Add(_statusLabel, 1, 2);
            root.Controls.Add(fields, 0, 1);

            var cautionLabel = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                ForeColor = Color.Maroon,
                Text = "Equipment verification is required to complete login and start production.",
                TextAlign = ContentAlignment.MiddleLeft
            };
            root.Controls.Add(cautionLabel, 0, 2);

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 5, 0, 0)
            };
            _confirmButton = new Button
            {
                Text = "Verify",
                AutoSize = false,
                Size = new Size(116, 34),
                Margin = new Padding(8, 0, 0, 0)
            };
            _confirmButton.Click += ConfirmButton_Click;
            _cancelButton = new Button
            {
                Text = "Cancel Login",
                AutoSize = false,
                Size = new Size(116, 34),
                DialogResult = DialogResult.Cancel,
                Margin = new Padding(8, 0, 0, 0)
            };
            _cancelButton.Click += CancelButton_Click;
            buttons.Controls.Add(_confirmButton);
            buttons.Controls.Add(_cancelButton);
            root.Controls.Add(buttons, 0, 3);

            Controls.Add(root);
            AcceptButton = _confirmButton;
            CancelButton = _cancelButton;
            if (_useDynamicMesEquipmentSelection) { Shown += DeokilEquipmentSelectionForm_Shown; }
        }

        private async void DeokilEquipmentSelectionForm_Shown(object sender, EventArgs e)
        {
            Shown -= DeokilEquipmentSelectionForm_Shown;
            _verificationPending = true;
            SetControlsEnabled(false);
            _statusLabel.ForeColor = Color.DarkOrange;
            _statusLabel.Text = "Loading DIMES equipment list";
            try
            {
                DeokilMesWorkflowResponse response = await _mes.RequestDynamicEquipmentListAsync();
                if (response == null || !response.IsSuccess)
                {
                    FailureMessage = response?.Message ?? "No DIMES equipment list response.";
                    _statusLabel.ForeColor = Color.Crimson;
                    _statusLabel.Text = FailureMessage;
                    return;
                }

                _equipmentComboBox.Items.Clear();
                foreach (DeokilMesEquipmentInfo equipment in _mes.EquipmentList
                    .OrderBy(item => item.EquipmentId, StringComparer.OrdinalIgnoreCase))
                {
                    _equipmentComboBox.Items.Add(equipment);
                }
                SelectConfiguredEquipment();
                _statusLabel.ForeColor = Color.DarkSlateGray;
                _statusLabel.Text = "Equipment list loaded. Select equipment.";
            }
            catch (Exception ex)
            {
                FailureMessage = "DIMES equipment list error: " + ex.Message;
                _statusLabel.ForeColor = Color.Crimson;
                _statusLabel.Text = FailureMessage;
            }
            finally
            {
                _verificationPending = false;
                if (!IsDisposed) { SetControlsEnabled(true); }
            }
        }

        private static Label CreateFieldLabel(string text)
        {
            return new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Font = new Font("맑은 고딕", 10F, FontStyle.Bold, GraphicsUnit.Point, 129),
                Text = text,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private void SelectConfiguredEquipment()
        {
            _equipmentComboBox.SelectedIndex = -1;
            string configuredEquipmentId = (_mes.EquipmentId ?? "").Trim();
            if (configuredEquipmentId.Length == 0) { return; }

            for (int index = 0; index < _equipmentComboBox.Items.Count; index++)
            {
                DeokilMesEquipmentInfo equipment = _equipmentComboBox.Items[index] as DeokilMesEquipmentInfo;
                if (equipment != null && string.Equals(equipment.EquipmentId, configuredEquipmentId,
                    StringComparison.OrdinalIgnoreCase))
                {
                    _equipmentComboBox.SelectedIndex = index;
                    return;
                }
            }
        }

        private static Label CreateValueLabel(string text)
        {
            return new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Text = text ?? "",
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private async void ConfirmButton_Click(object sender, EventArgs e)
        {
            if (_verificationPending) { return; }

            DeokilMesEquipmentInfo selectedEquipment = _equipmentComboBox.SelectedItem as DeokilMesEquipmentInfo;
            if (selectedEquipment == null)
            {
                _statusLabel.ForeColor = Color.Crimson;
                _statusLabel.Text = "Select an approved Reflow.";
                return;
            }

            _verificationPending = true;
            SetControlsEnabled(false);
            _statusLabel.ForeColor = Color.DarkOrange;
            _statusLabel.Text = $"Verifying DIMES TR95001: {selectedEquipment.EquipmentId}";

            DeokilEquipmentVerificationResult result = null;
            try
            {
                if (_useDynamicMesEquipmentSelection)
                {
                    DeokilMesWorkflowResponse response = await _mes.SelectDynamicEquipmentAsync(selectedEquipment.EquipmentId);
                    result = response != null && response.IsSuccess && _mes.IsEquipmentVerified
                        ? new DeokilEquipmentVerificationResult
                        {
                            EquipmentId = selectedEquipment.EquipmentId,
                            IsVerified = true,
                            Message = response.Message
                        }
                        : new DeokilEquipmentVerificationResult
                        {
                            EquipmentId = selectedEquipment.EquipmentId,
                            RequiresReconnect = response != null && response.RequiresReconnect,
                            Message = response?.Message ?? "No DIMES equipment selection response."
                        };
                }
                else { result = await _mes.VerifyEquipmentAsync(selectedEquipment.EquipmentId); }
            }
            catch (Exception ex)
            {
                result = new DeokilEquipmentVerificationResult
                {
                    EquipmentId = selectedEquipment.EquipmentId,
                    Message = $"Equipment verification error: {ex.Message}"
                };
            }
            finally
            {
                _verificationPending = false;
                if (!IsDisposed) { SetControlsEnabled(true); }
            }

            if (IsDisposed) { return; }

            if (result != null && result.IsVerified && _mes.IsEquipmentVerified &&
                string.Equals(_mes.EquipmentId, selectedEquipment.EquipmentId,
                    StringComparison.OrdinalIgnoreCase))
            {
                SelectedEquipmentId = selectedEquipment.EquipmentId;
                FailureMessage = "";
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            FailureMessage = result == null || string.IsNullOrWhiteSpace(result.Message)
                ? "DIMES equipment verification is incomplete."
                : result.Message;
            if (result != null && result.IsVerified && !_mes.IsEquipmentVerified)
            {
                FailureMessage = "MES connection or login readiness was lost after the equipment response.";
            }

            _statusLabel.ForeColor = Color.Crimson;
            _statusLabel.Text = FailureMessage;
            MessageBox.Show(this, FailureMessage, "Deokil DIMES Equipment Verification Failed",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            DialogResult = DialogResult.Abort;
            Close();
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            FailureMessage = "Equipment selection canceled by the operator.";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_verificationPending && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                _statusLabel.ForeColor = Color.DarkOrange;
                _statusLabel.Text = "Waiting for DIMES. Login status will be determined after verification.";
                return;
            }

            if (DialogResult != DialogResult.OK && string.IsNullOrWhiteSpace(FailureMessage))
            {
                FailureMessage = "Equipment selection canceled by the operator.";
            }
            base.OnFormClosing(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _confirmButton.Click -= ConfirmButton_Click;
                _cancelButton.Click -= CancelButton_Click;
                Shown -= DeokilEquipmentSelectionForm_Shown;
            }
            base.Dispose(disposing);
        }

        private void SetControlsEnabled(bool enabled)
        {
            _equipmentComboBox.Enabled = enabled;
            _confirmButton.Enabled = enabled;
            _cancelButton.Enabled = enabled;
            UseWaitCursor = !enabled;
        }
    }
}
