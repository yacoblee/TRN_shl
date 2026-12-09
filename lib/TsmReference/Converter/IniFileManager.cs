using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.InteropServices;

namespace TsmReference
{
    public class IniFileManager
    {
		[DllImport( "kernel32.dll" )]
		private static extern long WritePrivateProfileString(string section, string key, string val, string FileName);
		[DllImport( "kernel32.dll" )]
		private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string fileName);

		string m_path;

		public string FilePath
		{
			get { return m_path; }
			set { m_path = value; }
		}

		public IniFileManager(string path=null)
		{
			m_path = path;
		}

		public string Read(string section, string key)
		{
			if (!System.IO.File.Exists( m_path )) {
				throw new FileNotFoundException();
			}

			StringBuilder retVal = new StringBuilder( 255 );
			int i = GetPrivateProfileString( section, key, "", retVal, 255, m_path );

			return retVal.ToString();
		}

		public void Write(string section, string key, string val)
		{
			WritePrivateProfileString( section, key, val, m_path );
		}

		public void SaveFile(Data.FileData info)
		{
			string section = info.Data["Section"];
			foreach (var kv in info.Data) {
				if (kv.Key == "Section")
					continue;
				Write( section, kv.Key, kv.Value );
			}
		}

		public void LoadFile(Data.FileData info)
		{
			if (File.Exists( m_path ) == false)
				return;

			string section = info.Data["Section"];
			for (int i = 0; i < info.Data.Count; ++i) {
				if (info.Data.ElementAt( i ).Key == "Section") {
					continue;
				}

				string key = info.Data.ElementAt( i ).Key;
				info.Data[key] = Read( section, key );
			}
		}
    }
}
