using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using TsmReference;
using System.Linq;

namespace TSM_Reflow.Controls
{
    public partial class PCBMotionView : UserControl
    {
        #region EVENTS
        public event TEvent<int, bool> PcbExists;
        public event TEvent<PCBInfo> PcbLoaded;
        public event TEvent<PCBInfo> PcbUnloaded;
        public event Action<string> NoGood;
        public event TEvent<int> ProductionTimeChanged;

        protected virtual void OnNoGood(PCBInfo pcb)
        {
            NoGood?.Invoke(pcb.Barcode);
        }
        #endregion

        private static int PCB_SIZE_X = 20;
        private static int PCB_SIZE_Y = 13;
        private DateTime m_StartDateTime = DateTime.Now;
        private List<PCB> _pcbList;
        private bool isLeftToRight;
        private Image pcbImage = global::TSM_Reflow.Properties.Resources.pcb;
        private Image errorPcbImage = global::TSM_Reflow.Properties.Resources.errorpcb;
        private int _conveyorLength;
        private int _conveyorSpeed;
        private ToolTip uiToolTip = new ToolTip();

        private int LaneIdx { get; set; } = 0;
        
        public int ConveyorLength
        {
            get { return _conveyorLength; }
            set
            {
                _conveyorLength = value;
                ProductionTimeChanged?.Invoke(this, GetProductionTime());
            }
        }
        
        public int ConveyorSpeed
        {
            get { return _conveyorSpeed; }
            set
            {
                _conveyorSpeed = value;
                ProductionTimeChanged?.Invoke(this, GetProductionTime());
            }
        }
        
        public PCB LatestInputPcb
        {
            get
            {
                if (_pcbList == null)
                    return null;

                int cnt = _pcbList.Count;

                if (cnt == 0)
                    return null;

                return _pcbList[cnt - 1];
            }
        }

        public PCBMotionView(int laneIdx, bool isLeftToRight)
        {
            InitializeComponent();
            this.isLeftToRight = isLeftToRight;
            this.Disposed += new EventHandler(delegate
           {
               ClearPcb();
           });

            LaneIdx = laneIdx;
        }

        public List<PCBInfo> GetPCBInfoList()
        {
            return _pcbList?.Select(x => x.PcbInfo).ToList();
        }

        public int GetProductionTime()
        {
            if (_conveyorLength <= 0 || _conveyorSpeed <= 0)
                return 0;

            return (int)(_conveyorLength / _conveyorSpeed * 60f);
        }

        public void ClearPcb()
        {
            timer1.Enabled = false;
            if (_pcbList != null)
            {
                for (int i = _pcbList.Count - 1; i >= 0; i--)
                {
                    _pcbList[i].Dispose();
                }

                _pcbList.Clear();
                _pcbList = null;

                PcbExists?.Invoke(this, LaneIdx, _pcbList?.Count > 0 ? true : false);
            }
        }

        public bool IsPcbExists()
        {
            return _pcbList?.Count > 0;
        }

        public int GetPcbCount()
        {
            return _pcbList != null ? _pcbList.Count : 0;
        }

        public void AlarmOcurred()
        {
            if (_pcbList != null)
            {
                for (int i = _pcbList.Count - 1; i >= 0; i--)
                {
                    _pcbList[i].PcbInfo.Error = true;
                    _pcbList[i].Image = errorPcbImage;
                    OnNoGood(_pcbList[i].PcbInfo);
                }
            }
        }

        public void SetWidth(int w)
        {
            int oldw = this.Width;
            this.Width = w;
            int neww = this.Width;

            if (_pcbList != null)
            {
                for (int i = _pcbList.Count - 1; i >= 0; i--)
                {
                    _pcbList[i].Distance = (_pcbList[i].Distance * neww) / ((float)oldw);
                }
            }
        }

        public void Start()
        {
            m_StartDateTime = DateTime.Now;
            timer1.Enabled = true;
        }

        public PCB AddPcb(int laneNo, int inputCount, bool error, string barcode, object boardInfo = null)
        {
            if (ConveyorSpeed <= 0)
            {
                return null;
            }

            if (!timer1.Enabled)
            {
                Start();
            }

            if (_pcbList == null)
            {
                _pcbList = new List<PCB>();
            }

            PCB pcb = new PCB();

            pcb.BackgroundImage         = PREF2.Get.ShowBigPcbIcon ? Properties.Resources.Wafer : error ? this.errorPcbImage : this.pcbImage;
            pcb.BackgroundImageLayout   = ImageLayout.Stretch;
            pcb.Location                = new Point((isLeftToRight ? -(PREF2.Get.ShowBigPcbIcon ? PREF2.Get.BigPcbIconWidth : PCB_SIZE_X) : this.Width + (PREF2.Get.ShowBigPcbIcon ? PREF2.Get.BigPcbIconWidth : PCB_SIZE_X)), 0);
            pcb.Margin                  = new Padding(0);
            pcb.Size                    = new Size(PREF2.Get.ShowBigPcbIcon ? PREF2.Get.BigPcbIconWidth : PCB_SIZE_X, PREF2.Get.ShowBigPcbIcon ? PREF2.Get.BigPcbIconHeight : PCB_SIZE_Y);
            pcb.CurrentPosition         = 0;
            pcb.Distance                = isLeftToRight ? -(PREF2.Get.ShowBigPcbIcon ? PREF2.Get.BigPcbIconWidth : PCB_SIZE_X) : this.Width + (PREF2.Get.ShowBigPcbIcon ? PREF2.Get.BigPcbIconWidth : PCB_SIZE_X);

            pcb.PcbInfo.Barcode                 = barcode;
            pcb.PcbInfo.Error                   = error;
            pcb.PcbInfo.LaneNo                  = laneNo;
            pcb.PcbInfo.LoadedTime              = DateTime.Now;
            pcb.PcbInfo.UnloadingRemainingTime           = GetProductionTime();
            pcb.PcbInfo.BoardInfo               = boardInfo;
            pcb.PcbInfo.InputCount              = inputCount;

            _pcbList.Add(pcb);
            Controls.Add(pcb);

            SetToolTip(pcb, barcode);

            PcbLoaded?.Invoke(this, pcb.PcbInfo);
            PcbExists?.Invoke(this, LaneIdx, _pcbList?.Count > 0 ? true : false);

            return pcb;
        }

        public void RemoveLastPcb()
        {
            if (_pcbList?.Count > 0)
            {
                PcbOut(0);
            }
        }

        private void PcbOut(int i)
        {
            try
            {
                _pcbList[i].PcbInfo.UnloadedTime = DateTime.Now;

                Controls.Remove(_pcbList[i]);

                var pcb = _pcbList[i].ToCopy();

                _pcbList.RemoveAt(i);

                PcbUnloaded?.Invoke(this, pcb.PcbInfo);

                PcbExists?.Invoke(this, LaneIdx, _pcbList?.Count > 0 ? true : false);
            }
            catch (Exception ex)
            {

            }
        }

        private void PcbMovingTimer_Tick(object sender, EventArgs e)
        {
            if (ConveyorSpeed > 0 && ConveyorLength > 0)
            {
                DateTime now = DateTime.Now;
                float passedMSec = (float)now.Subtract(m_StartDateTime).TotalMilliseconds / 100f;//시작 이후 진행된 시간의 크기
                try
                {
                    for (int i = _pcbList.Count - 1; i >= 0; i--)
                    {
                        _pcbList[i].Location = new Point((int)_pcbList[i].Distance, 0);
                        if (isLeftToRight)
                        {
                            _pcbList[i].CurrentPosition += passedMSec * (ConveyorSpeed / 600f);
                            _pcbList[i].Distance += passedMSec * ((ConveyorSpeed / 600f)) * ((float)this.Width / (float)ConveyorLength); // 0부터 시작
                            _pcbList[i].PcbInfo.UnloadingRemainingTime -= 0.1;

                            if ((int)_pcbList[i].Distance > this.Width)
                            {
                                PcbOut(i);

                            }
                        }
                        else
                        {
                            _pcbList[i].CurrentPosition -= passedMSec * (ConveyorSpeed / 600f);
                            _pcbList[i].Distance -= passedMSec * ((ConveyorSpeed / 600f)) * ((float)this.Width / (float)ConveyorLength); // 총 거리부터 시작
                            _pcbList[i].PcbInfo.UnloadingRemainingTime -= 0.1;

                            if ((int)_pcbList[i].Distance < -(PREF2.Get.ShowBigPcbIcon ? PREF2.Get.BigPcbIconWidth : PCB_SIZE_X))
                            {
                                PcbOut(i);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {

                }
                m_StartDateTime = now;
            }
        }

        public void SetToolTip(PCB pcb, string bcd)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetToolTip(pcb, bcd)));
                return;
            }

            if (uiToolTip == null)
                uiToolTip = new ToolTip();

            uiToolTip.SetToolTip(pcb, bcd);
            uiToolTip.ShowAlways = true;
        }
    }

    public class PCB : PictureBox
    {
        public float CurrentPosition { get; set; }

        public float Distance { get; set; }

        public PCBInfo PcbInfo { get; set; } = new PCBInfo();

        public PCB ToCopy()
        {
            return new PCB
            {
                CurrentPosition = this.CurrentPosition,
                Distance        = this.Distance,
                PcbInfo         = this.PcbInfo.ToCopy(),
            };
        }

    }
}
