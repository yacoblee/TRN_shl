using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TSM_Reflow.GEM {
  public partial class TerminalMSG : Form {
    public GEM m_fGem;
    private int fontSize = 15;
    private Main main;

    public TerminalMSG(GEM m_fGem, Main main) {
      InitializeComponent();
      this.m_fGem = m_fGem;
      this.main = main;
    }

    public void SetText(string strMessage) {
      textError.Text = strMessage;
      this.ShowDialog();
    }

    public void SetFontSize(int size) {
      if (size >= 10) {
        fontSize = size;
      }
      this.textError.Font = new System.Drawing.Font("맑은 고딕", fontSize, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
    }

    private void buttonClose_Click(object sender, EventArgs e) {
      PREF.Get().SetSECSGEMMessageDialogFontSize = fontSize;
      PREF.Get().SetSECSGEMMessageDialogSize = this.Size;
      PREF.Get().SetSECSGEMMessageDialogLoction = this.Location;
      this.Hide();
    }

    private void button2_Click(object sender, EventArgs e) {
      if (fontSize >= 10) {
        fontSize -= 4;
        this.textError.Font = new System.Drawing.Font("맑은 고딕", fontSize, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      }
    }

    private void button1_Click(object sender, EventArgs e) {
      if (fontSize <= 150) {
        fontSize += 4;
        this.textError.Font = new System.Drawing.Font("맑은 고딕", fontSize, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));

      }
    }

    private void TerminalMSG_Shown(object sender, EventArgs e) {
      SetFontSize(PREF.Get().SetSECSGEMMessageDialogFontSize);
      Size = PREF.Get().SetSECSGEMMessageDialogSize;
      Location = PREF.Get().SetSECSGEMMessageDialogLoction;

      labelFont.Text = Langs.FONT_SIZE;
      buttonClose.Text = Langs.BUTTON_CLOSE;
      buttonClose.Focus();
    }
  }
}
