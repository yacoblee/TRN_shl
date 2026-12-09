using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference.UserControls;

namespace TsmReference.UserDialogs
{
    public partial class SmemaView : Form
    {
        private OnOffName[] uiOnOffNames = new OnOffName[4];

        public SmemaView(int laneCount, bool isLeftToRight)
        {
            InitializeComponent();

            Location = SmemaViewCfg.Get.Location;

            for (int i = 0; i < uiOnOffNames?.Length; i++)
            {
                uiOnOffNames[i] = table1.Controls[$"onOffName{i + 1}"] as OnOffName;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            SmemaViewCfg.Get.Location = Location;
            SmemaViewCfg.Set();
        }

        public void SetOn(int laneIndex, bool on)
        {
            uiOnOffNames[laneIndex].OnOff = on;
        }
    }

    public class SmemaViewCfg
    {
        private static readonly object _locker = new object();
        private static readonly string _filePath = @"Settings\SmemaViewCfg.dat";
        private static SmemaViewCfg _dat;

        public static SmemaViewCfg Get
        {
            get
            {
                if (_dat == null)
                {
                    lock (_locker)
                    {
                        JSON.FrJsonFile(out _dat, _filePath);
                        if (_dat == null)
                        {
                            _dat = new SmemaViewCfg();
                        }
                    }
                }
                return _dat;
            }
        }

        public static void Set()
        {
            if (_dat != null)
            {
                JSON.ToJsonFile(_dat, _filePath);
            }
        }

        public Point Location { get; set; } = new Point(0, 0);
    }
}
