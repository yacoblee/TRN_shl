using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace LgitClient
{
    public class UploadRecipeParameterListSv
    {
        private static readonly object _Locker = new object();
        private static readonly string _FilePath = @"Settings\UploadRecipeParameterList.sv";
        private static UploadRecipeParameterListSv _sv;

        public static UploadRecipeParameterListSv Get
        {
            get
            {
                if (_sv == null)
                {
                    lock (_Locker)
                    {
                        JSON.FrJsonFile(out _sv, _FilePath);
                    }
                }
                return _sv;
            }
        }

        public static void Set()
        {
            if (_sv != null)
            {
                lock (_Locker)
                {
                    JSON.ToJsonFile(_sv, _FilePath);
                }
            }
        }

        public Dictionary<string, Dictionary<string, string>> UploadParameterList { get; set; } = new Dictionary<string, Dictionary<string, string>>();
    }
}
