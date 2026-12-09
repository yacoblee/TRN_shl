using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TsmReference
{
    public class TPacket<T> where T : class
    {
        public static string GetPacket(T data)
        {
            if (data == null)
                return string.Empty;

            return JsonConvert.SerializeObject(data);
        }

        public static T Parse(string jsonString)
        {
            if (string.IsNullOrEmpty(jsonString))
                return null;

            try
            {
                T retVal = JsonConvert.DeserializeObject<T>(jsonString);
                return retVal;
            }
            catch (Exception)
            { // 변수 만들고 사용하지 않으면 오류남.
                return null;
            }
        }
    }
}
