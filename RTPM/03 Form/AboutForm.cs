using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RTPM.Help
{
    public partial class AboutForm : Form
    {
        private const string PROGRAM_NAME = "RTPM 7.32.8";
        private const string COMPANY_NAME = "TSM";
        private const string COPYRIGHT = "Copyright (c) TSM Co.,LTD 2012. All rights reserved.";
        private const string VERSION_DATE = " x260710";
        private const string LANGUAGE_INI = "Language INI Ver. ";

        private MainForm main;

        private Label programName;
        private Label companyName;
        private Label copyright;
        private Label versionDate;
        private Label iniVersion;

        public AboutForm ( MainForm main )
        {
            InitializeComponent();
            this.main = main;

            init();
        }

        private void init ()
        {
            int height = 20;
            ContentAlignment align = ContentAlignment.MiddleLeft;

            programName = new Label();
            companyName = new Label();
            versionDate = new Label();
            copyright = new Label();
            iniVersion = new Label();

            programName.Size = new Size( 150, height );
            companyName.Size = new Size( 35, height );
            versionDate.Size = new Size( 100, height );
            copyright.Size = new Size( 310, height );
            iniVersion.Size = new Size( 200, height );

            programName.Location = new Point( pictureBox1.Location.X + pictureBox1.Width + 20, pictureBox1.Location.Y );
            companyName.Location = new Point( programName.Location.X + programName.Width + 5, programName.Location.Y );
            versionDate.Location = new Point( companyName.Location.X + companyName.Width + 5, companyName.Location.Y );
            copyright.Location = new Point( programName.Location.X, programName.Location.Y + programName.Height );
            iniVersion.Location = new Point( programName.Location.X, copyright.Location.Y + copyright.Height + 5 );

            button1.Location = new Point( copyright.Location.X + copyright.Width - button1.Width, copyright.Location.Y + copyright.Height + 5 );


            //programName.BorderStyle = BorderStyle.FixedSingle;
            //companyName.BorderStyle = BorderStyle.FixedSingle;
            //versionDate.BorderStyle = BorderStyle.FixedSingle;
            //copyright.BorderStyle = BorderStyle.FixedSingle;

            programName.TextAlign = align;
            companyName.TextAlign = align;
            versionDate.TextAlign = align;
            copyright.TextAlign = align;
            iniVersion.TextAlign = align;

            programName.Text = PROGRAM_NAME;
            companyName.Text = COMPANY_NAME;
            versionDate.Text = VERSION_DATE;
            copyright.Text = COPYRIGHT;
            iniVersion.Text = LANGUAGE_INI + MainForm.LANGUAGE_INI_VERSION;

            //programName.BorderStyle = BorderStyle.FixedSingle;
            //companyName.BorderStyle = BorderStyle.FixedSingle;
            //versionDate.BorderStyle = BorderStyle.FixedSingle;
            //copyright.BorderStyle = BorderStyle.FixedSingle;

            this.Controls.Add( programName );
            this.Controls.Add( companyName );
            this.Controls.Add( versionDate );
            this.Controls.Add( copyright );
            this.Controls.Add( iniVersion );

            this.Size = new Size( pictureBox1.Width + copyright.Width + 70, this.Height );

            SetDescription();
        }

        private void disposeDialog ()
        {
            this.Close();
            this.Dispose();
        }

        private void button1_Click ( object sender, EventArgs e )
        {
            disposeDialog();
        }


        protected override bool ProcessCmdKey ( ref Message msg, Keys keyData )
        {
            bool ret = base.ProcessCmdKey( ref msg, keyData );
            if ( !ret )
            {
                if ( keyData == ( Keys.Enter ) )
                {
                    disposeDialog();
                    return true;
                }
                if ( keyData == ( Keys.Escape ) )
                {
                    disposeDialog();
                    return true;
                }
            }
            return ret;
        }

        private void AboutDialog_Shown ( object sender, EventArgs e )
        {
            button1.Text = Langs.BUTTON_OK;
        }

        private void SetDescription ()
        {
            textBoxDescription.Text = GetHistory();
        }

        private string GetHistory()
        {
            string history = "* 20140129\r\n" +
                             " - Virtual TC Data Add [Use MMI Zone Temp] \r\n" +
                             " - Excel Report modified (SLOPE, TIME) Value \r\n" +
                             "* 20140121\r\n" +
                             " - Independent RTPM [PLC(LSIS)] \r\n" +
                             " - SPEC OUT, SPEC IN, READY PLC Memory Write \r\n" +
                             " - Recipe File Excel Exporting \r\n" +
                             " - MMI Zone temp -> TC Temp \r\n" +
                             " - SMP-30x Profiler Import Modified \r\n" +
                             " - Help Dialog Modified \r\n" +
                             "* 20140214\r\n" +
                             " - MEGALOCK Use[MMI PORT visible only MAGALOCK Key inserted]\r\n" +
                             "* 20140325\r\n" +
                             " - MEGALOCK Release[8590] Version[need maga.dll changed]\r\n" +
                             "* 20140512\r\n" +
                             " - RTPM Graph Dark Color Added And CVS Unit Bug fixed\r\n" +
                             "* 20140513\r\n" +
                             " - Excel Report Bug fixed\r\n" +
                             "* 20140609\r\n" +
                             " - Recipe save subfolder added\r\n" +
                             "* 20140623\r\n" +
                             " - RTPM Install Program is Released.\r\n" +
                             "* 20141013\r\n" +
                             " - EXCEL DLL Version Change To 14.0.\r\n" +
                             "* 20141229\r\n" +
                             " - EXCEL DLL Version Change To 14.0.\r\n" +
                             "* 20250320\r\n" +
                             " - Improved PCB image rendering in dual mode and fixed issue where all zone grids were selected in real-time monitoring.\r\n" +
                             "* 20260331\r\n" +
                             " - Adjusted recipe range focus to apply horizontally by default in real-time monitoring.\r\n" +
                             " - Removed negative Temp axis display, corrected special Ramp up / Reflow range rendering, and restored inner grid lines with lighter styling.\r\n" +
                             "* 20260401\r\n" +
                             " - Added automatic SPC data registration feature.\r\n" +
                             "* 20260417\r\n" +
                             " - Fixed MMI Sync bug.\r\n" +
                             "* 20260624\r\n" +
                             " - KIC Profiler X5 옵션명 및 CSV/Excel 호환성 개선.\r\n" +
                             "* 20260710\r\n" +
                             " - RTPM 프로파일 그래프 이동 및 현장 파일 호환성 개선.\r\n";

            return history;
        }
    }
}
