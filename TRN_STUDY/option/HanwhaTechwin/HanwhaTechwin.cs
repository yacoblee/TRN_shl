using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace HanwhaTechwin
{
    public partial class UiDlg_IdleSetting : Form
    {
        public event TEvent Applied;

        public UiDlg_IdleSetting()
        {
            InitializeComponent();
            SV.Get();
        }

        protected override void OnLoad( EventArgs e )
        {
            base.OnLoad( e );

            uiTbx_IdleTime.Text = SV.Get().IdleTime.ToString();
            uiTbx_IdleDirPath.Text = SV.Get().IdleDirPath;
            uiTbx_StateDirPath.Text = SV.Get().StateDirPath;
            uiTbx_EventDirPath.Text = SV.Get().EventDirPath;
            uiCbxLaneID.SelectedIndex = SV.Get().LaneID;
        }

        private void uiBtn_FindIdleFolderPath_Click( object sender, EventArgs e )
        {
            var dlg = new FolderBrowserDialog();
            dlg.SelectedPath = uiTbx_IdleDirPath.Text;
            dlg.ShowDialog();
            uiTbx_IdleDirPath.Text = dlg.SelectedPath;
        }

        private void uiBtn_StateFolderPath_Click( object sender, EventArgs e )
        {
            var dlg = new FolderBrowserDialog();
            dlg.SelectedPath = uiTbx_StateDirPath.Text;
            dlg.ShowDialog();
            uiTbx_StateDirPath.Text = dlg.SelectedPath;
        }

        private void uiBtn_EventFolderPath_Click( object sender, EventArgs e )
        {
            var dlg = new FolderBrowserDialog();
            dlg.SelectedPath = uiTbx_EventDirPath.Text;
            dlg.ShowDialog();
            uiTbx_EventDirPath.Text = dlg.SelectedPath;
        }

        private void uiBtn_Apply_Click( object sender, EventArgs e )
        {
            SV.Get().IdleTime = uiTbx_IdleTime.Text.ToInt();

            SV.Get().IdleDirPath = uiTbx_IdleDirPath.Text;
            if( !System.IO.Directory.Exists( SV.Get().IdleDirPath ) )
                System.IO.Directory.CreateDirectory( SV.Get().IdleDirPath );

            SV.Get().StateDirPath = uiTbx_StateDirPath.Text;
            if( !System.IO.Directory.Exists( SV.Get().StateDirPath ) )
                System.IO.Directory.CreateDirectory( SV.Get().StateDirPath );

            SV.Get().EventDirPath = uiTbx_EventDirPath.Text;
            if( !System.IO.Directory.Exists( SV.Get().EventDirPath ) )
                System.IO.Directory.CreateDirectory( SV.Get().EventDirPath );

            SV.Get().LaneID = uiCbxLaneID.SelectedIndex;

            SV.Set();

            Applied?.Invoke( this, SV.Get().LaneID );

            this.DialogResult = DialogResult.OK;
        }
    }
}
