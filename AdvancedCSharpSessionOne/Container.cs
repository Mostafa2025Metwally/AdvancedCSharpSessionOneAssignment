using System;
using System.Collections.Generic;
using System.Text;

namespace AdvancedCSharpSessionOne
{

    //Q2: Write a generic class Container<T> with Add and Get methods.
    internal class Container<T>
    {
        private T Value;
        public void Add (T value)
        {
            Value = value;
        }

        public T Get()
        {
            return Value;
        }
    }
}
