using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace KyungSin2
{
    public partial class FileListDialog : Form
    {
        public event Action<string> Selected;
        protected void OnSelected( string fileName )
        {
            Selected?.Invoke( fileName );
        }

        private string DirPath;

        public FileListDialog( string dirPath )
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterParent;

            DirPath = dirPath;
            if( Directory.Exists( DirPath ) )
            {
                var fileList = Directory.GetFiles( DirPath ).Select( x => Path.GetFileName( x ) ).Where( x => x.EndsWith( ".tsm" ) ).Select( x => Path.GetFileNameWithoutExtension( x ) ).ToArray();
                LbxFileList.Items.Clear();
                LbxFileList.Items.AddRange( fileList );
                LbxFileList.SelectedIndex = 0;
            }
        }

        private void LbxFileList_MouseDoubleClick( object sender, MouseEventArgs e )
        {
            var confirm = MessageBox.Show( "선택하시겠습니까?", "TSM Reflow", MessageBoxButtons.YesNo, MessageBoxIcon.Question );
            if( confirm == DialogResult.No )
            {
                return;
            }

            var fileName = (string)LbxFileList.SelectedItem;

            if( string.IsNullOrEmpty( fileName ) )
            {
                MessageBox.Show( "선택된 항목이 없습니다. 다시 선택해주십시요.", "TSM Reflow", MessageBoxButtons.OK, MessageBoxIcon.Error );
                return;
            }

            OnSelected( fileName );

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
