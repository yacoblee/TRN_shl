using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using TsmReference;

namespace LgitClient
{
    public partial class IdleReasonInputForm : Form
    {
        public class GridItem
        {
            [DisplayName("No.")]
            public string Num { get; set; }

            [DisplayName("Start Time")]
            public string StartTime { get; set; }

            [DisplayName("End Time")]
            public string EndTime { get; set; }

            //[DisplayName("그룹")]
            public string Group { get; set; }

            //[DisplayName("코드")]
            public string Code { get; set; }

            public string Note { get; set; }
        }


        public List<IdleReasonInfo> IdleReasonInfos = new List<IdleReasonInfo>();

        private List<GridItem> _displayData = new List<GridItem>();

        private BindingSource _bindingSource = new BindingSource();

        private string[] _groups;

        private string[] _codes;

        public IdleReasonInputForm()
        {
            InitializeComponent();

            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;

            _groups = Pv.Get.SetcodeIdleReason.Select(x => $"{x.Key.TakeFirst()}").Distinct().ToArray();
            _codes = Pv.Get.SetcodeIdleReason.Select(x => $"{x.Key} ({x.Value})").ToArray();


            for (int i = 0; i < Pv.Get.IdleReasonInfos?.Count; i++)
            {
                var info = Pv.Get.IdleReasonInfos[i];

                _displayData.Add(new GridItem()
                {
                    Num = info.EioSeq,
                    StartTime = info.IdleStartTime,
                    EndTime = info.IdleEndTime,
                    Group = info.IdleReasonCode.TakeFirst(),
                    Code = info.IdleReasonCode,
                    Note = info.IdleNote,
                });
            }

            _bindingSource.DataSource = _displayData;
            Dgv1.DataSource = _bindingSource;

            // 4열 콤보박스로 교체.
            var cbb = new DataGridViewComboBoxColumn();
            cbb.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
            cbb.HeaderText = "Group";
            cbb.DataPropertyName = "Group";
            cbb.Items.AddRange(_groups);

            Dgv1.Columns.RemoveAt(3);
            Dgv1.Columns.Insert(3, cbb);

            //// 5열 콤보박스로 교체.
            var cbb2 = new DataGridViewComboBoxColumn();
            cbb2.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
            cbb2.HeaderText = "코드";
            cbb2.DataPropertyName = "Code";
            cbb2.Items.AddRange(_codes);

            Dgv1.Columns.RemoveAt(4);
            Dgv1.Columns.Insert(4, cbb2);

            Dgv1.Columns[0].ReadOnly = true;
            Dgv1.Columns[1].ReadOnly = true;
            Dgv1.Columns[2].ReadOnly = true;
            Dgv1.Columns[3].ReadOnly = false;
            Dgv1.Columns[4].ReadOnly = false;
            Dgv1.Columns[5].ReadOnly = false;

            Dgv1.Columns[0].Width = 30;
            Dgv1.Columns[1].Width = 150;
            Dgv1.Columns[2].Width = 150;
            Dgv1.Columns[3].Width = 50;
            Dgv1.Columns[4].Width = 100;
            Dgv1.Columns[5].Width = 300;

            Dgv1.AllowUserToAddRows = false;
            Dgv1.AllowUserToDeleteRows = false;
            Dgv1.AllowUserToOrderColumns = false;
            Dgv1.AllowUserToResizeRows = false;
            Dgv1.RowHeadersVisible = false;

            Dgv1.CellValueChanged += Dgv1_CellValueChanged;
        }

        private void Dgv1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            //try
            //{
            //    if (e.ColumnIndex == 3)
            //    {
            //        var group = Dgv1.Rows[e.RowIndex].Cells[3].Value.ToString();
            //        if (Dgv1.Rows[e.RowIndex].Cells[4] is DataGridViewComboBoxCell cell)
            //        {
            //            cell.Value = default;
            //            cell.Items.Clear();
            //            cell.Items.AddRange(_codes.Where(x => x.StartsWith(group)).ToArray());
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Debugs.Get.LgitClientGem.Error(ex);
            //}
        }

        //private void Dgv1_CellClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    if (e.ColumnIndex == 4)
        //    {
        //        var group = Dgv1.Rows[e.RowIndex].Cells[3].Value.ToString();
        //        if (Dgv1.Rows[e.RowIndex].Cells[4] is DataGridViewComboBoxCell cell)
        //        {
        //            cell.Value = default;
        //            cell.Items.Clear();
        //            cell.Items.AddRange(_codes.Where(x => x.StartsWith(group)).ToArray());
        //        }
        //    }
        //}

        private IdleReasonInfo ConvertToIdleReasonInfo(GridItem value)
        {
            if (value == null)
                return null;

            var converted = new IdleReasonInfo();

            converted.EioSeq = value.Num;
            converted.IdleStartTime = value.StartTime;
            converted.IdleEndTime = value.EndTime;
            converted.IdleReasonCode = value.Code.Split(" (")[0];
            converted.IdleNote = value.Note;

            return converted;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                if (_displayData?.Any(x => x.Group.IsNullOrEmpty()) == true)
                {
                    var dlg = new MsgBox("ERROR", "그룹을 선택해 주세요.", "OK");
                    dlg.ShowDialog();
                    return;
                }
                if (_displayData?.Any(x => x.Code.IsNullOrEmpty()) == true)
                {
                    var dlg = new MsgBox("ERROR", "코드를 선택해 주세요.", "OK");
                    dlg.ShowDialog();
                    return;
                }

                for (int i = 0; i < _displayData?.Count; i++)
                {
                    IdleReasonInfos.Add(ConvertToIdleReasonInfo(_displayData[i]));
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
