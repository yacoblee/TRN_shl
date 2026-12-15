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
    public partial class TSMRealTcDistanceSettingForm : Form
    {

        private MainForm main;
        private int TCCount;

        private const int MAX_DISTANCE = 500;
        private const int MIN_DISTANCE = 1;

        public TSMRealTcDistanceSettingForm ( MainForm main )
        {
            InitializeComponent();

            this.main = main;
            this.TCCount = main.Cfg.SetTSMRealTCCount - 1;
            MappingControlWithMembers();
            SetLanguage();
        }

        private void SetLanguage ()
        {
            buttonAllApply.Text = Langs.SETTING_ALL_APPLY;
            buttonApply.Text = Langs.BUTTON_APPLY;
            buttonCancel.Text = Langs.BUTTON_CANCEL;
            dataGridView1.Columns[1].HeaderCell.Value = Langs.SETTING_DISTANCE;
            checkUseOneChannel.Text = Langs.USE_1_CHANNEL;
            lblSensorCount.Text = Langs.TSM_REAL_PROFILE_SENSOR_COUNT;
            toolStripStatusLabel1.Text = Langs.MESSAGE_MAX_DISTANCE_500MM;
        }

        private void MappingControlWithMembers ()
        {
            textDistanceRange.SetMin = MIN_DISTANCE;
            textDistanceRange.SetMax = MAX_DISTANCE;

            updownZoneSize.Value = TCCount + 1;
            checkUseOneChannel.Checked = main.Cfg.SetTSMRealUseOneLineChannel;
            AddTables();
            buttonAllApply.Text = Langs.SETTING_ALL_APPLY;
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
                    newInteger = 0;
                }
                main.Cfg.SetTSMRealDistanceTCandTCs[i + 1] = newInteger;
            }
            bool change = main.Cfg.SetTSMRealTCCount != Convert.ToInt32( updownZoneSize.Value ) || main.Cfg.SetTSMRealUseOneLineChannel != checkUseOneChannel.Checked;
            main.Cfg.SetTSMRealTCCount = Convert.ToInt32( updownZoneSize.Value );
            main.Cfg.SetTSMRealUseOneLineChannel = checkUseOneChannel.Checked;
            main.UiSettingPage.SetEnabledTempControlNumber( change );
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
                dataGridView1.Rows[e.RowIndex].Cells[1].Value = 0;
            }
        }

        private void updownZoneSize_ValueChanged ( object sender, EventArgs e )
        {
            AddTables();
        }

        private void AddTables ()
        {
            dataGridView1.Rows.Clear();
            TCCount = Convert.ToInt32( updownZoneSize.Value ) - 1;
            int[] dists = main.Cfg.SetTSMRealDistanceTCandTCs;
            for ( int i = 0; i < TCCount; i++ )
            {
                dataGridView1.Rows.Add();
                dataGridView1.Rows[i].Cells[0].Value = "TC1 ~ TC" + ( i + 2 );
                dataGridView1.Rows[i].Cells[1].Value = dists[i + 1];
            }
        }

    }
}
