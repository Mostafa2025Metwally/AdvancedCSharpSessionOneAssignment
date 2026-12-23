using System;
using System.Collections.Generic;
using System.Text;

namespace AdvancedCSharpSessionOne
{
    //Q14: Write a SafeList<T> that returns default when the index is invalid. 
    public class SafeList<T>
    {
        private T[] items = new T[10];

        public T this[int index]
        {
            get
            {
                if (index >= 0 && index < items.Length)
                    return items[index];

                return default;
            }

            set
            {
                if (index >= 0 && index < items.Length)
                    items[index] = value;
            }
        }
    }
}
