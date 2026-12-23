using System;
using System.Collections.Generic;
using System.Text;

namespace AdvancedCSharpSessionOne
{
    /*
     * Q3:What are multiple type parameters? Write Pair<TKey, TValue>.
     *      Multiple type parameters allow a generic class to work with more than one data type.
     */
    internal class Pair<TKey, TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }
    }
    
}
