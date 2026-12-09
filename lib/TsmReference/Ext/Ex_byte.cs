using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace TsmReference
{
    public static class Ex_byte
    {
        public static string ToHex(this byte bt)
        {
            return bt.ToString("X2");
        }
        public static string BytesToHexs(this byte[] bytes)
        {
            var hexs = "";
            for (int i = 0; i < bytes?.Length; i++)
            {
                hexs += bytes[i].ToHex();
            }
            return hexs;
        }
        public static int[] BytesToWords(this byte[] bytes)
        {
            return bytes.BytesToHexs().HexsToInts();
        }
        public static string BytesToString(this byte[] data)
        {
            return string.Join(" ", data.Select(byt => Convert.ToString(byt, 2).PadLeft(8, '0')));
        }
        public static bool IsDiff(this byte src, ref byte dst)
        {
            if (dst != src)
            {
                dst = src;
                return true;
            }
            return false;
        }
        public static T ByteToStructure<T>(this byte[] data) where T : struct
        {
            IntPtr buff = Marshal.AllocHGlobal(data.Length);  // 배열의 크기만큼 비관리 메모리 영역에 메모리를 할당한다.
            Marshal.Copy(data, 0, buff, data.Length);         // 배열에 저장된 데이터를 위에서 할당한 메모리 영역에 복사한다.

            var type = typeof(T);
            object obj = Marshal.PtrToStructure(buff, type);  // 복사된 데이터를 구조체 객체로 변환한다.
            Marshal.FreeHGlobal(buff);                        // 비관리 메모리 영역에 할당했던 메모리를 해제함

            if (Marshal.SizeOf(obj) != data.Length)          // 구조체와 원래의 데이터의 크기 비교
            {
                return default(T); // 크기가 다르면 null 리턴
            }

            return (T)obj;
        }
    }
}
