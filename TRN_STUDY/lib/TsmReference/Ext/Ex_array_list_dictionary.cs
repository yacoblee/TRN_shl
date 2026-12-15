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
    public static class Ex_array_list_dictionary
    {
        public static void TrySet<T1, T2>(this Dictionary<T1, T2> src, T1 key, T2 val)
        {
            if (src.ContainsKey(key))
            {
                src[key] = val;
            }
            else
            {
                src.Add(key, val);
            }
        }
        public static void TryRemove<T1, T2>(this Dictionary<T1, T2> src, T1 key)
        {
            if (src.ContainsKey(key))
            {
                src.Remove(key);
            }
        }
        public static T2 TryGet<T1, T2>(this Dictionary<T1, T2> src, T1 key)
        {
            if (src.ContainsKey(key))
            {
                return src[key];
            }
            else
            {
                return default;
            }
        } 
        
        public static T[] Initialize<T>(this T[] src, T dst)
        {
            for (int i = 0; i < src?.Length; i++)
            {
                src[i] = dst;
            }

            return src;
        }
        public static void TrySet<T>(this T[] src, int i, T val)
        {
            if (i < src?.Length)
            {
                src[i] = val;
            }
        }
        public static T TryGet<T>(this T[] src, int i)
        {
            if (i < src?.Length)
                return src[i];
            else
                return default;
        }
        public static T[] Copy<T>(this T[] src, int length) where T : struct
        {
            var dst = new T[length];
            Array.Copy(src, dst, length);
            return dst;
        }
        public static T[] Copy<T>(this T[] src) where T : struct
        {
            var dst = new T[src.Length];
            Array.Copy(src, dst, src.Length);
            return dst;
        }
        public static void Clear(this Array arr, object dst)
        {
            for (int i = 0; i < arr?.Length; i++)
            {
                arr.SetValue(dst, i);
            }
        }
        public static int IndexOf(this Array array, object value)
        {
            return Array.IndexOf(array, value);
        } 

        public static T TryGet<T>(this List<T> src, int index)
        {
            if (src == null)
                return default;

            if (0 <= index && index < src.Count)
            {
                return src[index];
            }
            else
            {
                return default;
            }
        }
        public static double Mean(this List<double> values)
        {
            return values.Count == 0 ? 0 : values.Mean(0, values.Count);
        }
        public static double Mean(this List<double> values, int start, int end)
        {
            double s = 0;

            for (int i = start; i < end; i++)
            {
                s += values[i];
            }

            return s / (end - start);
        }
        public static double Variance(this List<double> values)
        {
            return values.Variance(values.Mean(), 0, values.Count);
        }
        public static double Variance(this List<double> values, double mean, int start, int end)
        {
            double variance = 0;

            for (int i = start; i < end; i++)
            {
                variance += Math.Pow((values[i] - mean), 2);
            }

            int n = end - start;
            if (start > 0)
                n -= 1;

            return variance / (n - 1);
        }
        public static double StandardDeviation(this List<double> values)
        {
            return values.Count == 0 ? 0 : values.StandardDeviation(0, values.Count);
        }
        public static double StandardDeviation(this List<double> values, int start, int end)
        {
            double mean = values.Mean(start, end);
            double variance = values.Variance(mean, start, end);

            return Math.Sqrt(variance);
        } 
    }
}
