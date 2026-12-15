using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Runtime.InteropServices;
using NamkangControls;
using TsmReference;
using RTPM.Controls;
using Excel = Microsoft.Office.Interop.Excel;
using System.Reflection;
using RTPM._02_Pages._03_RtpmSensorDataView;

namespace RTPM.RunProfile
{
    public partial class ProfileDataView
    {
        
        protected void uiSeriesOptionGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0 && e.RowIndex >= 0)
            {
                var check = (DataGridViewCheckBoxCell)dgvGraphOptions.Rows[e.RowIndex].Cells[0];
                _cellRowIndex = e.RowIndex;
                _selected1 = check.Value;
            }
        }

        protected void uiSeriesOptionGrid_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (dgvGraphOptions.Columns[e.ColumnIndex] is DataGridViewCheckBoxColumn)
            {
                dgvGraphOptions.EndEdit();
            }
            if (e.ColumnIndex == 0 && e.RowIndex >= 0)
            {
                var check = (DataGridViewCheckBoxCell)dgvGraphOptions.Rows[e.RowIndex].Cells[0];

                if (_cellRowIndex == e.RowIndex && _selected1 == check.Value)
                {
                    check.Value = check.Value == check.FalseValue ?
                        check.TrueValue :
                        check.FalseValue;

                    if (e.RowIndex == 0)
                    {
                        SetAxsiXMinimun();
                    }
                    else if (e.RowIndex == 1)
                    {
                        SetVisibleColumnsView();
                    }
                    else if (e.RowIndex >= 2 && e.RowIndex <= 4)
                    {
                        ReDrawZoneSerise();
                    }
                    else if (e.RowIndex == 5 || e.RowIndex == 6)
                    {
                        RedrawRtpmSensorGraph();
                    }
                    else if (e.RowIndex == 7 || e.RowIndex == 8)
                    {
                        RedrawRtpmSensorBasisGraph();
                    }
                }
            }
        }

        protected void uiSeriesOptionGrid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvGraphOptions.IsCurrentCellDirty)
            {
                dgvGraphOptions.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        protected void uiSeriesOptionGrid_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 2)
            {
                if (e.RowIndex == 3)
                {
                    return;
                }
                colorDialog.Color = dgvGraphOptions.Rows[e.RowIndex].Cells[2].Style.ForeColor;
                if (DialogResult.OK == colorDialog.ShowDialog(this))
                {
                    dgvGraphOptions.Rows[e.RowIndex].Cells[2].Style.SelectionForeColor = colorDialog.Color;
                    dgvGraphOptions.Rows[e.RowIndex].Cells[2].Style.ForeColor = colorDialog.Color;

                    if (e.RowIndex == 0)
                    {
                        SetAxsiXMinimun();
                    }
                    else if (e.RowIndex == 1)
                    {
                        SetVisibleColumnsView();
                    }
                    else if (e.RowIndex >= 2 && e.RowIndex <= 4)
                    {
                        ReDrawZoneSerise();
                    }
                    else if (e.RowIndex == 5 || e.RowIndex == 6)
                    {
                        RedrawRtpmSensorGraph();
                    }
                    else if (e.RowIndex == 7 || e.RowIndex == 8)
                    {
                        RedrawRtpmSensorBasisGraph();
                    }
                }
            }
        }
    }
}
