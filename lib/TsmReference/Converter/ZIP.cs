using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace TsmReference
{
    public class ZIP
    {
        public static bool CompressFiles(string zipPath, string dirPath )
        {
            try
            {
                var filelist = Directory.GetFiles( dirPath );
                using( var zip = new Ionic.Zip.ZipFile() )
                {
                    for( int i = 0; i < filelist?.Length; i++ )
                    {
                        zip.AddEntry( Path.GetFileName( filelist[i] ), File.ReadAllBytes( filelist[i] ) );
                    }
                    zip.Save( zipPath );
                }

                return true;
            }
            catch( Exception )
            {
                return false;
            }
        }

        public static bool CompressFiles(string zipPath, string[] filepaths)
        {
            try
            {
                using (var zip = new Ionic.Zip.ZipFile())
                {
                    for (int i = 0; i < filepaths?.Length; i++)
                    {
                        var name = Path.GetFileName(filepaths[i]);
                        var bytes = Encoding.Default.GetBytes(name);
                        name = Encoding.GetEncoding("ibm437").GetString(bytes);
                        zip.AddEntry(name, File.ReadAllBytes(filepaths[i]));
                    }
                    zip.Save(zipPath);
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool DecompressFiles( string zipPath, string dirPath )
        {
            try
            {
                if( !Directory.Exists( dirPath ) )
                {
                    Directory.CreateDirectory( dirPath );
                }

                var ibm437 = Encoding.GetEncoding( "ibm437" );

                using( var zip = new Ionic.Zip.ZipFile( zipPath ) )
                {
                    for( int i = 0; i < zip.Entries?.Count; i++ )
                    {
                        zip.Entries.ElementAt( i ).FileName = Encoding.Default.GetString( ibm437.GetBytes( zip.Entries.ElementAt( i ).FileName ) );
                    }
                    zip.ExtractAll( dirPath, Ionic.Zip.ExtractExistingFileAction.OverwriteSilently );
                }

                return true;
            }
            catch( Exception )
            {
                return false;
            }
        }
    }
}
