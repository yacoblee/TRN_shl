using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NamkangControls;

namespace RTPM.Setting
{
    public partial class TcDistanceSettingForm : Form
    {

        private MainForm main;
        private int TCCount;

        private const int MAX_DISTANCE = 1000;
        private const int MIN_DISTANCE = 10;

        public TcDistanceSettingForm ( MainForm main, int count )
        {
            InitializeComponent();

            this.main = main;
            this.TCCount = count;
            MappingControlWithMembers();
            SetLanguage();
        }

        private void SetLanguage ()
        {
            buttonApply.Text = Langs.BUTTON_APPLY;
            buttonCancel.Text = Langs.BUTTON_CANCEL;
            buttonAllApply.Text = Langs.SETTING_ALL_APPLY;
            toolStripStatusLabel1.Text = Langs.MESSAGE_MAX_DISTANCE_500MM;
            dataGridView1.Columns[1].HeaderCell.Value = Langs.SETTING_DISTANCE;
        }

        private void MappingControlWithMembers ()
        {
            textDistanceRange.SetMin = MIN_DISTANCE;
            textDistanceRange.SetMax = MAX_DISTANCE;

            int[] dists = main.Cfg.SetDistanceTCAndTCs;
            for ( int i = 0; i < TCCount; i++ )
            {
                dataGridView1.Rows.Add();
                dataGridView1.Rows[i].Cells[0].Value = ( i + 1 ) + "";
                dataGridView1.Rows[i].Cells[1].Value = dists[i];
            }
        }

        private void dataGridView1_EditingControlShowing ( object sender, DataGridViewEditingControlShowingEventArgs e )
        {
            dataGridView1.EditingControl.KeyPress += new KeyPressEventHandler( EditingControl_KeyPress );
        }

        private void EditingControl_KeyPress ( object sender, KeyPressEventArgs e )
        {
            if ( !char.IsControl( e.KeyChar ) & !char.IsNumber( e.KeyChar ) & (Keys) e.KeyChar != Keys.Back )
            {
                e.Handled = true;
            }

        }

        private void dataGridView1_CellValidating ( object sender, DataGridViewCellValidatingEventArgs e )
        {
            /*
            toolStripStatusLabel1.Text = "";
            int newInteger;

            // Don't try to validate the 'new row' until finished 
            // editing since there
            // is not any point in validating its initial value.
            if (dataGridView1.Rows[e.RowIndex].IsNewRow) {
              return;
            }
            if (!int.TryParse(e.FormattedValue.ToString(), out newInteger) || newInteger < 0 || newInteger > 500) {
              toolStripStatusLabel1.Text = "TC" + (e.RowIndex + 1) + " distance must be a small than 500 integer";
              //dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = 500;
              e.Cancel = true;
            }*/
        }

        private void buttonAllApply_Click ( object sender, EventArgs e )
        {
            if ( !textDistanceRange.HasError )
            {
                int dist = textDistanceRange.GetIntValue();
                for ( int i = 0; i < this.TCCount; i++ )
                {
                    dataGridView1.Rows[i].Cells[1].Value = dist;
                }
            }
        }

        private void buttonApply_Click ( object sender, EventArgs e )
        {
            int newInteger;
            for ( int i = 0; i < this.TCCount; i++ )
            {
                if ( !int.TryParse( dataGridView1.Rows[i].Cells[1].Value.ToString(), out newInteger ) || newInteger < MIN_DISTANCE || newInteger > MAX_DISTANCE )
                {
                    newInteger = 200;
                }
                main.Cfg.SetDistanceTCAndTCs[i] = newInteger;
            }
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void buttonCancel_Click ( object sender, EventArgs e )
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void dataGridView1_CellValidated ( object sender, DataGridViewCellEventArgs e )
        {
            int newInteger;
            object value = dataGridView1.Rows[e.RowIndex].Cells[1].Value;
            if ( value == null || !int.TryParse( value.ToString(), out newInteger ) || newInteger < MIN_DISTANCE || newInteger > MAX_DISTANCE )
            {
                dataGridView1.Rows[e.RowIndex].Cells[1].Value = 200;
            }
        }

    }
}
