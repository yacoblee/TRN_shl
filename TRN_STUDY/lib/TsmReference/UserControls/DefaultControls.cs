using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Runtime;
using System.Runtime.InteropServices;

namespace TsmReference.UI
{
    public class TComboBox : ComboBox
    {
        public TComboBox()
        {
            Dock = DockStyle.Fill;
        }
    }

    public class BtnAccept : Button
    {
        public BtnAccept()
        {
            Font = new System.Drawing.Font( "Malgun Gothic", 12, System.Drawing.FontStyle.Bold );
            ForeColor = System.Drawing.Color.White;
            BackColor = System.Drawing.Color.ForestGreen;
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            FlatStyle = FlatStyle.Popup;
            Dock = DockStyle.Fill;
            Text = "OK";
        }
    }

    public class BtnCancel : Button
    {
        public BtnCancel()
        {
            Font = new System.Drawing.Font( "Malgun Gothic", 12, System.Drawing.FontStyle.Bold );
            ForeColor = System.Drawing.Color.DarkRed;
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            FlatStyle = FlatStyle.Popup;
            Dock = DockStyle.Fill;
            Text = "Cancel";
        }
    }

    public class DefaultDefaultButton : Button
    {
        public DefaultDefaultButton()
        {
            Font = new System.Drawing.Font( "Malgun Gothic", 12, System.Drawing.FontStyle.Bold );
            Dock = DockStyle.Fill;
            ForeColor = System.Drawing.Color.Black;
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            FlatStyle = FlatStyle.Popup;
            Dock = DockStyle.Fill;
        }
    }
}
