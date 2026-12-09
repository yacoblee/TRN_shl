using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace KyungSin2
{
    public partial class BarcodeSettingDialog : Form
    {
        public event TEvent<bool> UseScannerChanged;
        protected virtual void OnUseScannerChanged( bool use )
        {
            //KyungSin2BarcodeSettingDialogLog?.Info( $"{use}" );
            UseScannerChanged?.BeginInvoke( this, use, new AsyncCallback(UseScannerChangedCallback), null);
        }
        private void UseScannerChangedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<bool>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public event Action Rescan;
        protected virtual void OnRescan()
        {
            Rescan?.Invoke();
        }

        //private readonly NLogger4 KyungSin2BarcodeSettingDialogLog;
        public string CurRecipeName { private get; set; }
        public string CurBarcode { private get; set; }
        private readonly string JobDirPath;

        private string RecipeName => TxtRecipeName.Text;
        private string BarcodePattern => TxtBarcodePattern.Text;
        private int firstItem;
        private List<ListViewItem> Items = new List<ListViewItem>();


        public BarcodeSettingDialog( /*NLogger4 log,*/ string recipeName, string jobDirPath )
        {
            InitializeComponent();

            //Log = log;
            CurRecipeName = recipeName;
            JobDirPath = jobDirPath;

            ChkUseScanner.Checked = SV.Get.UseScanner;
            ChkUseInputLog.Checked = SV.Get.UseInputLog;
            ChkUseRecipeCheck.Checked = SV.Get.UseRecipeCheck;

            for ( int i = 0; i < SV.Get.BarcodeInfos.Count; i++ )
            {
                var vals = SV.Get.BarcodeInfos[i];
                AddValues( vals );
            }
            ListViewBarcodes.Invalidate();
        }

        private void BtnGetRecipeName_Click( object sender, EventArgs e )
        {
            var result = MessageBox.Show( "레시피명을 불러오시겠습니까?", "TSM Reflow", MessageBoxButtons.YesNo, MessageBoxIcon.Question );
            if( result == DialogResult.No )
                return;

            //KyungSin2BarcodeSettingDialogLog?.Info( CurRecipeName );

            TxtRecipeName.Text = CurRecipeName;
        }

        private void BtnRegister_Click( object sender, EventArgs e )
        {
            var result = MessageBox.Show( "등록하시겠습니까?", "TSM Reflow", MessageBoxButtons.YesNo, MessageBoxIcon.Question );
            if( result == DialogResult.No )
                return;

            //KyungSin2BarcodeSettingDialogLog?.Info( $"{RecipeName}, {BarcodePattern}" );

            this.Cursor = Cursors.WaitCursor;

            try
            {
                var vals = new string[] { RecipeName, BarcodePattern };
                AddValues( vals );

                SV.Get.BarcodeInfos.Add( vals );
                SV.Set();
            }
            catch( Exception ex )
            {
                //KyungSin2BarcodeSettingDialogLog?.Error( ex );
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void BtnDelete_Click( object sender, EventArgs e )
        {
            var result = MessageBox.Show( "삭제하시겠습니까?", "TSM Reflow", MessageBoxButtons.YesNo, MessageBoxIcon.Question );
            if( result == DialogResult.No )
                return;

            //KyungSin2BarcodeSettingDialogLog?.Info();

            this.Cursor = Cursors.WaitCursor;

            try
            {
                for( int i = Items.Count - 1; i >= 0; i-- )
                {
                    if( Items[i].Checked )
                    {
                        DelValues( i );

                        SV.Get.BarcodeInfos.RemoveAt( i );
                        SV.Set();
                    }
                }
            }
            catch( Exception ex )
            {
                //KyungSin2BarcodeSettingDialogLog?.Error( ex );
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }


        private void ChkScannerUsed_CheckedChanged( object sender, EventArgs e )
        {
            SV.Get.UseScanner = ChkUseScanner.Checked;
            SV.Set();
            OnUseScannerChanged( SV.Get.UseScanner );
        }

        private void ChkInputLogUsed_CheckedChanged( object sender, EventArgs e )
        {
            SV.Get.UseInputLog = ChkUseInputLog.Checked;
            SV.Set();
        }

        private void ChkRecipeCheckUsed_CheckedChanged( object sender, EventArgs e )
        {
            SV.Get.UseRecipeCheck = ChkUseRecipeCheck.Checked;
            SV.Set();
        }


        private void AddValues( string[] vals )
        {
            if( vals == null || vals.Length != 2 || string.IsNullOrEmpty( vals[0] ) || string.IsNullOrEmpty( vals[1] ) )
                return;

            //KyungSin2BarcodeSettingDialogLog?.Info();

            var item = new ListViewItem();
            item.Checked = false;
            item.SubItems.Add( vals[0] );
            item.SubItems.Add( vals[1] );

            Items.Add( item );

            ListViewBarcodes.VirtualListSize = Items.Count;
            ListViewBarcodes.Invalidate();
        }

        private void DelValues( int index )
        {
            if( index < 0 || Items.Count <= index )
                return;

            //KyungSin2BarcodeSettingDialogLog?.Info();

            Items.RemoveAt( index );

            ListViewBarcodes.VirtualListSize = Items.Count;
            ListViewBarcodes.Invalidate();
        }


        private void ListViewBarcodes_RetrieveVirtualItem( object sender, RetrieveVirtualItemEventArgs e )
        {
            try
            {
                if( Items != null && e.ItemIndex >= firstItem && e.ItemIndex < firstItem + Items.Count )
                {
                    //A cache hit, so get the ListViewItem from the cache instead of making a new one.
                    e.Item = Items[e.ItemIndex - firstItem];
                }
            }
            catch( Exception ex )
            {
                //KyungSin2BarcodeSettingDialogLog?.Error( ex );
            }
        }

        private void ListViewBarcodes_CacheVirtualItems( object sender, CacheVirtualItemsEventArgs e )
        {
            try
            {
                //We've gotten a request to refresh the cache.
                //First check if it's really neccesary.
                if( Items != null && e.StartIndex >= firstItem && e.EndIndex <= firstItem + Items.Count )
                {
                    //If the newly requested cache is a subset of the old cache, 
                    //no need to rebuild everything, so do nothing.
                    return;
                }

                //Now we need to rebuild the cache.
                firstItem = e.StartIndex;
                int length = e.EndIndex - e.StartIndex + 1; //indexes are inclusive
                Items = new List<ListViewItem>();

                //Fill the cache with the appropriate ListViewItems.
                int x = 0;
                for( int i = 0; i < length; i++ )
                {
                    x = (i + firstItem) * (i + firstItem);
                    Items.Add( new ListViewItem( x.ToString() ) );
                }
            }
            catch( Exception ex )
            {
                //KyungSin2BarcodeSettingDialogLog?.Error( ex );
            }
        }

        private void ListViewBarcodes_SearchForVirtualItem( object sender, SearchForVirtualItemEventArgs e )
        {
            try
            {
                //We've gotten a search request.
                //In this example, finding the item is easy since it's
                //just the square of its index.  We'll take the square root
                //and round.
                double x = 0;
                if( Double.TryParse( e.Text, out x ) ) //check if this is a valid search
                {
                    x = Math.Sqrt( x );
                    x = Math.Round( x );
                    e.Index = (int)x;
                }
                //If e.Index is not set, the search returns null.
                //Note that this only handles simple searches over the entire
                //list, ignoring any other settings.  Handling Direction, StartIndex,
                //and the other properties of SearchForVirtualItemEventArgs is up
                //to this handler.
            }
            catch( Exception ex )
            {
                //KyungSin2BarcodeSettingDialogLog?.Error( ex );
            }
        }

        private void ListViewBarcodes_DrawColumnHeader( object sender, DrawListViewColumnHeaderEventArgs e )
        {
            if( e.ColumnIndex == 0 )
            {
                e.DrawBackground();
                var value = false;
                try
                {
                    value = Convert.ToBoolean( e.Header.Tag );
                }
                catch( Exception )
                {

                }
                CheckBoxRenderer.DrawCheckBox( e.Graphics, new Point( e.Bounds.Left + 4, e.Bounds.Top + 4 ), value ?
                    System.Windows.Forms.VisualStyles.CheckBoxState.CheckedNormal :
                    System.Windows.Forms.VisualStyles.CheckBoxState.UncheckedNormal );
            }
            else
            {
                e.DrawDefault = true;
            }
        }

        private void ListViewBarcodes_DrawItem( object sender, DrawListViewItemEventArgs e )
        {
            e.DrawDefault = true;
        }

        private void ListViewBarcodes_DrawSubItem( object sender, DrawListViewSubItemEventArgs e )
        {
            e.DrawDefault = true;
        }

        private void ListViewBarcodes_ColumnClick( object sender, ColumnClickEventArgs e )
        {
            if( e.Column == 0 )
            {
                var value = false;
                try
                {
                    value = Convert.ToBoolean( ListViewBarcodes.Columns[e.Column].Tag );
                }
                catch( Exception )
                {

                }
                ListViewBarcodes.Columns[e.Column].Tag = !value;

                for( int i = 0; i < Items.Count; i++ )
                {
                    Items[i].Checked = !value;
                }

                ListViewBarcodes.Invalidate();
            }
        }

        private void ListViewBarcodes_ItemActivate( object sender, EventArgs e )
        {
            ListViewBarcodes.Invalidate();
        }

        private void BtnSelectFileName_Click( object sender, EventArgs e )
        {
            var dlg = new FileListDialog( JobDirPath );
            dlg.Selected += FileListDialog_Selected;
            dlg.Show();
        }

        private void FileListDialog_Selected( string fileName )
        {
            if( InvokeRequired )
            {
               this?.Invoke( new Action<string>( FileListDialog_Selected ), fileName );
            }
            else
            {
                //KyungSin2BarcodeSettingDialogLog?.Info( fileName );
                TxtRecipeName.Text = fileName;
            }
        }

        private void BtnGetBarcode_Click( object sender, EventArgs e )
        {
            if( InvokeRequired )
            {
               this?.Invoke( new Action<object, EventArgs>( BtnGetBarcode_Click ), sender, e );
            }
            else
            {
                TxtBarcodePattern.Text = CurBarcode;
            }
        }

        private void BtnRescan_Click( object sender, EventArgs e )
        {
            var result = MessageBox.Show( "바코드를 다시 읽어드리시겠습니까?", "TSM Reflow", MessageBoxButtons.OKCancel, MessageBoxIcon.Question );
            if( result == DialogResult.OK )
            {
                OnRescan();
            }
        }
    }
}
