using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using TsmReference;

namespace TSM_Reflow.Help
{
    public partial class AboutDialog : Form
    {

        private const string COMPANY_NAME = "TSM";
        private const string COPYRIGHT = "Copyright (c) TSM Co.,LTD 2012. All rights reserved.";
        private const string LANGUAGE_INI = "Language INI Ver. ";

        private Main main;

        private Label programName;
        private Label companyName;
        private Label copyright;

        public AboutDialog(Main main)
        {
            InitializeComponent();
            this.main = main;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            init();
        }

        private void init()
        {
            int height = 20;
            ContentAlignment align = ContentAlignment.MiddleLeft;

            programName = new Label();
            companyName = new Label();
            copyright = new Label();

            programName.Size = new Size(140, height);
            companyName.Size = new Size(35, height);
            copyright.Size = new Size(310, height);

            programName.Location = new Point(pictureBox1.Location.X + pictureBox1.Width + 20, pictureBox1.Location.Y);
            companyName.Location = new Point(programName.Location.X + programName.Width + 5, programName.Location.Y);
            copyright.Location = new Point(programName.Location.X, programName.Location.Y + programName.Height);

            button1.Location = new Point(copyright.Location.X + copyright.Width - button1.Width, copyright.Location.Y + copyright.Height + 5);

            programName.TextAlign = align;
            companyName.TextAlign = align;
            copyright.TextAlign = align;

            programName.Text = main.Text;
            companyName.Text = COMPANY_NAME;
            copyright.Text = COPYRIGHT;

            Controls.Add(programName);
            Controls.Add(companyName);
            Controls.Add(copyright);

            Size = new Size(pictureBox1.Width + copyright.Width + 70, this.Height);

            SetDescription();
        }

        private void disposeDialog()
        {
            Close();
            Dispose();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            disposeDialog();
        }


        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool ret = base.ProcessCmdKey(ref msg, keyData);
            if (!ret)
            {
                if (keyData == (Keys.Enter))
                {
                    disposeDialog();
                    return true;
                }
                if (keyData == (Keys.Escape))
                {
                    disposeDialog();
                    return true;
                }
            }
            return ret;
        }

        private void AboutDialog_Shown(object sender, EventArgs e)
        {
            button1.Text = Langs.BUTTON_OK;
        }

        private async void SetDescription()
        {
            var filePath = @"MMIVersionInfo.dat";
            if (System.IO.File.Exists(filePath) == false)
            {
                MsgBox2.ShowDialog(this, "ERROR", "Please, write file. [MMIVersionInfo.dat]", "OK");
                return;
            }
            var contents = await TFile.ReadLinesAsync(filePath);
            textBoxDescription.Text = contents.Join("\r\n");
        }
    }
}
