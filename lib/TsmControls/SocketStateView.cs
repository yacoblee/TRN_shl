using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TsmControls
{
    public partial class SocketStateView : PictureBox
    {
        private bool _connected;

        public SocketStateView() : base() {
            this.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        public bool IsConnected {
            set {
                _connected = value;
                if (value) {
                    this.Image = Properties.Resources.Conn;
                    this.BackColor = Color.Lime;
                } else {
                    this.Image = Properties.Resources.Disconn;
                    this.BackColor = Color.Red;
                }
            }
            get
            {
                return _connected;
            }
        }

    }
}
