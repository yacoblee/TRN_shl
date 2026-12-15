using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace TsmReference
{
    public class INI
    {
        string _filePath;

        public INI( string filepath )
        {
            _filePath = filepath;
        }

        /// <summary>
        /// INI에 섹션을 저장합니다.
        /// </summary>
        /// <param name="section">섹션명</param>
        /// <param name="keyValuePairs">Key=Value pairs</param>
        /// <param name="filePath">ini 파일 경로</param>
        /// <returns></returns>
        [DllImport( "kernel32" )]
        private static extern uint WritePrivateProfileSection( string section, string keyValuePairs, string filePath );
        public void SetSection( string section, string keyValuePairs )
        {
            WritePrivateProfileSection( section, keyValuePairs, _filePath );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="section"></param>
        /// <param name="key"></param>
        /// <param name="val">saving string</param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        [DllImport( "kernel32" )]
        private static extern bool WritePrivateProfileString( string section, string key, string val, string filePath );
        public void SetStr( string section, string key, string val )
        {
            WritePrivateProfileString( section, key, val, _filePath );
        }
        public void SetInt(string section, string key, int val )
        {
            SetStr( section, key, val.ToString() );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="section"></param>
        /// <param name="key"></param>
        /// <param name="def">default string</param>
        /// <param name="retVal">loaded string</param>
        /// <param name="size"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        [DllImport( "kernel32" )]
        private static extern int GetPrivateProfileString( string section, string key, string def, StringBuilder retVal, int size, string filePath );
        public string GetStr( string section, string key, int size = 255, string defStr = "" )
        {
            var sb = new StringBuilder(size);
            GetPrivateProfileString( section, key, defStr, sb, size, _filePath );
            return sb.ToString();
        }
        public string GetStr( string section, string key, string defStr, int size = 255 )
        {
            var sb = new StringBuilder(size);
            GetPrivateProfileString( section, key, defStr, sb, size, _filePath );
            return sb.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="section"></param>
        /// <param name="key"></param>
        /// <param name="def"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        [DllImport( "kernel32" )]
        private static extern int GetPrivateProfileInt( string section, string key, int def, string filePath );
        public int GetInt( string section, string key, int defInt = 0 )
        {
            return GetPrivateProfileInt( section, key, defInt, _filePath );
        }

        /// <summary>
        /// Load the sections of the INI file.
        /// </summary>
        /// <param name="section">section name string</param>
        /// <param name="keyValuePairs">key=value pairs</param>
        /// <param name="size">size of key value pairs</param>
        /// <param name="filePath">fiel path</param>
        /// <returns></returns>
        [DllImport( "kernel32" )]
        private static extern int GetPrivateProfileSection( string section, byte[] keyValuePairs, uint size, string filePath );
        public string GetSection( string section, uint size = 255 )
        {
            var kvp = new byte[size];
            GetPrivateProfileSection( section, kvp, (uint)kvp.Length, _filePath );
            return Encoding.UTF8.GetString( kvp ).Replace( '\0', ' ' ).Trim();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sections">섹션 리스트를 직렬화하여 담을 배열.</param>
        /// <param name="size">배열의 크기</param>
        /// <param name="filePath">파열 경로</param>
        /// <returns></returns>
        [DllImport( "kernel32" )]
        private static extern int GetPrivateProfileSectionNames( byte[] sections, uint size, string filePath );
        public string GetSectionNames( int size = 255 )
        {
            var section = new byte[size];
            GetPrivateProfileSectionNames( section, (uint)section.Length, _filePath );
            return Encoding.UTF8.GetString( section ).Replace( '\0', ' ' ).Trim();
        }
    }
}
