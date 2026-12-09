using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace TsmReference
{
    public class FileReader
    {
        public string ReadAll( string filepath )
        {
            string result;
            using(System.IO.StreamReader sr = new System.IO.StreamReader( filepath ) )
            {
                result = sr.ReadToEnd();
            }
            return result;
        }
    }
}
