using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TsmReference {
    /// <summary>
    /// 투명한 GIF 이미지를 보여준다. 화면 중앙에서 보여준다.
    /// </summary>
    public partial class WaitingForm : Form {
        public WaitingForm(Form parent) {
            InitializeComponent();

            StartPosition = FormStartPosition.Manual;

            var center = parent.GetCenterLocation(this);
            Location = new Point(parent.Location.X + center.X, parent.Location.Y + center.Y);

            ShowDialogAsync();
        }

        private async void ShowDialogAsync() {
            await Task.Yield();

            if (this != null && !IsDisposed)
            {
                ShowDialog();
            }
        }
    }
}
