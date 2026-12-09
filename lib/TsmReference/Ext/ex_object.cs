using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.ComponentModel;
using System.Drawing;
using Newtonsoft.Json;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Globalization;
using System.Reflection;
using System.Collections;
using System.IO;

namespace TsmReference
{
    public static partial class EX
    {
        public static bool IsNull(this object obj)
        {
            return obj == null;
        }
        public static bool IsNotNull(this object obj)
        {
            return obj != null;
        }
        
        public static T ToDeepClone<T>(this T source) where T : new()
        {
            if (!typeof(T).IsSerializable)
            {
                // fail
                return source;
            }

            try
            {
                object result = null;
                using (var ms = new MemoryStream())
                {
                    var formatter = new BinaryFormatter();
                    formatter.Serialize(ms, source);
                    ms.Position = 0;
                    result = (T) formatter.Deserialize(ms);
                    ms.Close();
                }

                return (T) result;
            }
            catch (Exception)
            {
                // fail
                return new T();
            }
        }

        public static T Is<T>(this object s)
        {
            if (s == null)
                return default;

            if (s is T d)
            {
                return d;
            }
            else
            {
                return default;
            }
        }
        public static byte[] StructureToByte(this object obj)
        {
            int datasize = Marshal.SizeOf(obj);           // 구조체에 할당된 메모리의 크기를 구한다.
            IntPtr buff = Marshal.AllocHGlobal(datasize); // 비관리 메모리 영역에 구조체 크기만큼의 메모리를 할당한다.

            Marshal.StructureToPtr(obj, buff, false);     // 할당된 구조체 객체의 주소를 구한다.

            byte[] data = new byte[datasize];               // 구조체가 복사될 배열
            Marshal.Copy(buff, data, 0, datasize);        // 구조체 객체를 배열에 복사
            Marshal.FreeHGlobal(buff);                    // 비관리 메모리 영역에 할당했던 메모리를 해제함

            return data;
        }
        public static string Join(params object[] s)
        {
            return string.Join(" | ", s);
        }
    }
}
