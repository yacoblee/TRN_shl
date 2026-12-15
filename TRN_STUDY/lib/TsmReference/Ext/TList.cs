using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TsmReference
{
    public class TList<T>
    {
        public event TEvent<int, T> ValueChanged;

        private List<T> Buffer;

        public int? Count => Buffer?.Count;

        public TList()
        {
            Buffer = new List<T>();
        }

        public void Add(T value)
        {
            Buffer.Add(value);
        }

        public T this[int index]
        {
            get => Buffer[index];
            set
            {
                if (index < Buffer?.Count && !Buffer[index].Equals(value))
                {
                    Buffer[index] = value;
                    ValueChanged?.Invoke(this, index, value);
                }
            }
        }
    }
}
