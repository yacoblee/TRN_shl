using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net.Sockets;

namespace TSM_Reflow.STF
{
	public partial class Form_STF : Form
	{
		private Main main = null;

		public Form_STF(Main main)
		{
			InitializeComponent();

			this.main = main;

			NotifyToView();
		}

		private void NotifyToView()
		{
			UI_TXT_SERVER_STF.Text = PREF.Get()._IpSTF == null ? "192.168.32.137" : PREF.Get()._IpSTF;
			UI_TXT_PORT.Text = PREF.Get()._PortSTF <= 0 ? "7301" : PREF.Get()._PortSTF.ToString();

			uiGrp_BarcodeSystem.Visible = uiChk_BARCODE_SYSTEM.Checked = PREF.Get().m_IsBarcodeSystemUse;

			switch (PREF.Get().m_TypeOfBarcodeSystem)
			{
				case (int)PREF.BARCODE_TYPE.PLC:
					uiRdo_PlcCheck.Checked = true;
					break;
				case (int)PREF.BARCODE_TYPE.NETWORK:
					uiRdo_UseNetworkCheck.Checked = true;
					break;
				default:
					break;
			}
		}

		private void UI_BTN_APPLY_Click( object sender, EventArgs e )
		{
			PREF.Get()._IpSTF = UI_TXT_SERVER_STF.Text;
			PREF.Get()._PortSTF = Convert.ToInt32( UI_TXT_PORT.Text );

			// Using type of the barcode system
			if (uiChk_BARCODE_SYSTEM.Checked == true) {
				PREF.Get().m_IsBarcodeSystemUse = true;
				PREF.Get().m_TypeOfBarcodeSystem = (uiRdo_PlcCheck.Checked == true) ? (int) PREF.BARCODE_TYPE.PLC : (int) PREF.BARCODE_TYPE.NETWORK;
			} else {
				PREF.Get().m_IsBarcodeSystemUse = false;
				PREF.Get().m_TypeOfBarcodeSystem = (int) PREF.BARCODE_TYPE.NONE;
			}

			this.DialogResult = DialogResult.OK;
			this.Close();
		}

		private void UI_TXT_PORT_KeyPress( object sender, KeyPressEventArgs e )
		{
			if (!(char.IsDigit( e.KeyChar ) || e.KeyChar == Convert.ToChar( Keys.Back )))
			{
				e.Handled = true;
			}
		}

		private void UI_BTN_CANCEL_Click( object sender, EventArgs e )
		{
			this.Close();
			this.Dispose();
		}

		private void uiRdo_PlcCheck_CheckedChanged( object sender, EventArgs e )
		{
// 			if (uiRdo_PlcCheck.Checked == true) {
// 				uiRdo_UseNetworkCheck.Checked = false;
// 			}
		}

		private void uiRdo_UseNetworkCheck_CheckedChanged( object sender, EventArgs e )
		{
// 			if (uiRdo_UseNetworkCheck.Checked == true) {
// 				uiRdo_PlcCheck.Checked = false;
// 			}
		}

		private void uiChk_BARCODE_SYSTEM_CheckedChanged( object sender, EventArgs e )
		{
			uiGrp_BarcodeSystem.Visible = uiChk_BARCODE_SYSTEM.Checked ? true : false;
		}
	}
}
