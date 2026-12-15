using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using TsmReference;

namespace KyungSin2
{
    public class Main
    {
        public event TEvent<bool, string> BarcodeOK;
        protected virtual void OnBarcodeOK( bool ok, string barcode )
        {
            //KyungSin2Log?.Info( $"{ok} | {barcode}" );
            BarcodeOK?.BeginInvoke( this, ok, barcode, new AsyncCallback(BarcodeOKCallback), null);
        }
        private void BarcodeOKCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<bool, string>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public event TEvent<bool> UseScannerChanged;
        protected virtual void OnUseScannerChanged( bool use )
        {
            //KyungSin2Log?.Info( $"{use}" );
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
            //KyungSin2Log?.Info();
            Rescan?.Invoke();
        }

        //public readonly NLogger4 KyungSin2Log = new NLogger4(@"KyungSin2\Main");

        private BarcodeSettingDialog SettingDialog;
        private IRF Mmi;
        private string RecipeName;
        private string JobDirPath;

        public Main(IRF events, string jobFilePath )
        {
            //KyungSin2Log?.Info();

            Mmi = events;
            RecipeName = System.IO.Path.GetFileNameWithoutExtension( jobFilePath );
            JobDirPath = System.IO.Path.GetDirectoryName( jobFilePath );
        }

        public void Initial()
        {
            //KyungSin2Log?.Info();

            if( SettingDialog == null )
            {
                SettingDialog = new BarcodeSettingDialog( /*KyungSin2Log,*/ RecipeName, JobDirPath );
                SettingDialog.UseScannerChanged += SettingDialog_UseScannerChanged;
                SettingDialog.Rescan += SettingDialog_Rescan;
            }
        }

        private void SettingDialog_Rescan()
        {
            OnRescan();
        }

        public void Dispose()
        {
            //KyungSin2Log?.Info();

            if( SettingDialog != null )
            {
                SettingDialog.Rescan -= SettingDialog_Rescan;
                SettingDialog.UseScannerChanged -= SettingDialog_UseScannerChanged;
                SettingDialog.Dispose();
                SettingDialog = null;
            }

            TEVENT.Unsubscribe( ref BarcodeOK );
            TEVENT.Unsubscribe( ref UseScannerChanged );
        }

        public void Start()
        {
            //KyungSin2Log?.Info();

            Mmi.JobFileSelected += Mmi_RCP_Selected;
            Mmi.PcbBarcodeRead += Mmi_PCB_BarcodeRead;
        }

        public void Stop()
        {
            //KyungSin2Log?.Info();

            Mmi.JobFileSelected -= Mmi_RCP_Selected;
            Mmi.PcbBarcodeRead -= Mmi_PCB_BarcodeRead;
        }

        private void SettingDialog_UseScannerChanged( object s, bool use )
        {
            OnUseScannerChanged( use );
        }

        private void Mmi_RCP_Selected( object s, string filePath )
        {
            //KyungSin2Log?.Info( recipeName );
            RecipeName = System.IO.Path.GetFileNameWithoutExtension( filePath );
            if( SettingDialog != null )
            {
                SettingDialog.CurRecipeName = RecipeName;
            }
        }

        public void ShowSettingDialog()
        {
            //KyungSin2Log?.Info();

            SettingDialog?.ShowDialog();
        }

        private void Mmi_PCB_BarcodeRead( object s, int lane, string barcode )
        {
            if (!KyungSin2.SV.Get.UseScanner)
                return;

            //KyungSin2Log?.Info( $"{lane}, {barcode}" );

            var isOk = CheckBarcode( barcode );

            OnBarcodeOK( isOk, barcode );
        }

        private bool CheckBarcode( string barcode )
        {
            //KyungSin2Log?.Info( barcode );

            if( !SV.Get.UseRecipeCheck )
                return true;

            try
            {
                for( int i = 0; i < SV.Get.BarcodeInfos?.Count; i++ )
                {
                    var item = SV.Get.BarcodeInfos[i];
                    if( item[0] == RecipeName )
                    {
                        //*을 마스킹한다.
                        var matchingBcd = item[1];
                        if( matchingBcd.Length == barcode.Length )
                        {
                            var result = new bool[matchingBcd.Length];
                            for( int j = 0; j < matchingBcd.Length; j++ )
                            {
                                if( matchingBcd[j] == '*' )
                                {
                                    result[j] = true;
                                }
                                else if( matchingBcd[j] == barcode[j] )
                                {
                                    result[j] = true;
                                }
                                else
                                {
                                    result[j] = false;
                                }
                            }
                            if( result.All( x => x ) )
                                return true;
                        }
                    }
                }
                return false;
            }
            catch( Exception ex )
            {
                //KyungSin2Log?.Error( ex );
                return false;
            }
        }
    }
}
