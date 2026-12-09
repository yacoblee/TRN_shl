using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LgitClient
{
    public partial class LotDeleteForm : Form
    {
        private LotInfo _lotInfo;
        private bool _byHost;

        public LotDeleteForm(LotInfo lotInfo, bool byHost)
        {
            InitializeComponent();
            TopMost = true;
            StartPosition = FormStartPosition.CenterScreen;

            _lotInfo = lotInfo;
            _byHost = byHost;

            var sb = new StringBuilder();

            sb.AppendLine($"Lot ID                    = {lotInfo.LotId}");
            sb.AppendLine($"Lot Running Type          = {lotInfo.LotRunningType}");
            sb.AppendLine($"Product ID                = {lotInfo.ProductId}");
            sb.AppendLine($"Recipe ID                 = {lotInfo.RecipeId}");
            sb.AppendLine($"Process ID                = {lotInfo.ProcessId}");
            sb.AppendLine($"Process Seq               = {lotInfo.ProcessSeq}");
            sb.AppendLine($"Total Qty                 = {lotInfo.TotalQty}");
            sb.AppendLine($"Processing Qty            = {lotInfo.ProcessingQty}");
            sb.AppendLine($"Start Order               = {lotInfo.StartOrder}");
            sb.AppendLine($"Start Flag                = {lotInfo.StartFlag}");
            sb.AppendLine($"User Lot Confirmed Result = {lotInfo.UserLotConfirmedResult}");
            sb.AppendLine($"Delete Order              = {(byHost ? 1 : 2)}");

            lblLotInfoDisplay.Text = sb.ToString();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            _lotInfo.DeleteOrder = (byte)(_byHost ? 1 : 2);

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
