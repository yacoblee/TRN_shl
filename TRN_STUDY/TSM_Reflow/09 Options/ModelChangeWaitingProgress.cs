using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TSM_Reflow.SSMC
{
    public partial class ModelChangeWaitingProgress : Form
    {
        private Main main;

        public ModelChangeWaitingProgress(Main main)
        {
            InitializeComponent();

            this.main = main;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new System.Drawing.Point(main.Location.X + (main.Width - this.Width) / 2, (main.Location.Y + (main.Height - this.Height) / 2) - 30);
        }

        private void uiLbl_Running_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            main.ActivateMainMenu(true);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            main.ActivateMainMenu(false);
        }

        //private void SMEMABlocksActionWhenShowAndDispose(bool block)
        //{
        //    main.WriteSMEMABlocks(block);
        //    main.setMainMenuEnableds(block);
        //}
    }
}
