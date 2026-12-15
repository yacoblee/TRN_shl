using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TsmReference.Data
{
	public class FileData
	{
		Dictionary<string, string> _data;

		public Dictionary<string, string> Data
		{
			get { return _data; }
			set { _data = value; }
		}

		public FileData(string section)
		{
			_data = new Dictionary<string, string>();
			_data.Add( "Section", section );
		}

		public void Add(string key)
		{
			_data.Add( key, "" );
		}
	}
}
