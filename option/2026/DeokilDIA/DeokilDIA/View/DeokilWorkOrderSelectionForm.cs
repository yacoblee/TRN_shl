using DeokilDIA.Model;
using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeokilDIA.View
{
    // Shown only when a complete vendor-supplied work-order protocol has been
    // enabled.  No local work order or recipe fixture is ever added here.
    public sealed class DeokilWorkOrderSelectionForm : Form
    {
        private readonly DeokilMesModel _mes;
        private readonly ComboBox _workOrderComboBox;
        private readonly Label _statusLabel;
        private readonly Button _confirmButton;
        private readonly Button _cancelButton;
        private bool _pending;

        public DeokilMesWorkOrderInfo SelectedWorkOrder { get; private set; }
        public string FailureMessage { get; private set; } = "";

        public DeokilWorkOrderSelectionForm(DeokilMesModel mes)
        {
            _mes = mes ?? throw new ArgumentNullException(nameof(mes));
            Text = "Deokil DIMES Work Order Selection";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(590, 236);
            Font = new Font("맑은 고딕", 10F);

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 2, RowCount = 4 };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));

            var instruction = new Label
            {
                Dock = DockStyle.Fill,
                AutoSize = false,
                Text = "Select a MES work order. After acknowledgment, select a local recipe in the TRN recipe dialog.",
                TextAlign = ContentAlignment.MiddleLeft
            };
            root.Controls.Add(instruction, 0, 0);
            root.SetColumnSpan(instruction, 2);

            root.Controls.Add(new Label { Dock = DockStyle.Fill, Text = "Work Order", TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
            _workOrderComboBox = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = nameof(DeokilMesWorkOrderInfo.DisplayText) };
            root.Controls.Add(_workOrderComboBox, 1, 1);
            root.Controls.Add(new Label { Dock = DockStyle.Fill, Text = "Status", TextAlign = ContentAlignment.MiddleLeft }, 0, 2);
            _statusLabel = new Label { Dock = DockStyle.Fill, Text = "Waiting to load MES work orders", TextAlign = ContentAlignment.MiddleLeft };
            root.Controls.Add(_statusLabel, 1, 2);

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            _confirmButton = new Button { Text = "Select Work Order", Size = new Size(120, 32) };
            _confirmButton.Click += ConfirmButton_Click;
            _cancelButton = new Button { Text = "Cancel", Size = new Size(90, 32), DialogResult = DialogResult.Cancel };
            _cancelButton.Click += (s, e) => FailureMessage = "Work order selection canceled by the operator.";
            buttons.Controls.Add(_confirmButton);
            buttons.Controls.Add(_cancelButton);
            root.Controls.Add(buttons, 0, 3);
            root.SetColumnSpan(buttons, 2);
            Controls.Add(root);
            Shown += DeokilWorkOrderSelectionForm_Shown;
        }

        private async void DeokilWorkOrderSelectionForm_Shown(object sender, EventArgs e)
        {
            Shown -= DeokilWorkOrderSelectionForm_Shown;
            await LoadWorkOrdersAsync();
        }
        private async Task LoadWorkOrdersAsync()
        {
            SetPending(true, "Loading DIMES work orders");
            try
            {
                DeokilMesWorkflowResponse response = await _mes.RequestWorkOrderListAsync();
                if (IsDisposed || Disposing) { return; }
                if (response == null || !response.IsSuccess)
                {
                    FailureMessage = response?.Message ?? "No DIMES work order list response.";
                    _statusLabel.ForeColor = Color.Crimson;
                    _statusLabel.Text = FailureMessage;
                    return;
                }
                var workOrders = _mes.ParseWorkOrderRows(response).OrderBy(item => item.WorkOrderId).ToList();
                foreach (DeokilMesWorkOrderInfo workOrder in workOrders) { _workOrderComboBox.Items.Add(workOrder); }
                if (workOrders.Count == 0)
                {
                    FailureMessage = "No selectable work orders in the MES response.";
                    _statusLabel.ForeColor = Color.Crimson;
                    _statusLabel.Text = FailureMessage;
                    return;
                }
                _statusLabel.ForeColor = Color.DarkSlateGray;
                _statusLabel.Text = "Select a work order.";
            }
            catch (Exception ex)
            {
                FailureMessage = "DIMES work order list error: " + ex.Message;
                _statusLabel.ForeColor = Color.Crimson;
                _statusLabel.Text = FailureMessage;
            }
            finally { if (!IsDisposed && !Disposing) { SetPending(false, null); } }
        }
        private async void ConfirmButton_Click(object sender, EventArgs e)
        {
            if (_pending) { return; }
            var workOrder = _workOrderComboBox.SelectedItem as DeokilMesWorkOrderInfo;
            if (workOrder == null) { _statusLabel.Text = "Select a work order."; return; }
            SetPending(true, "Selecting MES work order");
            try
            {
                DeokilMesWorkflowResponse response = await _mes.SelectWorkOrderAsync(workOrder);
                if (IsDisposed || Disposing) { return; }
                if (response == null || !response.IsSuccess)
                {
                    FailureMessage = response?.Message ?? "DIMES work order selection failed.";
                    _statusLabel.ForeColor = Color.Crimson;
                    _statusLabel.Text = FailureMessage;
                    return;
                }
                SelectedWorkOrder = workOrder;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                FailureMessage = "DIMES work order selection error: " + ex.Message;
                _statusLabel.ForeColor = Color.Crimson;
                _statusLabel.Text = FailureMessage;
            }
            finally { if (!IsDisposed) { SetPending(false, null); } }
        }
        private void SetPending(bool pending, string status)
        {
            _pending = pending;
            _workOrderComboBox.Enabled = !pending;
            _confirmButton.Enabled = !pending;
            _cancelButton.Enabled = !pending;
            if (status != null) { _statusLabel.Text = status; _statusLabel.ForeColor = Color.DarkOrange; }
            UseWaitCursor = pending;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_pending && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                _statusLabel.ForeColor = Color.DarkOrange;
                _statusLabel.Text = "Waiting for DIMES. Cancel is available after processing completes.";
                return;
            }

            if (DialogResult != DialogResult.OK && string.IsNullOrWhiteSpace(FailureMessage))
            {
                FailureMessage = "Work order selection canceled by the operator.";
            }
            base.OnFormClosing(e);
        }
    }
}
