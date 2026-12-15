using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Timers;
using System.IO;
using TsmReference;

namespace SE_FDC_LSC
{
    public class MainProtocol
    {
        //private NLogger4 sseFdcV2Log = new NLogger4( "SSE_FDC_V2" );
        private Timer fileSeekTimer;

        public MainProtocol()
        {

        }

        public void Dispose()
        {

        }

        public void Start()
        {
            //sseFdcV2Log?.Info( "=== START ===" );

            if( fileSeekTimer == null )
            {
                fileSeekTimer = new Timer( 3000 );
                fileSeekTimer.Elapsed += FileSeekTimer_Elapsed;
            }
            fileSeekTimer?.Start();
        }

        public void Stop()
        {
            //sseFdcV2Log?.Info( "=== STOP ===" );

            fileSeekTimer?.Stop();
            if( fileSeekTimer != null )
            {
                fileSeekTimer.Elapsed -= FileSeekTimer_Elapsed;
                fileSeekTimer.Dispose();
                fileSeekTimer = null;
            }
        }

        private void FileSeekTimer_Elapsed( object sender, ElapsedEventArgs e )
        {
            try
            {
                if( string.IsNullOrEmpty( SV.Get.ParmiFilePath ) )
                {
                    //sseFdcV2Log?.Info( "Remote file path is null or empty." );
                    return;
                }

                //var filePath = "";
                //var filePaths = Directory.GetFiles( SV.Get.ParmiFilePath );
                //for( int i = 0; i < filePaths?.Length; i++ )
                //{
                //    if( filePaths[i].ToUpper().EndsWith( ".INI" ) )
                //    {
                //        if( SV.Get.RemoteFilePath != filePaths[i] )
                //        {
                //            filePath = filePaths[i];
                //            break;
                //        }
                //    }
                //}
                if( !CopyFile2Dir( SV.Get.ParmiFilePath, SV.Get.LocalDataPath ) )
                {
                    //sseFdcV2Log?.Info( $"File Copy was failed." );
                    return;
                }

                var fileName = Path.GetFileName( SV.Get.ParmiFilePath );
                var readData = ReadFile( Path.Combine( SV.Get.LocalDataPath, fileName ) );

                if( string.IsNullOrEmpty( readData ) )
                {
                    //sseFdcV2Log?.Info( $"INI read data is null or empty." );
                    return;
                }

                //SV.Get.ReadData = readData.Trim();

                var result = readData.Replace( " ", "" );

                SV.Get.Header = Regex.Match( result, SV.Get.HeaderRegex ).Value;
                SV.Get.Lotid = Regex.Match( result, SV.Get.LotidRegex ).Value.Replace( "LOTID=", "" );
                SV.Get.Partid = Regex.Match( result, SV.Get.PartidRegex ).Value.Replace( "PARTID=", "" );
                SV.Get.LotType = Regex.Match( result, SV.Get.LotTypeRegex ).Value.Replace( "LOT_TYPE=", "" );
                SV.Get.StepSeq = Regex.Match( result, SV.Get.StepSeqRegex ).Value.Replace( "STEP_SEQ=", "" );
                SV.Get.Qty = Regex.Match( result, SV.Get.QtyRegex ).Value.Replace( "QTY=", "" );
                SV.Set();
            }
            catch( Exception ex )
            {
                //sseFdcV2Log?.Error( ex );
            }
        }

        public void ShowSettingDialog()
        {
            //sseFdcV2Log?.Info( "Show Setting Dialog." );

            var dlg = new SettingDialog();
            dlg.Path = SV.Get.ParmiFilePath;
            dlg.Accepted += ( s, path ) =>
            {
                //sseFdcV2Log?.Info( $"Setting Changed: {SV.Get.ParmiFilePath} => {path}" );
                SV.Get.ParmiFilePath = path;
                SV.Set();
            };

            dlg.ShowDialog();
        }

        private bool CopyFile2Dir( string srcFilePath, string dstDirPath )
        {
            try
            {
                if( string.IsNullOrEmpty( srcFilePath ) || string.IsNullOrEmpty( dstDirPath ) )
                {
                    return false;
                }
                if( !File.Exists( srcFilePath ) )
                {
                    //sseFdcV2Log?.Info( $"ERROR | {srcFilePath} | 이동시킬 파일이 없습니다." );
                    return false;
                }
                if( !Directory.Exists( dstDirPath ) )
                {
                    Directory.CreateDirectory( dstDirPath );
                }

                var fileName = Path.GetFileName( srcFilePath );
                var dstFilePath = Path.Combine( dstDirPath, fileName );

                File.Copy( srcFilePath, dstFilePath, true );

                return true;
            }
            catch( Exception ex )
            {
                //sseFdcV2Log?.Error( ex );
                return false;
            }
        }

        private string ReadFile( string filePath )
        {
            try
            {
                if( string.IsNullOrEmpty( filePath ) )
                    return null;

                var result = "";

                using( var fs = new StreamReader( filePath ) )
                {
                    result = fs.ReadToEnd();
                }

                return result;
            }
            catch( Exception ex )
            {
                //sseFdcV2Log?.Error( ex );
                return null;
            }
        }
    }
}
