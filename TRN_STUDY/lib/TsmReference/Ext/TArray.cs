using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TsmReference
{
    public class TArray<T> where T : struct
    {
        public event TEvent<int, T> ValueChanged;

        private T[] Buffer;

        public int? Length => Buffer?.Length;

        public TArray(int length)
        {
            Buffer = new T[length];
        }

        public T this[int index]
        {
            get => Buffer[index];
            set
            {
                if (index < Buffer?.Length && !Buffer[index].Equals(value))
                {
                    Buffer[index] = value;
                    ValueChanged?.Invoke(this, index, value);
                }
            }
        }

    }

    public class TArray2
    {
        public event TEvent<int, decimal[]> ValueChanged;

        private decimal[][] Buffer;

        public int? Length => Buffer?.Length;

        public TArray2(int length)
        {
            Buffer = new decimal[length][];
        }

        public decimal[] this[int index]
        {
            get => Buffer[index];
            set
            {
                if (index < Buffer?.Length && Buffer[index] == null)
                {
                    Buffer[index] = value;
                    ValueChanged?.Invoke(this, index, value);
                }
                else if (index < Buffer?.Length && !Buffer[index].SequenceEqual(value))
                {
                    Buffer[index] = value;
                    ValueChanged?.Invoke(this, index, value);
                }
            }
        }

    }
}
