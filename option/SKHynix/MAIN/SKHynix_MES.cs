using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;
using HSMS;
using System.Threading.Tasks;

namespace SKHynix
{
    public partial class SKHynix_MES : GEMDialog
    {
        //private readonly NLogger<SKHynix_MES> SkHynixMesLogger = NLogger<SKHynix_MES>.GetLogger("SKHynix\\SECSGEM");

        public event TEvent<int, bool, string> BarcodeOK;
        public event TEvent<string> DoChangeover;
        public event TEvent<int, int> DummyQuantityChanged;
        public event TEvent<String> EqModeChanged;

        private IRF reflowEvents;
        public string JobName { private get; set; } = "";
        private bool isStarted;

        protected enum CEID
        {
            SubLoad1 = 1000,
            SubLoad2,
            SubLoad3,
            SubLoad4,

            SubUnload1 = 1004,
            SubUnload2,
            SubUnload3,
            SubUnload4,

            DummyChange = 1008,
            EqpChange,
            RecipeSelect,
            RecipeSave,
            RecipeCreate,
        }

        public SKHynix_MES(IRF events) : base()
        {
            reflowEvents = events;

            uiGEM.CommRequest = 60;

            uiGEM.SetTimeFormat(16); //Timeformat 설정 12자리와 16자리

            uiGEM.SetLogFile(@"C:\Log\GEM\GEM.LOG");   // LOG 저장 경로 설정

            uiGEM.SetLogRetention(30);                    // LOG 저장 일수 설정 

            uiGEM.SetFormatFile(@"CFGs\FORMAT.SML");		// FORMAT 화일 설정

            uiGEM.SetFormatCheck(1);                      // FORMAT CHECK 유/무 설정 

            SetSpoolingUIEnable(false);

            RegisterEvents();
        }

        public override void BeginProcess()
        {
            if (isStarted)
                return;

            base.BeginProcess();

            isStarted = true;
        }

        public override void EndProcess()
        {
            if (!isStarted)
                return;

            uiGEM?.Stop();
            base.EndProcess();

            SV.Set();

            TEVENT.Unsubscribe(ref DoChangeover);
            TEVENT.Unsubscribe(ref BarcodeOK);

            UnregisterEvents();

            isStarted = false;
        }

        protected override void UpdateUI_Offline()
        {
            base.UpdateUI_Offline();

            PV.Get().CtrlMode = PV.CTRL_MODE.Offline;
            SVID_SetValue(1025, (int)PV.CTRL_MODE.Offline);

            //S6F11_ControlChange( "" );
            SendEvent(CEID.DummyChange);
        }

        protected override void UpdateUI_OnlineLocal()
        {
            base.UpdateUI_OnlineLocal();

            PV.Get().CtrlMode = PV.CTRL_MODE.OnlineLocal;
            SVID_SetValue(1025, (int)PV.CTRL_MODE.OnlineLocal);

            //S6F11_ControlChange( "" );
            SendEvent(CEID.DummyChange);
        }

        protected override void UpdateUI_OnlineRemote()
        {
            base.UpdateUI_OnlineRemote();

            PV.Get().CtrlMode = PV.CTRL_MODE.OnlineRemote;
            SVID_SetValue(1025, (int)PV.CTRL_MODE.OnlineRemote);

            //S6F11_ControlChange( "" );
            SendEvent(CEID.DummyChange);
        }

        protected override void OnRemoteCommand(int lMsgId)
        {
            string strCommand = "";
            int nParamCount = 0;

            nParamCount = uiGEM.GetRemoteCommand(lMsgId, ref strCommand);

            var id = lMsgId;
            var rcmd = strCommand;
            var cnt = nParamCount;

            //SkHynixMesLogger.Info( $"S2F41 \t| ID = {id} \t| RCMD = {rcmd} \t| CNT = {cnt}" );

            switch (rcmd)
            {
                case "SUB_CONFIRM_1":
                    S2F41_SUB_CONFIRM1(id, rcmd);
                    break;

                case "SUB_CONFIRM_2":
                    S2F41_SUB_CONFIRM2(id, rcmd);
                    break;

                case "SUB_CONFIRM_3":
                    S2F41_SUB_CONFIRM3(id, rcmd);
                    break;

                case "SUB_CONFIRM_4":
                    S2F41_SUB_CONFIRM4(id, rcmd);
                    break;

                case "PP_SELECT":
                    S2F41_PP_SELECT(id, rcmd);
                    break;

                default:
                    uiGEM.ReplyRemoteCommand(id, -2);
                    return;
            }

            //// @ ACK code.
            //// => 0 = ACKNOWLEDGE, COMMAND PERFORMED 
            //// => 1 = ACKNOWLEDGE, COMMAND WILL BE PERFORMED SOON 
            //// @ NACK code.
            //// => -1 = CANNOT PERFORM NOW 
            //// => -2 = PARAMETER IS INVALID 
            //// => -3 = ALREADY IN DESIRED CONDITION 
            //// => -4 = UNABLE TO PERFORM, INTERNAL ERROR OCCURRED 

            bool isValidate = true;
            if (isValidate)
            {
                uiGEM.ReplyRemoteCommand(id, 0);
            }
            else
            {
                uiGEM.ReplyRemoteCommand(id, -1);
            }
        }

        protected override void UiRdo_Start_Click(object sender, EventArgs e)
        {
            BeginProcess();
        }

        protected override void UiRdo_Stop_Click(object sender, EventArgs e)
        {
            EndProcess();
        }

        protected override void uiBtn_Option_Click(object sender, EventArgs e)
        {

        }

        protected override void AddSVID()
        {
            uiGEM?.AddSVID(1000, "IN LANE NO 1          ".TrimEnd(), "U4", "");
            uiGEM?.AddSVID(1001, "IN LANE NO 2          ".TrimEnd(), "U4", "");
            uiGEM?.AddSVID(1002, "IN LANE NO 3          ".TrimEnd(), "U4", "");
            uiGEM?.AddSVID(1003, "IN LANE NO 4          ".TrimEnd(), "U4", "");
            uiGEM?.AddSVID(1004, "IN SUB ID 1           ".TrimEnd(), "A", "");
            uiGEM?.AddSVID(1005, "IN SUB ID 2           ".TrimEnd(), "A", "");
            uiGEM?.AddSVID(1006, "IN SUB ID 3           ".TrimEnd(), "A", "");
            uiGEM?.AddSVID(1007, "IN SUB ID 4           ".TrimEnd(), "A", "");

            uiGEM?.AddSVID(1010, "OUT LANE NO 1         ".TrimEnd(), "U4", "");
            uiGEM?.AddSVID(1011, "OUT LANE NO 2         ".TrimEnd(), "U4", "");
            uiGEM?.AddSVID(1012, "OUT LANE NO 3         ".TrimEnd(), "U4", "");
            uiGEM?.AddSVID(1013, "OUT LANE NO 4         ".TrimEnd(), "U4", "");
            uiGEM?.AddSVID(1014, "OUT SUB ID 1          ".TrimEnd(), "A", "");
            uiGEM?.AddSVID(1015, "OUT SUB ID 2          ".TrimEnd(), "A", "");
            uiGEM?.AddSVID(1016, "OUT SUB ID 3          ".TrimEnd(), "A", "");
            uiGEM?.AddSVID(1017, "OUT SUB ID 4          ".TrimEnd(), "A", "");

            uiGEM?.AddSVID(1020, "SOFTVER               ".TrimEnd(), "A", "");
            uiGEM?.AddSVID(1021, "OUT TYPE              ".TrimEnd(), "U4", "");
            uiGEM?.AddSVID(1022, "RECIPE NAME           ".TrimEnd(), "A", "");
            uiGEM?.AddSVID(1023, "EQP STATUS            ".TrimEnd(), "U4", "");
            uiGEM?.AddSVID(1024, "DUMMY STATUS          ".TrimEnd(), "U4", "");
            uiGEM?.AddSVID(1025, "CONTROL STATUS        ".TrimEnd(), "U4", "");

            uiGEM?.AddSVID(1100, "H Zone Top Tmp PV 1", "F4", "℃");
            uiGEM?.AddSVID(1101, "H Zone Bot Tmp PV 1", "F4", "℃");
            uiGEM?.AddSVID(1102, "H Zone Top Tmp PV 2", "F4", "℃");
            uiGEM?.AddSVID(1103, "H Zone Bot Tmp PV 2", "F4", "℃");
            uiGEM?.AddSVID(1104, "H Zone Top Tmp PV 3", "F4", "℃");
            uiGEM?.AddSVID(1105, "H Zone Bot Tmp PV 3", "F4", "℃");
            uiGEM?.AddSVID(1106, "H Zone Top Tmp PV 4", "F4", "℃");
            uiGEM?.AddSVID(1107, "H Zone Bot Tmp PV 4", "F4", "℃");
            uiGEM?.AddSVID(1108, "H Zone Top Tmp PV 5", "F4", "℃");
            uiGEM?.AddSVID(1109, "H Zone Bot Tmp PV 5", "F4", "℃");
            uiGEM?.AddSVID(1110, "H Zone Top Tmp PV 6", "F4", "℃");
            uiGEM?.AddSVID(1111, "H Zone Bot Tmp PV 6", "F4", "℃");
            uiGEM?.AddSVID(1112, "H Zone Top Tmp PV 7", "F4", "℃");
            uiGEM?.AddSVID(1113, "H Zone Bot Tmp PV 7", "F4", "℃");
            uiGEM?.AddSVID(1114, "H Zone Top Tmp PV 8", "F4", "℃");
            uiGEM?.AddSVID(1115, "H Zone Bot Tmp PV 8", "F4", "℃");
            uiGEM?.AddSVID(1116, "H Zone Top Tmp PV 9", "F4", "℃");
            uiGEM?.AddSVID(1117, "H Zone Bot Tmp PV 9", "F4", "℃");
            uiGEM?.AddSVID(1118, "E Zone Tmp PV", "F4", "℃");
            uiGEM?.AddSVID(1119, "C Zone Tmp PV 1", "F4", "℃");
            uiGEM?.AddSVID(1120, "C Zone Tmp PV 2", "F4", "℃");
            uiGEM?.AddSVID(1121, "C Zone Tmp PV 3", "F4", "℃");

            uiGEM?.AddSVID(1200, "BMS PV 1", "F4", "Hz");
            uiGEM?.AddSVID(1201, "BMS PV 2", "F4", "Hz");
            uiGEM?.AddSVID(1202, "BMS PV 3", "F4", "Hz");
            uiGEM?.AddSVID(1203, "BMS PV 4", "F4", "Hz");
            uiGEM?.AddSVID(1204, "BMS PV 5", "F4", "Hz");

            uiGEM?.AddSVID(1300, "CVS PV 1", "F4", "mm/min");

            uiGEM?.AddSVID(1400, "PPM PV 1", "F4", "ppm");

            uiGEM?.AddSVID(1500, "SUCTION SPEED 1", "F4", "Hz");
            uiGEM?.AddSVID(1501, "SUCTION SPEED 2", "F4", "Hz");
            uiGEM?.AddSVID(1502, "SUCTION SPEED 3", "F4", "Hz");
            uiGEM?.AddSVID(1503, "SUCTION SPEED 4", "F4", "Hz");
            uiGEM?.AddSVID(1504, "SUCTION SPEED 5", "F4", "Hz");
            uiGEM?.AddSVID(1505, "SUCTION SPEED 6", "F4", "Hz");
            uiGEM?.AddSVID(1506, "SUCTION SPEED 7", "F4", "Hz");
            uiGEM?.AddSVID(1507, "SUCTION SPEED 8", "F4", "Hz");
            uiGEM?.AddSVID(1508, "SUCTION SPEED 9", "F4", "Hz");
            uiGEM?.AddSVID(1509, "SUCTION SPEED 10", "F4", "Hz");
            uiGEM?.AddSVID(1510, "SUCTION SPEED 11", "F4", "Hz");
            uiGEM?.AddSVID(1511, "SUCTION SPEED 12", "F4", "Hz");

            uiGEM?.AddSVID(1600, "RPPM PPM PV 1 ".TrimEnd(), "F4", "ppm");
            uiGEM?.AddSVID(1601, "RPPM PPM PV 2 ".TrimEnd(), "F4", "ppm");
            uiGEM?.AddSVID(1602, "RPPM PPM PV 3 ".TrimEnd(), "F4", "ppm");
            uiGEM?.AddSVID(1603, "RPPM PPM PV 4 ".TrimEnd(), "F4", "ppm");
            uiGEM?.AddSVID(1604, "RPPM PPM PV 5 ".TrimEnd(), "F4", "ppm");
            uiGEM?.AddSVID(1605, "RPPM PPM PV 6 ".TrimEnd(), "F4", "ppm");
            uiGEM?.AddSVID(1606, "RPPM PPM PV 7 ".TrimEnd(), "F4", "ppm");
            uiGEM?.AddSVID(1607, "RPPM PPM PV 8 ".TrimEnd(), "F4", "ppm");
            uiGEM?.AddSVID(1608, "RPPM PPM PV 9 ".TrimEnd(), "F4", "ppm");
            uiGEM?.AddSVID(1609, "RPPM PPM PV 10".TrimEnd(), "F4", "ppm");
            uiGEM?.AddSVID(1610, "RPPM PPM PV 11".TrimEnd(), "F4", "ppm");
            uiGEM?.AddSVID(1611, "RPPM PPM PV 12".TrimEnd(), "F4", "ppm");

            uiGEM?.AddSVID(1700, "RTPM Sensor PV 1 ".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1701, "RTPM Sensor PV 2 ".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1702, "RTPM Sensor PV 3 ".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1703, "RTPM Sensor PV 4 ".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1704, "RTPM Sensor PV 5 ".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1705, "RTPM Sensor PV 6 ".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1706, "RTPM Sensor PV 7 ".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1707, "RTPM Sensor PV 8 ".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1708, "RTPM Sensor PV 9 ".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1709, "RTPM Sensor PV 10".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1710, "RTPM Sensor PV 11".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1711, "RTPM Sensor PV 12".TrimEnd(), "F4", "℃");

            uiGEM?.AddSVID(1800, "CH1 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1801, "CH1 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1802, "CH1 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1803, "CH1 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1804, "CH1 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1805, "CH1 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1806, "CH1 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1807, "CH1 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1808, "CH1 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1809, "CH1 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM?.AddSVID(1810, "CH1 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1811, "CH1 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1812, "CH1 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1813, "CH1 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1814, "CH1 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1815, "CH1 Peak Temp PWI           ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1816, "CH2 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1817, "CH2 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1818, "CH2 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1819, "CH2 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1820, "CH2 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1821, "CH2 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1822, "CH2 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1823, "CH2 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1824, "CH2 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1825, "CH2 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM?.AddSVID(1826, "CH2 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1827, "CH2 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1828, "CH2 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1829, "CH2 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1830, "CH2 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1831, "CH2 Peak Temp PWI           ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1832, "CH3 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1833, "CH3 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1834, "CH3 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1835, "CH3 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1836, "CH3 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1837, "CH3 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1838, "CH3 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1839, "CH3 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1840, "CH3 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1841, "CH3 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM?.AddSVID(1842, "CH3 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1843, "CH3 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1844, "CH3 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1845, "CH3 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1846, "CH3 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1847, "CH3 Peak Temp PWI           ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1848, "CH4 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1849, "CH4 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1850, "CH4 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1851, "CH4 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1852, "CH4 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1853, "CH4 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1854, "CH4 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1855, "CH4 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1856, "CH4 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1857, "CH4 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM?.AddSVID(1858, "CH4 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1859, "CH4 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1860, "CH4 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1861, "CH4 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1862, "CH4 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1863, "CH4 Peak Temp PWI           ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1864, "CH5 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1865, "CH5 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1866, "CH5 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1867, "CH5 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1868, "CH5 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1869, "CH5 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1870, "CH5 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1871, "CH5 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1872, "CH5 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1873, "CH5 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM?.AddSVID(1874, "CH5 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1875, "CH5 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1876, "CH5 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1877, "CH5 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1878, "CH5 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1879, "CH5 Peak Temp PWI           ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1880, "CH6 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1881, "CH6 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1882, "CH6 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1883, "CH6 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1884, "CH6 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1885, "CH6 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1886, "CH6 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1887, "CH6 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1888, "CH6 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1889, "CH6 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM?.AddSVID(1890, "CH6 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1891, "CH6 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1892, "CH6 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1893, "CH6 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1894, "CH6 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1895, "CH6 Peak Temp PWI           ".TrimEnd(), "F4", "%");

            uiGEM?.AddSVID(1900, "TC1 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1901, "TC1 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1902, "TC1 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1903, "TC1 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1904, "TC1 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1905, "TC1 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1906, "TC1 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1907, "TC1 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1908, "TC1 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1909, "TC1 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM?.AddSVID(1910, "TC1 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1911, "TC1 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1912, "TC1 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1913, "TC1 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1914, "TC1 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1915, "TC1 Peak Temp PWI           ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1916, "TC2 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1917, "TC2 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1918, "TC2 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1919, "TC2 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1920, "TC2 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1921, "TC2 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1922, "TC2 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1923, "TC2 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1924, "TC2 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1925, "TC2 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM?.AddSVID(1926, "TC2 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1927, "TC2 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1928, "TC2 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1929, "TC2 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1930, "TC2 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1931, "TC2 Peak Temp PWI           ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1932, "TC3 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1933, "TC3 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1934, "TC3 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1935, "TC3 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1936, "TC3 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1937, "TC3 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1938, "TC3 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1939, "TC3 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1940, "TC3 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1941, "TC3 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM?.AddSVID(1942, "TC3 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1943, "TC3 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1944, "TC3 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1945, "TC3 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1946, "TC3 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1947, "TC3 Peak Temp PWI           ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1948, "TC4 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1949, "TC4 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1950, "TC4 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1951, "TC4 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1952, "TC4 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1953, "TC4 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1954, "TC4 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1955, "TC4 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1956, "TC4 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1957, "TC4 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM?.AddSVID(1958, "TC4 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1959, "TC4 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1960, "TC4 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1961, "TC4 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1962, "TC4 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1963, "TC4 Peak Temp PWI           ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1964, "TC5 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1965, "TC5 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1966, "TC5 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1967, "TC5 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1968, "TC5 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1969, "TC5 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1970, "TC5 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1971, "TC5 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1972, "TC5 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1973, "TC5 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM?.AddSVID(1974, "TC5 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1975, "TC5 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1976, "TC5 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1977, "TC5 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1978, "TC5 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1979, "TC5 Peak Temp PWI           ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1980, "TC6 1st Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1981, "TC6 1st Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1982, "TC6 1st Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1983, "TC6 Pre Heating Time        ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1984, "TC6 Pre Heating Time PWI    ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1985, "TC6 Pre Heating Slope       ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1986, "TC6 2nd Soak Time           ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1987, "TC6 2nd Soak Time PWI       ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1988, "TC6 2nd Soak Slope          ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1989, "TC6 Reflow Time             ".TrimEnd(), "F4", "sed.");
            uiGEM?.AddSVID(1990, "TC6 Reflow Time PWI         ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1991, "TC6 Cooling Down Time       ".TrimEnd(), "F4", "sec.");
            uiGEM?.AddSVID(1992, "TC6 Cooling Down PWI        ".TrimEnd(), "F4", "%");
            uiGEM?.AddSVID(1993, "TC6 Cooling Down Slope      ".TrimEnd(), "F4", "℃/sec");
            uiGEM?.AddSVID(1994, "TC6 Peak Temp               ".TrimEnd(), "F4", "℃");
            uiGEM?.AddSVID(1995, "TC6 Peak Temp PWI           ".TrimEnd(), "F4", "%");
        }

        protected override void AddALID()
        {
            uiGEM?.AddALID(9000, "Emergency Stop                   ".TrimEnd(), "");
            uiGEM?.AddALID(9001, "Conveyor Speed Error             ".TrimEnd(), "");
            uiGEM?.AddALID(9002, "Conveyor Width Error             ".TrimEnd(), "");
            uiGEM?.AddALID(9003, "Anti Width Error                 ".TrimEnd(), "");
            uiGEM?.AddALID(9004, "Thermal Inverter Error           ".TrimEnd(), "");
            uiGEM?.AddALID(9005, "PCB Drop Error                   ".TrimEnd(), "");
            uiGEM?.AddALID(9006, "PCB Stop Error                   ".TrimEnd(), "");
            uiGEM?.AddALID(9007, "Temperature Upper Limit Error    ".TrimEnd(), "");
            uiGEM?.AddALID(9008, "Temperature Lower Limit Error    ".TrimEnd(), "");
            uiGEM?.AddALID(9009, "CA Sensor Error                  ".TrimEnd(), "");
            uiGEM?.AddALID(9010, "High Temp Error                  ".TrimEnd(), "");
            uiGEM?.AddALID(9011, "Blower Fan Overheat              ".TrimEnd(), "");
            uiGEM?.AddALID(9012, "Cover Open Error                 ".TrimEnd(), "");
            uiGEM?.AddALID(9013, "PCB Drop Time Over               ".TrimEnd(), "");
            uiGEM?.AddALID(9014, "Temperature Upper Limit Time Over".TrimEnd(), "");
            uiGEM?.AddALID(9015, "Conveyor Width Compare Error     ".TrimEnd(), "");
            uiGEM?.AddALID(9016, "N2 Pressure Error                ".TrimEnd(), "");
            uiGEM?.AddALID(9017, "AIR Pressure Error               ".TrimEnd(), "");
            uiGEM?.AddALID(9018, "%, PPM Error                     ".TrimEnd(), "");
            uiGEM?.AddALID(9019, "Oxygen Error                     ".TrimEnd(), "");
            uiGEM?.AddALID(9020, "Exhaust Error                    ".TrimEnd(), "");
            uiGEM?.AddALID(9021, "RPPM SPEC OUT Error              ".TrimEnd(), "");
            uiGEM?.AddALID(9022, "CV Width Compare Error           ".TrimEnd(), "");
            uiGEM?.AddALID(9023, "RS485 Communication Error        ".TrimEnd(), "");
            uiGEM?.AddALID(9024, "Inverter Error                   ".TrimEnd(), "");
            uiGEM?.AddALID(9025, "RTPM SPEC OUT Error              ".TrimEnd(), "");
            uiGEM?.AddALID(9026, "N2 Flowrate Error                ".TrimEnd(), "");
            uiGEM?.AddALID(9027, "Temperature Upper Warning        ".TrimEnd(), "");
            uiGEM?.AddALID(9028, "Temperature Lower Warning        ".TrimEnd(), "");
            uiGEM?.AddALID(9029, "Chiller Error                    ".TrimEnd(), "");
            uiGEM?.AddALID(9030, "Main Power Blackout Error        ".TrimEnd(), "");
            uiGEM?.AddALID(9031, "Unuse                            ".TrimEnd(), "");
            uiGEM?.AddALID(9032, "Motor Stop Error                 ".TrimEnd(), "");
            uiGEM?.AddALID(9033, "Scanner Error                    ".TrimEnd(), "");
            uiGEM?.AddALID(9050, "PLC Error                        ".TrimEnd(), "");
        }

        protected override void AddCEID()
        {
            uiGEM?.AddCEID(1000, "SUB LOAD 1".TrimEnd(), "");
            uiGEM?.AddCEID(1001, "SUB LOAD 2".TrimEnd(), "");
            uiGEM?.AddCEID(1002, "SUB LOAD 3".TrimEnd(), "");
            uiGEM?.AddCEID(1003, "SUB LOAD 4".TrimEnd(), "");
            uiGEM?.AddCEID(1004, "SUB UNLOAD 1".TrimEnd(), "");
            uiGEM?.AddCEID(1005, "SUB UNLOAD 2".TrimEnd(), "");
            uiGEM?.AddCEID(1006, "SUB UNLOAD 3".TrimEnd(), "");
            uiGEM?.AddCEID(1007, "SUB UNLOAD 4".TrimEnd(), "");
            uiGEM?.AddCEID(1008, "CONTROL MODE Change".TrimEnd(), "");
            uiGEM?.AddCEID(1009, "EQP STATUS Change".TrimEnd(), "");
            uiGEM?.AddCEID(1010, "DUMMY MODE Change".TrimEnd(), "");
            uiGEM?.AddCEID(1011, "RECIPE SELECT".TrimEnd(), "");
        }

        protected override void AddECID()
        {

        }

        protected override void AddRCMD()
        {
            uiGEM?.AddRemoteCommand("PP SELECT");
            uiGEM?.AddRemoteCommand("SUB CONFIRM");
        }

        protected override void DisableAutoReply()
        {

        }

        private void ALCD_SetValue(int alid, bool occurred)
        {
            var alcd = occurred ? 0x80 : 0x00;

            uiGEM?.SendAlarmReport(alid, (short)alcd);
        }

        private void SVID_SetValue(int svid, object sval)
        {
            uiGEM?.SetSVIDValue(svid, sval.ToString());
        }

        private string SVID_GetValue(int svid)
        {
            string value = "";
            uiGEM.GetSVIDValue(svid, ref value);
            return value;
        }

        private void SendEvent(CEID ceid)
        {
            SendEvent((int)ceid);
        }

        private void SendEvent(int ceid)
        {
            uiGEM?.SendEventReport(ceid);
        }

        private void S2F41_PP_SELECT(int id, string rcmd)
        {
            string cpName0 = "", cpValue0 = "";
            int cpFormat0 = 0;

            uiGEM.GetRemoteCommandParam(id, 0, ref cpName0, ref cpValue0, ref cpFormat0);

            var ppid = cpValue0;

            if (PV.Get().PCBExists)
            {
                uiGEM.ReplyRemoteCommand(id, -1);
            }
            else
            {
                uiGEM.ReplyRemoteCommand(id, 0);
                DoChangeover?.Invoke(this, ppid);
            }
        }

        private void S2F41_SUB_CONFIRM1(int id, string rcmd)
        {
            string cpName0 = "", cpName1 = "", cpName2 = "";
            string cpValue0 = "", cpValue1 = "", cpValue2 = "";
            int cpFormat0 = 0, cpFormat1 = 0, cpFormat2 = 0;

            uiGEM.GetRemoteCommandParam(id, 0, ref cpName0, ref cpValue0, ref cpFormat0);
            uiGEM.GetRemoteCommandParam(id, 1, ref cpName1, ref cpValue1, ref cpFormat1);
            uiGEM.GetRemoteCommandParam(id, 2, ref cpName2, ref cpValue2, ref cpFormat2);

            var subID = cpValue0;
            var confirmFlag = cpValue1;
            var lotID = cpValue2;

            if (confirmFlag == "T")
            {
                BarcodeOK?.Invoke(this, 1, true, subID);
            }
            else
            {
                BarcodeOK?.Invoke(this, 1, false, subID);
            }
        }

        private void S2F41_SUB_CONFIRM2(int id, string rcmd)
        {
            string cpName0 = "", cpName1 = "", cpName2 = "";
            string cpValue0 = "", cpValue1 = "", cpValue2 = "";
            int cpFormat0 = 0, cpFormat1 = 0, cpFormat2 = 0;

            uiGEM.GetRemoteCommandParam(id, 0, ref cpName0, ref cpValue0, ref cpFormat0);
            uiGEM.GetRemoteCommandParam(id, 1, ref cpName1, ref cpValue1, ref cpFormat1);
            uiGEM.GetRemoteCommandParam(id, 2, ref cpName2, ref cpValue2, ref cpFormat2);

            var subID = cpValue0;
            var confirmFlag = cpValue1;
            var lotID = cpValue2;

            if (confirmFlag == "T")
            {
                BarcodeOK?.Invoke(this, 2, true, subID);
            }
            else
            {
                BarcodeOK?.Invoke(this, 2, false, subID);
            }
        }

        private void S2F41_SUB_CONFIRM3(int id, string rcmd)
        {
            string cpName0 = "", cpName1 = "", cpName2 = "";
            string cpValue0 = "", cpValue1 = "", cpValue2 = "";
            int cpFormat0 = 0, cpFormat1 = 0, cpFormat2 = 0;

            uiGEM.GetRemoteCommandParam(id, 0, ref cpName0, ref cpValue0, ref cpFormat0);
            uiGEM.GetRemoteCommandParam(id, 1, ref cpName1, ref cpValue1, ref cpFormat1);
            uiGEM.GetRemoteCommandParam(id, 2, ref cpName2, ref cpValue2, ref cpFormat2);

            var subID = cpValue0;
            var confirmFlag = cpValue1;
            var lotID = cpValue2;

            if (confirmFlag == "T")
            {
                BarcodeOK?.Invoke(this, 3, true, subID);
            }
            else
            {
                BarcodeOK?.Invoke(this, 3, false, subID);
            }
        }

        private void S2F41_SUB_CONFIRM4(int id, string rcmd)
        {
            string cpName0 = "", cpName1 = "", cpName2 = "";
            string cpValue0 = "", cpValue1 = "", cpValue2 = "";
            int cpFormat0 = 0, cpFormat1 = 0, cpFormat2 = 0;


            uiGEM.GetRemoteCommandParam(id, 0, ref cpName0, ref cpValue0, ref cpFormat0);//uiGEM.GetRemoteCommandParamValue(id, rcmd, 0);
            uiGEM.GetRemoteCommandParam(id, 1, ref cpName1, ref cpValue1, ref cpFormat1);//uiGEM.GetRemoteCommandParamValue(id, rcmd, 1);
            uiGEM.GetRemoteCommandParam(id, 2, ref cpName2, ref cpValue2, ref cpFormat2);//.GetRemoteCommandParamValue(id, rcmd, 2);

            var subID = cpValue0;
            var confirmFlag = cpValue1;
            var lotID = cpValue2;

            if (confirmFlag == "T")
            {
                BarcodeOK?.Invoke(this, 4, true, subID);
            }
            else
            {
                BarcodeOK?.Invoke(this, 4, false, subID);
            }
        }
    }
}
