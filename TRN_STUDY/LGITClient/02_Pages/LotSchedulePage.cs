using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

using TsmReference;

namespace LgitClient
{
    public partial class LotSchedulePage : UserControl
    {
        private class LotDisplay
        {
            [DisplayName(" ")]
            public bool Used { get; set; }

            [DisplayName("Lot ID")]
            public string LotId { get; set; }

            public string Recipe { get; set; }

            public LotState Status { get; set; }

            public int TQ { get; set; }

            public int PQ { get; set; }

            [DisplayName("Start Time")]
            public DateTime Start { get; set; }

            [DisplayName("End Time")]
            public DateTime End { get; set; }
        }

        private Main _main;

        private BindingSource _bindingSource = new BindingSource();

        private List<LotDisplay> _data = new List<LotDisplay>();

        public LotSchedulePage(Main main)
        {
            InitializeComponent();

            _main = main;

            _data = LotInfoListSv.Get.LotList?.Select(x => new LotDisplay()
            {
                LotId = x.Key,
                Status = x.Value.LotState,
                Recipe = x.Value.RecipeId,
                TQ = x.Value.TotalQty,
                PQ = x.Value.ProcessingQty,
                Start = x.Value.StartTime,
                End = x.Value.EndTime,
            }).ToList();

            if (_data == null)
                _data = new List<LotDisplay>();

            _bindingSource.DataSource = _data;

            dgvLotList.DataSource = _bindingSource;

            dgvLotList.Columns[1].ReadOnly = true;
            dgvLotList.Columns[2].ReadOnly = true;
            dgvLotList.Columns[3].ReadOnly = true;
            dgvLotList.Columns[4].ReadOnly = true;
            dgvLotList.Columns[5].ReadOnly = true;
            dgvLotList.Columns[6].ReadOnly = true;
            dgvLotList.Columns[7].ReadOnly = true;

            dgvLotList.Columns[0].Width = 50;
            dgvLotList.Columns[1].Width = 150;
            dgvLotList.Columns[2].Width = 150;
            dgvLotList.Columns[3].Width = 100;
            dgvLotList.Columns[4].Width = 50;
            dgvLotList.Columns[5].Width = 50;
            dgvLotList.Columns[6].Width = 150;
            dgvLotList.Columns[7].Width = 150;

            dgvLotList.AllowUserToAddRows = false;
            dgvLotList.AllowUserToDeleteRows = false;
            dgvLotList.AllowUserToOrderColumns = false;
            dgvLotList.AllowUserToResizeRows = false;
            dgvLotList.RowHeadersVisible = false;
        }

        /// <summary>
        /// LOT이 추가되거나 삭제될 때 호출한다.
        /// </summary>
        public void UpdateLotList()
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action(UpdateLotList));
            }
            else
            {
                _data = LotInfoListSv.Get.LotList?.Select(x => new LotDisplay()
                {
                    LotId = x.Key,
                    Status = x.Value.LotState,
                    Recipe = x.Value.RecipeId,
                    TQ = x.Value.TotalQty,
                    PQ = x.Value.ProcessingQty,
                    Start = x.Value.StartTime,
                    End = x.Value.EndTime,
                }).ToList();
                _bindingSource.DataSource = _data;

                dgvLotList.DataSource = _bindingSource;
                //_bindingSource.ResetBindings(false);
            }
        }

        public void ChangePause(string lotId)
        {

            if (InvokeRequired)
            {
                this?.Invoke(new Action<string>(ChangePause), lotId);
            }
            else
            {
                _data.Where(x => x.LotId == lotId).ToList().ForEach(x => x.Status = LotState.Paused);
                _bindingSource.ResetBindings(false);
            }
        }

        public void ChangeProcessing(string lotId)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<string>(ChangeProcessing), lotId);
            }
            else
            {
                _data.Where(x => x.LotId == lotId).ToList().ForEach(x => x.Status = LotState.Processing);
                _bindingSource.ResetBindings(false);
            }
        }

        public void ChangeAbort(string lotId)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<string>(ChangeAbort), lotId);
            }
            else
            {
                _data.Where(x => x.LotId == lotId).ToList().ForEach(x => x.Status = LotState.Aborted);
                _bindingSource.ResetBindings(false);
            }
        }

        public void ChangeWait(string lotId)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<string>(ChangeWait), lotId);
            }
            else
            {
                _data.Where(x => x.LotId == lotId).ToList().ForEach(x => x.Status = LotState.Wait);
                _bindingSource.ResetBindings(false);
            }
        }

        public void ChangePq(string lotId, int tq, int pq)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<string, int, int>(ChangePq), lotId, tq, pq);
            }
            else
            {
                _data.Where(x => x.LotId == lotId).ToList().ForEach(x => { x.TQ = tq; x.PQ = pq; });
                _bindingSource.ResetBindings(false);
            }
        }

        public void RemoveLot(string lotId)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<string>(RemoveLot), lotId);
            }
            else
            {
                UpdateLotList();
            }
        }

        public void UpdatePq(string lotId, byte pq)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<string, byte>(UpdatePq), lotId, pq);
            }
            else
            {
                _data?.Where(x => x.LotId == lotId).ToList().ForEach(x => x.PQ = pq);
                _bindingSource?.ResetBindings(false);
            }
        }

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            _data?.ForEach(x => x.Used = true);

            _bindingSource?.ResetBindings(false);
        }

        private void btnDeselectAll_Click(object sender, EventArgs e)
        {
            _data?.ForEach(x => x.Used = false);

            _bindingSource?.ResetBindings(false);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            var checkedList = _data?.Where(x => x.Used)?.ToList();

            for (int i = 0; i < checkedList?.Count; i++)
            {
                var info = LotInfoListSv.Get.LotList.TryGet(checkedList[i].LotId);
                _main.StartLotCancelByOperator(info);
            }
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            var checkedList = _data?.Where(x => x.Used)?.ToList();

            for (int i = 0; i < checkedList?.Count; i++)
            {
                var info = LotInfoListSv.Get.LotList.TryGet(checkedList[i].LotId);
                _main.StartLotPauseByOperator(info);
            }
        }

        private void btnResume_Click(object sender, EventArgs e)
        {
            var checkedList = _data?.Where(x => x.Used)?.ToList();

            for (int i = 0; i < checkedList?.Count; i++)
            {
                if (checkedList[i].Status == LotState.Paused)
                {
                    var info = LotInfoListSv.Get.LotList.TryGet(checkedList[i].LotId);
                    _main.StartLotResumeByOperator(info);
                }
            }
        }

        private void btnAbort_Click(object sender, EventArgs e)
        {
            var checkedList = _data?.Where(x => x.Used)?.ToList();

            for (int i = 0; i < checkedList?.Count; i++)
            {
                var info = LotInfoListSv.Get.LotList.TryGet(checkedList[i].LotId);
                _main.StartLotAbortByOperator(info);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var checkedList = _data?.Where(x => x.Used)?.ToList();

            for (int i = 0; i < checkedList?.Count; i++)
            {
                var info = LotInfoListSv.Get.LotList.TryGet(checkedList[i].LotId);
                _main.StartLotDeleteByOperator(info);
            }
        }

        private void btnPqChange_Click(object sender, EventArgs e)
        {
            var checkedList = _data?.Where(x => x.Used).ToList();

            for (int i = 0; i < checkedList?.Count; i++)
            {
                var info = LotInfoListSv.Get.LotList.TryGet(checkedList[i].LotId);
                _main.StartLotPqChangeByOperator(info);
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            var checkedList = _data?.Where(x => x.Used).ToList();

            for (int i = 0; i < checkedList?.Count; i++)
            {
                if (checkedList[i].Status == LotState.Wait)
                {
                    var info = LotInfoListSv.Get.LotList.TryGet(checkedList[i].LotId);
                    _main.StartLotProcess(info);
                }
            }
        }

        private void btnEnd_Click(object sender, EventArgs e)
        {
            //_main.EndLotProcess();
        }
    }
}
