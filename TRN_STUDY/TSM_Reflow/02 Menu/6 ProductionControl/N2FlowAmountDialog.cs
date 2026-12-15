using System;
using System.Drawing;
using System.Windows.Forms;

using TSM_Reflow.Controls;

using TsmReference;

namespace TSM_Reflow.ProductionControl
{
    public partial class NitrogenConsumptionViewer : Form
    {
        private const int WIDTH = 41;
        private Main main;

        private Label[] monthViewLabels = new Label[12];
        private Label[] monthElectricLabels = new Label[12];
        private Label[] dayLabels = new Label[31];

        private ulong avgmonth = 0;
        private ulong avgmonthcount = 0;
        private ulong avgday = 0;
        private ulong avgdaycount = 0;

        public NitrogenConsumptionViewer(Main main)
        {
            InitializeComponent();

            monthViewLabels[0] = labelM1;
            monthViewLabels[1] = labelM2;
            monthViewLabels[2] = labelM3;
            monthViewLabels[3] = labelM4;
            monthViewLabels[4] = labelM5;
            monthViewLabels[5] = labelM6;
            monthViewLabels[6] = labelM7;
            monthViewLabels[7] = labelM8;
            monthViewLabels[8] = labelM9;
            monthViewLabels[9] = labelM10;
            monthViewLabels[10] = labelM11;
            monthViewLabels[11] = labelM12;

            monthElectricLabels[0] = labelmonth1;
            monthElectricLabels[1] = labelmonth2;
            monthElectricLabels[2] = labelmonth3;
            monthElectricLabels[3] = labelmonth4;
            monthElectricLabels[4] = labelmonth5;
            monthElectricLabels[5] = labelmonth6;
            monthElectricLabels[6] = labelmonth7;
            monthElectricLabels[7] = labelmonth8;
            monthElectricLabels[8] = labelmonth9;
            monthElectricLabels[9] = labelmonth10;
            monthElectricLabels[10] = labelmonth11;
            monthElectricLabels[11] = labelmonth12;

            dayLabels[0] = labelday1;
            dayLabels[1] = labelday2;
            dayLabels[2] = labelday3;
            dayLabels[3] = labelday4;
            dayLabels[4] = labelday5;
            dayLabels[5] = labelday6;
            dayLabels[6] = labelday7;
            dayLabels[7] = labelday8;
            dayLabels[8] = labelday9;
            dayLabels[9] = labelday10;
            dayLabels[10] = labelday11;
            dayLabels[11] = labelday12;
            dayLabels[12] = labelday13;
            dayLabels[13] = labelday14;
            dayLabels[14] = labelday15;
            dayLabels[15] = labelday16;
            dayLabels[16] = labelday17;
            dayLabels[17] = labelday18;
            dayLabels[18] = labelday19;
            dayLabels[19] = labelday20;
            dayLabels[20] = labelday21;
            dayLabels[21] = labelday22;
            dayLabels[22] = labelday23;
            dayLabels[23] = labelday24;
            dayLabels[24] = labelday25;
            dayLabels[25] = labelday26;
            dayLabels[26] = labelday27;
            dayLabels[27] = labelday28;
            dayLabels[28] = labelday29;
            dayLabels[29] = labelday30;
            dayLabels[30] = labelday31;

            this.main = main;
            InitializeUI();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool ret = base.ProcessCmdKey(ref msg, keyData);
            if (!ret) {
                if (keyData == (Keys.Escape)) {
                    if (BtnClose.Text.Equals(Langs.BUTTON_CLOSE)) {
                        this.DialogResult = DialogResult.Cancel;
                        return true;
                    }
                    else if (keyData == (Keys.F1)) {
                        Main.ShowDialog_Help(6);
                    }
                }
            }
            return ret;
        }

        private void Dialog_Shown(object sender, EventArgs e)
        {
            this.Location = new Point(0, 0);
            this.Text = Langs.FLOW_RATE_STATUS;
            BtnReset.Text = Langs.ALARM_LELVEL_SETUP_DEFALUT;
            BtnPrint.Text = Langs.PRINT;
            BtnClose.Text = Langs.BUTTON_CLOSE;
            label1.Text = Langs.FLOWRATE_USAGE_AND_AGGREGATE;
            label14.Text = Langs.MONTHLY_FLOW_RATE;
            label15.Text = Langs.DAYS_FLOW_RATE;
            label13.Text = Langs.TOTAL;
            labelMonthAvg.Text = Langs.AVERAGE_MONTHLY_FLOW_CONSUMPTION;
            labelDayAvg.Text = Langs.AVERAGE_DAILY_FLOW_CONSUMPTION;

            chart2.Titles[0].Text = Langs.MONTHLY_FLOW_RATE + "[㎘]";
            chart1.Titles[0].Text = Langs.DAYS_FLOW_RATE + "[" + FluxUnitString() + "]";
            chart2.Series[0].Name = Langs.FLOWRATE + "[㎘]";
            chart1.Series[0].Name = Langs.FLOWRATE + "[" + FluxUnitString() + "]";
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            if (BtnClose.Text.Equals(Langs.BUTTON_CLOSE)) {
                this.DialogResult = DialogResult.Cancel;
            }
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            ShowDialog_Print();
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            string message = Langs.MESSAGE_DO_YOU_WANT_TO_INITIALIZE_THE_DATA;
            if (DialogResult.OK == MessageBox.Show(message, "TSM Reflow", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk)) {
                avgmonth = 0;
                avgmonthcount = 0;
                avgday = 0;
                avgdaycount = 0;

                main._plcPort.Write(
                    new int[] {
                        (int)DM.D4171_ResetAccumulatedFlow,
                        (int)DM.D4171_ResetAccumulatedFlow
                    },
                    new string[] {
                        "0001",
                        "0000"
                    });

                Timer timer = new Timer();
                timer.Interval = 2000;
                timer.Enabled = false;
                timer.Tick += delegate {
                    timer.Enabled = false;
                    main._plcPort.ReadN2FlowMemorys();
                };
                timer.Enabled = true;

            }
        }
        
        public void Initialize()
        {
            InitializeUI();

            avgmonth = 0;
            avgmonthcount = 0;
            avgday = 0;
            avgdaycount = 0;

            main._plcPort.ReadN2FlowMemorys();

            BtnClose.Enabled = false;
            BtnPrint.Enabled = false;
            BtnReset.Enabled = false;
        }

        private void InitializeUI()
        {
            DateTime Tempnow = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01"));

            int cyear = Tempnow.Year;
            int pyear = cyear - 1;

            labelCurrentYear.Text = cyear.ToString();
            labelPreviousYear.Text = pyear.ToString();

            //Tempnow.Month
            for (int i = 0; i < monthViewLabels.Length; i++) {
                monthViewLabels[i].Text = (i < Tempnow.Month) ? ((cyear - 2000) + Langs.THE_YEAR + "/" + (i + 1) + Langs.THE_MONTH) : ((pyear - 2000) + Langs.THE_YEAR + "/" + (i + 1) + Langs.THE_MONTH);
            }

            int today = DateTime.Now.Day;
            int todaymonth = Tempnow.Month;
            int premonth = Tempnow.AddDays(-1).Month;
            int monthday = Tempnow.AddDays(-1).Day;
            int day = 0;
            Label l = null;
            
            for (int i = 0; i < dayLabels.Length; i++) {
                day = i + 1;
                l = (Label)customPanel1.Controls["label1" + (10 + i)];
                l.Text = (day <= today ? todaymonth : premonth) + "/" + day;
                l.BackColor = day == today ? Color.LightBlue : SystemColors.ControlLight;
                l.Visible = day <= today || monthday > i;
                dayLabels[i].Visible = day <= today || monthday > i;
            }
        }

        public void UpdateData(int address, ulong value)
        {
            if (address.Inside(DM.D4600_AccumulatedFlow_Jan, 45)) {
                if (address == (int)DM.D4600_AccumulatedFlow_Jan) {
                    chart1.Series[0].Points.Clear();
                    chart2.Series[0].Points.Clear();
                }
                int index = address - (int)DM.D4600_AccumulatedFlow_Jan;
                if (index % 4 == 0) {
                    int ii = index / 4;
                    if (value != 0) {
                        avgmonth += value;
                        avgmonthcount++;
                    }
                    monthElectricLabels[ii].Text = format(value);
                    if (chart2.Series[0].Points.Count > ii) {
                        chart2.Series[0].Points[ii].YValues[0] = Math.Round(value / 1000d, 1);
                    }
                    else {
                        chart2.Series[0].Points.AddXY(0, Math.Round(value / 1000d, 1));
                        chart2.Series[0].Points[ii].AxisLabel = monthViewLabels[ii].Text;
                    }
                }
            }
            else if (address.Inside(DM.D4900_AccumulatedFlow_Day01, 61)) {
                int index = address - (int)DM.D4900_AccumulatedFlow_Day01;
                if (index % 2 == 0) {
                    int ii = index / 2;
                    if (value != 0) {
                        avgday += value;
                        avgdaycount++;
                    }
                    dayLabels[ii].Text = GetDay(value);
                    if (dayLabels[ii].Visible) {
                        if (chart1.Series[0].Points.Count > ii) {
                            chart1.Series[0].Points[ii].YValues[0] = Math.Round(value / 1000d, 1);
                        }
                        else {
                            chart1.Series[0].Points.AddXY(0, Math.Round(value / 1000d, 1));
                            chart1.Series[0].Points[ii].AxisLabel = ((Label)customPanel1.Controls["label1" + (10 + ii)]).Text;
                        }
                    }
                }
                if (address == (int)DM.D4960_AccumulatedFlow_Day31) {
                    BtnClose.Enabled = true;
                    BtnPrint.Enabled = true;
                    BtnReset.Enabled = true;

                    if (avgmonthcount > 0) {
                        labelMonthAvg.Text = Langs.THE_AVERGAE_MONTHLY_FLOW_RATE + " " + format(avgmonth / avgmonthcount);
                    }
                    else {
                        labelMonthAvg.Text = Langs.THE_AVERGAE_MONTHLY_FLOW_RATE + " " + format(0);
                    }
                    if (avgdaycount > 0) {
                        labelDayAvg.Text = Langs.THE_AVERGAE_DAILY_FLOW_RATE + " " + GetDay(avgday / avgdaycount);
                    }
                    else {
                        labelDayAvg.Text = Langs.THE_AVERGAE_DAILY_FLOW_RATE + " " + GetDay(0);
                    }
                }
            }
            else if (address == (int)DM.D4740_AccumulatedFlow_Total12Months) {
                labelmonthtotal.Text = format(value);
            }
            else if (address == (int)DM.D4750_AccumulatedFLow_LastYear) {
                label26.Text = format(value);
            }
            else if (address == (int)DM.D4760_AccumulatedFlow_ThisYear) {
                label25.Text = format(value);
            }
        }

        public string format(ulong v)
        {
            return string.Format("{0:#,0}", Math.Round(v / 1000d, 1)) + " ㎘";
        }

        private string GetDay(ulong day)
        {
            return string.Format("{0:#,0.#}", Math.Round(day / 1000d, 1)) + " " + FluxUnitString();
        }

        private string FluxUnitString()
        {
            return "㎘";
        }

        private void ShowDialog_Print()
        {
            var psd = new PageSetupDialog();
            var ppd = new PrintPreviewDialog();
            var pd = new System.Drawing.Printing.PrintDocument();

            psd.Document = pd;
            ppd.Document = pd;
            psd.PageSettings.Landscape = true;

            if (psd.ShowDialog() == DialogResult.OK) {
                ppd.Document.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.PrintPreviewDialog_Document_PrintPage);
                ppd.ShowDialog(this);
            }
        }

        private void PrintPreviewDialog_Document_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Bitmap bitmap = new Bitmap(this.customPanel9.Width + 100, this.customPanel9.Height + 20);
            
            customPanel9.DrawToBitmap(bitmap, new Rectangle(new Point(this.customPanel9.Location.X, this.customPanel9.Location.Y), new Size(bitmap.Width, bitmap.Height)));
            
            Image img = bitmap.GetThumbnailImage((int)(e.MarginBounds.Width), (int)(e.MarginBounds.Height), null, IntPtr.Zero);
            
            e.Graphics.DrawImage((Image)img, e.PageSettings.Margins.Left, 0);
            
            img.Dispose();
        }

    }
}
