using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TsmReference.UserControls
{
    public partial class TNameValueView : UserControl
    {
        public event TEvent<int> NameEditCompleted;

        protected virtual void OnNameEditCompleted()
        {
            NameEditCompleted?.Invoke(this, ID);
        }

        [Browsable(true)]
        public string ItemName
        {
            get => txtName.Text;
            set => txtName.Text = value;
        }
        [Browsable(true)]
        public string ItemValue
        {
            get => lblValue.Text;
            set => lblValue.Text = value;
        }

        public int ID { get; set; }

        public TNameValueView()
        {
            InitializeComponent();
        }

        public void EditName(bool isEdit)
        {
            if (isEdit)
            {
                txtName.ReadOnly = false;
                txtName.BackColor = Color.Yellow;
            }
            else
            {
                txtName.ReadOnly = true;
                txtName.BackColor = SystemColors.ActiveCaption;
            }
        }

        public void FocusName()
        {
            txtName.Focus();
            txtName.SelectAll();
        }

        private void txtName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                OnNameEditCompleted();
            }
        }

    }
}
