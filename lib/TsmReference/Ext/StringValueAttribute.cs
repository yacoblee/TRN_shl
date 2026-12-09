using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace TsmReference
{
    public static class ex_stringValueAttribute
    {
        public static string GetEnumStringValue(this Enum value)
        {
            // Get the type
            var type = value.GetType();

            // Get fieldinfo for this type
            var fieldInfo = type.GetField(value.ToString());

            // Get the stringvalue attributes
            var attribs = fieldInfo.GetCustomAttributes(typeof(StringValueAttribute), false) as StringValueAttribute[];

            // Return the first if there was a match.
            //return attribs.Length > 0 ? attribs[0].StringValue : value.ToString();
            var ret = attribs?.FirstOrDefault()?.StringValue ?? value.ToString();

            return ret.IsDigit() ? default : ret;
        }

        public static string[] GetEnumStringValues(this Type s)
        {
            return s.GetAllCustomAttributes<StringValueAttribute>().Select(x => x.StringValue).ToArray();
        }

        /// <summary>
        /// Enum의 StringValue 값에 맞는 Enum 값을 찾아 반환한다.
        /// ex) Sv.Get.AAAType = comBox1.SelectedItem.ToEnumFromStringValue();
        /// </summary>
        public static T StringValueToEnum<T>(this string value) where T : Enum
        {
            var list = Enum.GetValues(typeof(T)).Cast<T>();
            foreach (var item in list)
            {
                if (item.GetEnumStringValue() == value)
                {
                    return item;
                }
            }

            return default;
        }

        /// <summary>
        /// Enum의 모든 Custom attribute 정보들을 반환한다.
        /// </summary>
        public static List<T> GetAllCustomAttributes<T>(this Type value) where T : Attribute
        {
            List<T> list = new List<T>();

            var fields = value.GetFields();
            for (int i = 0; i < fields.Length; i++)
            {
                var attribute = fields[i].GetCustomAttribute<T>();
                if (attribute != null)
                {
                    list.Add(attribute);
                }
            }

            return list;
        }

        public static T GetAttribute<T>(this Enum value) where T : Attribute
        {
            // Get the type
            var type = value?.GetType();

            // Get fieldinfo for this type
            var fieldInfo = type?.GetField(value.ToString());

            // Get the stringvalue attributes
            var attribs = fieldInfo?.GetCustomAttributes(typeof(T), false) as T[];

            // Return the first if there was a match.
            return attribs?.Length > 0 ? attribs[0] : null;
        }

    }

    public class StringValueAttribute : Attribute
    {
        private string _value;

        public StringValueAttribute(string value)
        {
            _value = value;
        }

        public string StringValue
        {
            get
            {
                return _value;
            }
        }
    }
}
