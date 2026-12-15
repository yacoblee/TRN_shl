using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using NamkangControls;
using TsmReference;

namespace TSM_Reflow.SubPanel
{
    public partial class ConveyorMonitor : UserControl
    {
        #region Events
        public event TEvent<int, float> ChangedCvSpeedPV;
        protected virtual void OnChangedCvSpeedPV(int id, float val)
        {
            if (ChangedCvSpeedPV == null)
                return;

            ChangedCvSpeedPV(this, id, val);
        }

        public event TEvent<int, float> ChangedCvSpeedSV;
        protected virtual void OnChangedCvSpeedSV(int id, float val)
        {
            if (ChangedCvSpeedSV == null)
                return;

            ChangedCvSpeedSV(this, id, val);
        }

        public event TEvent<int, float> ChangedCvWidthPV;
        protected virtual void OnChangedCvWidthPV(int id, float val)
        {
            if (ChangedCvWidthPV == null)
                return;

            ChangedCvWidthPV(this, id, val);
        }

        public event TEvent<int, float> ChangedCvWidthSV;
        protected virtual void OnChangedCvWidthSV(int id, float val)
        {
            if (ChangedCvWidthSV == null)
                return;

            ChangedCvWidthSV(this, id, val);
        }

        public event Action ValueChanged_CVW;
        protected void OnValueChanged_CVW()
        {
            if (ValueChanged_CVW == null)
                return;

            ValueChanged_CVW();
        }

        public event Action ValueChanged_CVS;
        protected void OnValueChanged_CVS()
        {
            if (ValueChanged_CVS == null)
                return;

            ValueChanged_CVS();
        }

        public event TEvent<string> CVSpeedUnitChanged;
        public event TEvent<string> CVWidthUnitChanged;
        #endregion

        public static Color RUN_BCOLOR = Color.Green;
        public static Color STOP_BCOLOR = Color.DarkGray;
        public static Color RUN_FCOLOR = SystemColors.ButtonHighlight;
        public static Color STOP_FCOLOR = Color.Black;
        public static Color ERR_BackColor = Color.DarkRed;
        public static Color ERR_ForeColor = Color.WhiteSmoke;

        private const int OFFSET = 0;

        private Main main;

        private bool[] isRun_CVS = new bool[2];
        private bool[] isRun_CVW = new bool[2];
        private bool[] isRun_ACW = new bool[2];

        public ConveyorMonitor(Main main)
        {
            InitializeComponent();

            this.main = main;

            CVS_SetUnit();

            CVS_InitUI();
            CVW_InitUI();
            ACW_InitUI();
        }

        public void SetLabelText(string sec, string pv, string sv)
        {
            labelConveyorPanelSec.Text = sec;
            labelConveyorPanelPv.Text = pv;
            labelConveyorPanelSv.Text = sv;
        }

        public int GetDefaultWidth()
        {
            return labelConveyorPanelSec.Width + panel1.Width;
        }

        public int GetControlCount()
        {
            int cvs = uiLbl_CvsNames != null ? uiLbl_CvsNames.Length : 0;
            int cvw = LblCvwNames != null ? LblCvwNames.Length : 0;
            int acw = uiLbl_AcwNames != null ? LblCvwNames.Length : 0;
            return cvs + cvw + acw;
        }

        public static Label GetLabel(string text, int x, int width, int height)
        {
            Label ret = new Label();

            ret.Text = text;
            ret.Size = new Size(width, height);
            ret.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            ret.BackColor = STOP_BCOLOR;
            ret.ForeColor = STOP_FCOLOR;
            ret.Location = new Point(x, 0);
            ret.Font = new Font("Gulim", 8, FontStyle.Bold);
            ret.TextAlign = ContentAlignment.MiddleCenter;

            return ret;
        }

        public static Label GetVLabel(int x, int width, int height)
        {
            Label ret = new Label();

            ret.Text = "0";
            ret.Size = new Size(width, height);
            ret.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            ret.Location = new Point(x, 0);
            ret.Font = new Font("Gulim", 8, FontStyle.Bold);
            ret.TextAlign = ContentAlignment.MiddleCenter;

            return ret;
        }

        public int Resize_Panel(int w1)
        {
            Width = w1;

            int ww = 0;
            int cvsLength = uiLbl_CvsNames != null ? uiLbl_CvsNames.Length : 0;
            int cvwLength = LblCvwNames != null ? LblCvwNames.Length : 0;
            var acwLength = uiLbl_AcwNames != null ? uiLbl_AcwNames.Length : 0;
            int width = (this.Width - 120) / (cvsLength + cvwLength + acwLength);

            CVS_ResizePanel(ref ww, cvsLength, width);
            CVW_ResizePanel(ref ww, cvwLength, width);
            ACW_ResizePanel(ref ww, acwLength, width);

            CVS_ResizeControls(cvsLength);
            CVW_ResizeControls(cvwLength);
            ACW_ResizeControls(acwLength);

            Width = ww + 5;

            return this.Width;
        }

        public void SetOutOfRange_CVS(int index, bool outOfRange)
        {
            if (uiLbl_CvsNames == null || uiLbl_CvsNames.Length <= index)
                return;
            if (isRun_CVS == null || isRun_CVS.Length <= index || isRun_CVS[index] == false)
                return;

            if (outOfRange)
            {
                uiLbl_CvsNames[index].BackColor = ERR_BackColor;
                uiLbl_CvsNames[index].ForeColor = ERR_ForeColor;
            }
            else
            {
                uiLbl_CvsNames[index].BackColor = RUN_BCOLOR;
                uiLbl_CvsNames[index].ForeColor = RUN_FCOLOR;
            }
        }

        public void SetOutOfRange_CVW(int index, bool outOfRange)
        {
            if (LblCvwNames == null || LblCvwNames.Length <= index)
                return;
            if (isRun_CVW == null || isRun_CVW.Length <= index || isRun_CVW[index] == false)
                return;

            if (outOfRange)
            {
                LblCvwNames[index].BackColor = ERR_BackColor;
                LblCvwNames[index].ForeColor = ERR_ForeColor;
            }
            else
            {
                LblCvwNames[index].BackColor = RUN_BCOLOR;
                LblCvwNames[index].ForeColor = RUN_FCOLOR;
            }
        }

        public void SetOutOfRange_ACW(int index, bool outOfRange)
        {
            if (uiLbl_AcwNames == null || uiLbl_AcwNames.Length <= index)
                return;
            if (isRun_ACW == null || isRun_ACW.Length <= index || isRun_ACW[index] == false)
                return;

            if (outOfRange)
            {
                uiLbl_AcwNames[index].BackColor = ERR_BackColor;
                uiLbl_AcwNames[index].ForeColor = ERR_ForeColor;
            }
            else
            {
                uiLbl_AcwNames[index].BackColor = RUN_BCOLOR;
                uiLbl_AcwNames[index].ForeColor = RUN_FCOLOR;
            }
        }

        #region CVS
        private Label[] uiLbl_CvsNames;
        private Label[] uiLbl_CvsPVs;
        private Label[] lblCvsSvs;
        private float[] _cvs_pv;
        private float[] _cvs_sv;
        private string _cvs_unit;


        public string CVS_PvString
        {
            get
            {
                var ret = new StringBuilder();
                if (_cvs_pv == null)
                    return null;

                foreach (var item in _cvs_pv)
                {
                    ret.Append(item.ToString());
                    ret.Append(",");
                }
                ret.Remove(ret.Length - 1, 1);
                return ret.ToString();
            }
        }
        public string CVS_SvString
        {
            get
            {
                if (_cvs_sv == null)
                    return null;

                var sb = new StringBuilder();
                for (int i = 0; i < _cvs_sv.Length; i++)
                {
                    sb.Append(_cvs_sv[i].ToString());
                    sb.Append(",");
                }
                sb.Remove(sb.Length - 1, 1);

                return sb.ToString();
            }
        }
        public string CVS_Unit
        {
            get
            {
                return _cvs_unit;
            }
        }
        public int GetCvsCount { get => _cvs_pv != null ? _cvs_pv.Length : 0; }

        public float GetCvsPv(int index)
        {
            if (_cvs_pv != null && index < _cvs_pv.Length)
                return _cvs_pv[index];
            else
                return 0;
        }


        public void CVS_UpdatePV(int index, string v)
        {
            if (uiLbl_CvsPVs.Length > index)
            {
                try
                {
                    float oldVal = _cvs_pv[index];
                    _cvs_pv[index] = (float)Convert.ToDouble(v);

                    if (oldVal != _cvs_pv[index])
                    {
                        OnValueChanged_CVS();
                        OnChangedCvSpeedPV(index, _cvs_pv[index]);
                    }
                }
                catch
                {
                }
                uiLbl_CvsPVs[index].Text = v + " " + _cvs_unit;
            }
        }

        public void CVS_UpdateSV(int index, string v)
        {
            if (lblCvsSvs.Length > index)
            {
                try
                {
                    float oldVal = _cvs_sv[index];
                    _cvs_sv[index] = (float)Convert.ToDouble(v);
                    if (oldVal != _cvs_sv[index])
                    {
                        OnValueChanged_CVS();
                        OnChangedCvSpeedSV(index, _cvs_sv[index]);
                    }
                }
                catch
                {
                }

                // 화면에 보여주는 부분.
                lblCvsSvs[index].Text = $"{v} {_cvs_unit}";
            }
        }

        public void CVS_UpdateState(int index, bool run)
        {
            if (uiLbl_CvsNames.Length > index)
            {
                isRun_CVS[index] = run;
                uiLbl_CvsNames[index].BackColor = run ? RUN_BCOLOR : STOP_BCOLOR;
                uiLbl_CvsNames[index].ForeColor = run ? RUN_FCOLOR : STOP_FCOLOR;
            }
        }

        public int CVS_GetCount()
        {
            return uiLbl_CvsPVs.Length;
        }

        /// <summary>
        /// 260407 ssy SKH ICN 2F N70E103M 컨베이어 속도 설정 로그 추가
        /// 컨베이어 설정 값 반환
        /// </summary>
        /// <param name="separator"></param>
        /// <returns></returns>
        public string CVS_GetSvString(string separator)
        {
            string ret = "";
            if (_cvs_sv != null)
            {
                for (int i = 0; i < _cvs_sv.Length; i++)
                {
                    ret += _cvs_sv[i].ToString();
                    if (i != _cvs_sv.Length - 1)
                    {
                        ret += separator;
                    }
                }
            }
            return ret;
        }

        public string CVS_GetPvString(string separator)
        {
            string ret = "";
            if (_cvs_pv != null)
            {
                for (int i = 0; i < _cvs_pv.Length; i++)
                {
                    ret += _cvs_pv[i].ToString();
                    if (i != _cvs_pv.Length - 1)
                    {
                        ret += separator;
                    }
                }
            }
            return ret;
        }

        public string CVS_GetString(int i)
        {
            if (_cvs_pv != null && _cvs_pv.Length > i)
            {
                return _cvs_pv[i].ToString();
            }
            return "0";
        }

        public string CVS_GetStringForFDC()
        {
            string ret = "";
            if (_cvs_pv != null && _cvs_pv.Length > 0)
            {
                ret += "BeltSpeed=" + _cvs_pv[0].ToString();
            }
            return ret;
        }

        private void CVS_ResizePanel(ref int ww, int cvsLength, int width)
        {
            if (cvsLength == 0) return;

            panel2.Width = width * cvsLength - 5;
            panel3.Width = width * cvsLength - 5;
            panel4.Width = width * cvsLength - 5;

            panel2.Location = new Point(labelConveyorPanelSec.Right/*.Location.X + labelConveyorPanelSec.Width*/, labelConveyorPanelSec.Location.Y);
            panel3.Location = new Point(labelConveyorPanelPv.Right/*.Location.X + labelConveyorPanelPv.Width*/, labelConveyorPanelPv.Location.Y);
            panel4.Location = new Point(labelConveyorPanelSv.Right/*.Location.X + labelConveyorPanelSv.Width*/, labelConveyorPanelSv.Location.Y);

            ww = panel4.Right/*panel4.Location.X + panel4.Width*/;
        }

        private void CVS_ResizeControls(int cvsLength)
        {
            if (cvsLength == 0) return;

            int xoffset = OFFSET;
            int pieceWidth = (panel2.Width / cvsLength) - xoffset;

            for (int i = 0; i < uiLbl_CvsNames.Length; i++)
            {
                uiLbl_CvsNames[i].Size = new Size(pieceWidth, panel2.Height);
                uiLbl_CvsNames[i].Location = new Point(xoffset, 0);

                uiLbl_CvsPVs[i].Size = new Size(pieceWidth, panel2.Height + 5);
                uiLbl_CvsPVs[i].Location = new Point(xoffset, 0);

                lblCvsSvs[i].Size = new Size(pieceWidth, panel2.Height + 5);
                lblCvsSvs[i].Location = new Point(xoffset, 0);

                xoffset += pieceWidth + OFFSET;
            }
        }

        private void CVS_InitUI()
        {
            if (Main.CVS_NAMES != null && Main.CVS_NAMES.Length != 0)
            {
                int length = Main.CVS_NAMES.Length;
                uiLbl_CvsNames = new Label[length];
                uiLbl_CvsPVs = new Label[length];
                _cvs_pv = new float[length];
                _cvs_sv = new float[length];
                lblCvsSvs = new Label[length];

                panel2.Location = new Point(labelConveyorPanelSec.Location.X + labelConveyorPanelSec.Width, labelConveyorPanelSec.Location.Y);
                panel3.Location = new Point(labelConveyorPanelPv.Location.X + labelConveyorPanelPv.Width, labelConveyorPanelSec.Location.Y);
                panel4.Location = new Point(labelConveyorPanelSv.Location.X + labelConveyorPanelSv.Width, labelConveyorPanelSec.Location.Y);

                int panelWidth = panel2.Width;
                int xoffset = OFFSET;
                int pieceWidth = (panelWidth / length) - xoffset;

                for (int i = 0; i < length; i++)
                {
                    uiLbl_CvsNames[i] = GetLabel(Main.CVS_NAMES[i].Trim(), xoffset, pieceWidth, panel2.Height + 5);
                    uiLbl_CvsPVs[i] = GetVLabel(xoffset, pieceWidth, panel2.Height + 5);
                    lblCvsSvs[i] = GetVLabel(xoffset, pieceWidth, panel2.Height + 5);
                    _cvs_pv[i] = 0f;

                    panel2.Controls.Add(uiLbl_CvsNames[i]);
                    panel3.Controls.Add(uiLbl_CvsPVs[i]);
                    panel4.Controls.Add(lblCvsSvs[i]);

                    xoffset += pieceWidth + OFFSET;
                }
            }
        }

        private void CVS_SetUnit()
        {
            _cvs_unit = PREF.Get().GetCvsUnitString() + "/min";

            var unit = PREF.Get().SetCvsUnit;
            var unitString = "";

            if (unit == PREF.CVS_CM)
            {
                panel1.BackgroundImage = global::TSM_Reflow.Properties.Resources.conveyorCM;
                unitString = "cm/min";
            }
            else if (unit == PREF.CVS_INCH)
            {
                panel1.BackgroundImage = global::TSM_Reflow.Properties.Resources.conveyorINCH;
                unitString = "inch/min";
            }
            else if (unit == PREF.CVS_M)
            {
                panel1.BackgroundImage = global::TSM_Reflow.Properties.Resources.conveyorM;
                unitString = "m/min";
            }
            else if (unit == PREF.CVS_mm)
            {
                panel1.BackgroundImage = Properties.Resources.conveyorMM;
                unitString = "mm/min";
            }

            PV.Get.CvsUnit = unitString;
            CVSpeedUnitChanged?.Invoke(this, unitString);
        }

        public void UpdateConveyorSpeedPulse(int cvsPulse)
        {
            //if (PREF2.Get.NewPcbDropSettingsUsed)
            {
                uiLbl_CvsNames[0].Text = $"{Main.CVS_NAMES[0].Trim()} [{cvsPulse}]";
            }
        }
        #endregion

        #region CVW
        private Label[] LblCvwNames;
        private Label[] LblCvwPVs;
        private Label[] LblCvwSVs;
        private decimal[] _cvw_pv;
        private decimal[] _cvw_sv;

        public int CvwCount
        {
            get
            {
                return _cvw_pv != null ? _cvw_pv.Length : 0;
            }
        }

        public string CVW_PvString
        {
            get
            {
                var ret = new StringBuilder();
                if (_cvw_pv == null)
                    return null;

                foreach (var item in _cvw_pv)
                {
                    ret.Append(item.ToString());
                    ret.Append(",");
                }
                ret.Remove(ret.Length - 1, 1);

                return ret.ToString();
            }
        }

        public string CVW_SvString
        {
            get
            {
                var sb = new StringBuilder();
                if (_cvw_sv == null)
                    return null;

                for (int i = 0; i < _cvw_sv.Length; i++)
                {
                    sb.Append(_cvw_sv[i].ToString());
                    sb.Append(",");
                }
                sb.Remove(sb.Length - 1, 1);

                return sb.ToString();
            }
        }

        public string CVW_Unit { get { return "mm"; } }

        public decimal[] CVW_PVs { get { return _cvw_pv; } }

        public decimal GetCvwPv(int index)
        {
            if (_cvw_pv != null && index < _cvw_pv.Length)
                return _cvw_pv[index];
            else
                return 0;
        }

        public void CVW_UpdateSV(int index, string v)
        {
            if (index < LblCvwSVs?.Length)
            {
                try
                {
                    var oldVal = _cvw_sv[index];
                    _cvw_sv[index] = v.TryToDeciaml();
                    if (oldVal != _cvw_sv[index])
                    {
                        OnValueChanged_CVW();
                        OnChangedCvWidthSV(index, v.ToFloat());
                    }
                }
                catch
                {
                }

                LblCvwSVs[index].Text = v + " mm";
            }
        }

        public void CVW_UpdatePV(int index, string v)
        {
            if (index < LblCvwPVs?.Length)
            {
                try
                {
                    var oldVal = _cvw_pv[index];

                    _cvw_pv[index] = v.TryToDeciaml();

                    if (oldVal != _cvw_pv[index])
                    {
                        OnValueChanged_CVW();
                        OnChangedCvWidthPV(index, v.ToFloat());
                    }
                }
                catch
                {
                }

                LblCvwPVs[index].Text = v + " mm";
                CVWidthUnitChanged?.Invoke(null, "mm");
            }
        }

        public void CVW_UpdateState(int index, bool run)
        {
            if (index < LblCvwNames?.Length)
            {
                if (run)
                {
                    isRun_CVW[index] = true;
                    LblCvwNames[index].BackColor = RUN_BCOLOR;
                    LblCvwNames[index].ForeColor = RUN_FCOLOR;
                }
                else
                {
                    isRun_CVW[index] = false;
                    LblCvwNames[index].BackColor = STOP_BCOLOR;
                    LblCvwNames[index].ForeColor = STOP_FCOLOR;
                }
            }
        }

        public string CVW_GetPvString(string separator)
        {

            if (_cvw_pv != null)
            {
                string ret = "";

                for (int i = 0; i < _cvw_pv.Length; i++)
                {
                    ret += _cvw_pv[i].ToString();

                    if (i != _cvw_pv.Length - 1)
                    {
                        ret += separator;
                    }
                }

                return ret;
            }
            return null;
        }

        public bool IsNotCvwSvEqualPv()
        {
            for (int i = 0; i < _cvw_sv?.Length; i++)
            {
                if (Math.Round(Math.Abs(_cvw_pv[i] - _cvw_sv[i]), 2) > PV.Get.D159CvwTolerance)
                {
                    return true;
                }
            }
            return false;
        }

        public bool IsNotCvwSvEqualPv(int i)
        {
            if (LblCvwPVs != null && LblCvwPVs.Length > i)
            {
                if (Math.Round(Math.Abs(_cvw_pv[i] - _cvw_sv[i]), 2) > PV.Get.D159CvwTolerance)
                {
                    return true;
                }
            }
            return false;
        }

        private void CVW_InitUI()
        {
            bool hasCvw = Main.CVW_NAMES != null && Main.CVW_NAMES.Length != 0;
            if (hasCvw)
            {
                int length = Main.CVW_NAMES.Length;
                LblCvwNames = new Label[length];
                LblCvwPVs = new Label[length];
                _cvw_pv = new decimal[length];
                _cvw_sv = new decimal[length];

                LblCvwSVs = new Label[length];

                panel5.Location = new Point(panel2.Location.X + panel2.Width, panel2.Location.Y);
                panel6.Location = new Point(panel3.Location.X + panel3.Width, panel3.Location.Y);
                panel7.Location = new Point(panel4.Location.X + panel4.Width, panel4.Location.Y);

                int panelWidth = panel5.Width;
                int xoffset = OFFSET;
                int pieceWidth = (panelWidth / length) - xoffset;

                for (int i = 0; i < length; i++)
                {
                    LblCvwNames[i] = GetLabel(Main.CVW_NAMES[i].Trim(), xoffset, pieceWidth, panel5.Height + 5);
                    //labelCVWName[i].BackColor = RUN_BCOLOR;
                    //labelCVWName[i].ForeColor = RUN_FCOLOR;
                    _cvw_pv[i] = 0m;
                    _cvw_sv[i] = 0m;
                    LblCvwPVs[i] = GetVLabel(xoffset, pieceWidth, panel5.Height + 5);
                    LblCvwSVs[i] = GetVLabel(xoffset, pieceWidth, panel5.Height + 5);

                    panel5.Controls.Add(LblCvwNames[i]);
                    panel6.Controls.Add(LblCvwPVs[i]);
                    panel7.Controls.Add(LblCvwSVs[i]);

                    xoffset += pieceWidth + OFFSET;
                }
            }
            panel5.Visible = hasCvw;
            panel6.Visible = hasCvw;
            panel7.Visible = hasCvw;
        }

        private void CVW_ResizePanel(ref int ww, int cvwLength, int width)
        {
            if (cvwLength == 0) return;

            panel5.Width = width * cvwLength - 5;
            panel6.Width = width * cvwLength - 5;
            panel7.Width = width * cvwLength - 5;
            panel5.Location = new Point(panel2.Right/*.Location.X + panel2.Width*/, panel2.Location.Y);
            panel6.Location = new Point(panel3.Right/*.Location.X + panel3.Width*/, panel3.Location.Y);
            panel7.Location = new Point(panel4.Right/*.Location.X + panel4.Width*/, panel4.Location.Y);

            ww = panel7.Right/*.Location.X + panel7.Width*/;
        }

        private void CVW_ResizeControls(int cvwLength)
        {
            if (cvwLength == 0) return;

            var xoffset = OFFSET;
            var pieceWidth = (panel5.Width / cvwLength) - xoffset;

            for (int i = 0; i < LblCvwNames.Length; i++)
            {
                LblCvwNames[i].Size = new Size(pieceWidth, panel2.Height);
                LblCvwNames[i].Location = new Point(xoffset, 0);

                LblCvwPVs[i].Size = new Size(pieceWidth, panel2.Height + 5);
                LblCvwPVs[i].Location = new Point(xoffset, 0);

                LblCvwSVs[i].Size = new Size(pieceWidth, panel2.Height + 5);
                LblCvwSVs[i].Location = new Point(xoffset, 0);

                xoffset += pieceWidth + OFFSET;
            }
        }
        #endregion

        #region ACW
        Label[] uiLbl_AcwNames;
        Label[] uiLbl_AcwPVs;
        Label[] uiLbl_AcwSVs;
        private float[] _acw_pvs = new float[2];
        private float[] _acw_svs = new float[2];

        public int ACW_Count
        {
            get
            {
                return _acw_pvs != null ? _acw_pvs.Length : 0;
            }
        }
        public string ACW_PvString
        {
            get
            {
                var sb = new StringBuilder();
                if (_acw_pvs == null)
                    return null;

                for (int i = 0; i < _acw_pvs.Length; i++)
                {
                    sb.Append(_acw_pvs[i].ToString("0.#"));
                    sb.Append(",");
                }
                if (sb.Length > 1)
                    sb.Remove(sb.Length - 1, 1);

                return sb.ToString();
            }
        }
        public string ACW_SvString
        {
            get
            {
                var sb = new StringBuilder();
                if (_acw_svs == null)
                    return null;

                for (int i = 0; i < _acw_svs.Length; i++)
                {
                    sb.Append(_acw_svs[i].ToString("0.#"));
                    sb.Append(",");
                }
                if (sb.Length > 1)
                    sb.Remove(sb.Length - 1, 1);

                return sb.ToString();
            }
        }
        public string ACW_Unit { get { return "mm"; } }
        public float[] ACW_PVs { get { return _acw_pvs; } }
        public float[] ACW_SVs { get { return _acw_svs; } }


        public void ACW_UpdateState(int id, bool active)
        {
            if (!PREF.Get().AcwUsed)
                return;

            if (uiLbl_AcwNames == null) return;

            isRun_ACW[id] = active;
            uiLbl_AcwNames[id].BackColor = active ? RUN_BCOLOR : STOP_BCOLOR;
            uiLbl_AcwNames[id].ForeColor = active ? RUN_FCOLOR : STOP_FCOLOR;
        }

        public void ACW_UpdateSV(int id, decimal val)
        {
            if (!PREF.Get().AcwUsed)
                return;

            if (uiLbl_AcwSVs == null || id >= 2) return;
            _acw_svs[id] = (float)val;
            uiLbl_AcwSVs[id].Text = $"{val:0.#} {ACW_Unit}";
        }

        public void ACW_UpdatePV(int id, decimal val)
        {
            if (!PREF.Get().AcwUsed)
                return;

            if (uiLbl_AcwPVs == null || id >= 2) return;
            _acw_pvs[id] = (float)val;
            uiLbl_AcwPVs[id].Text = $"{val:0.#} {ACW_Unit}";
        }

        public bool? ACW_IsNotStandby(int i)
        {
            if (!PREF.Get().AcwUsed)
                return false;

            if (i < _acw_svs?.Length && i < _acw_pvs?.Length)
            {
                if (Math.Round(Math.Abs(_acw_pvs[i] - _acw_svs[i]), 2) > (float)PV.Get.AcwTolerance)
                    return true;
            }
            return false;
        }

        public bool ACW_IsNotStandby()
        {
            if (!PREF.Get().AcwUsed)
                return false;

            for (var i = 0; i < _acw_svs?.Length && i < _acw_pvs?.Length; i++)
            {
                if (Math.Round(Math.Abs(_acw_pvs[i] - _acw_svs[i]), 2) > (float)PV.Get.AcwTolerance)
                    return true;
            }
            return false;
        }


        private void ACW_InitUI()
        {
            if (PREF.Get().AcwUsed)
            {
                var length = PREF.Get().AcwCnt;
                uiLbl_AcwNames = new Label[length];
                uiLbl_AcwPVs = new Label[length];
                uiLbl_AcwSVs = new Label[length];

                uiPnl_AcwTL.Location = new Point(panel5.Right/*panel5.Location.X + panel5.Width*/, panel2.Location.Y);
                uiPnl_AcwPV.Location = new Point(panel6.Right/*panel6.Location.X + panel6.Width*/, panel3.Location.Y);
                uiPnl_AcwSV.Location = new Point(panel7.Right/*panel7.Location.X + panel7.Width*/, panel4.Location.Y);

                int panelWidth = panel5.Width;
                int xoffset = OFFSET;
                int pieceWidth = (panelWidth /*/ length*/) - xoffset;

                for (int i = 0; i < length; i++)
                {
                    uiLbl_AcwNames[i] = GetLabel(PREF.Get().AcwNames[i], xoffset, pieceWidth, panel5.Height + 5);
                    uiLbl_AcwPVs[i] = GetVLabel(xoffset, pieceWidth, panel5.Height + 5);
                    uiLbl_AcwSVs[i] = GetVLabel(xoffset, pieceWidth, panel5.Height + 5);

                    uiPnl_AcwTL.Controls.Add(uiLbl_AcwNames[i]);
                    uiPnl_AcwPV.Controls.Add(uiLbl_AcwPVs[i]);
                    uiPnl_AcwSV.Controls.Add(uiLbl_AcwSVs[i]);

                    xoffset += pieceWidth + OFFSET;
                }
            }

            uiPnl_AcwTL.Visible = PREF.Get().AcwUsed;
            uiPnl_AcwPV.Visible = PREF.Get().AcwUsed;
            uiPnl_AcwSV.Visible = PREF.Get().AcwUsed;
        }

        private void ACW_ResizeControls(int acwLength)
        {
            if (!PREF.Get().AcwUsed) return;
            if (acwLength == 0) return;

            var xoffset = OFFSET;
            var pieceWidth = (uiPnl_AcwTL.Width / acwLength) - xoffset;

            for (int i = 0; i < uiLbl_AcwNames.Length; i++)
            {
                uiLbl_AcwNames[i].Size = new Size(pieceWidth, panel2.Height);
                uiLbl_AcwNames[i].Location = new Point(xoffset, 0);

                uiLbl_AcwPVs[i].Size = new Size(pieceWidth, panel2.Height + 5);
                uiLbl_AcwPVs[i].Location = new Point(xoffset, 0);

                uiLbl_AcwSVs[i].Size = new Size(pieceWidth, panel2.Height + 5);
                uiLbl_AcwSVs[i].Location = new Point(xoffset, 0);

                xoffset += pieceWidth + OFFSET;
            }
        }

        private void ACW_ResizePanel(ref int ww, int acwLength, int width)
        {
            if (!PREF.Get().AcwUsed) return;
            if (acwLength == 0) return;

            uiPnl_AcwTL.Width = width * acwLength - 5;
            uiPnl_AcwPV.Width = width * acwLength - 5;
            uiPnl_AcwSV.Width = width * acwLength - 5;

            uiPnl_AcwTL.Location = new Point(panel5.Right/*.Location.X + panel5.Width*/, panel5.Location.Y);
            uiPnl_AcwPV.Location = new Point(panel6.Right/*.Location.X + panel6.Width*/, panel6.Location.Y);
            uiPnl_AcwSV.Location = new Point(panel7.Right/*.Location.X + panel7.Width*/, panel7.Location.Y);

            ww = uiPnl_AcwSV.Right/*.Location.X + uiPnl_AcwSV.Width*/;

        }
        #endregion
    }
}
