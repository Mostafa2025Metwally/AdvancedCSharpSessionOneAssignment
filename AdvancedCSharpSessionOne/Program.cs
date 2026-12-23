namespace AdvancedCSharpSessionOne
{
    internal class Program
    {
        /*
         * Q4:What is a generic method? Write Swap<T> method. 
         *      A generic method is a method that uses type parameters to work with different data types.
         */
        static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        //Q5: Write a generic method FindMax<T> that finds maximum value 
        static T FindMax<T>(T a, T b) where T : IComparable<T>
        {
            return a.CompareTo(b) > 0 ? a : b;
        }

        /*
         * Q6:What is a generic interface? Write IRepository<T>.  
         *      A generic interface is an interface that uses type parameters to define a reusable contract.
         */

        interface IRepository<T>
        {
            void Add(T item);
            T Get(int id);
            void Delete(int id);
        }

        /*
         * Q7:What is the 'struct' constraint? Write an example. 
         *      Ensures that the type argument is a struct.
         */

        class Storage1<T> where T : struct
        {
            public T Data { get; set; }
        }

        /*
         * Q8:What is the 'class' constraint? Write an example. 
         *      Ensures that the type argument is a  class. 
         */
        class Storage2<T> where T : class
        {
            public T Data { get; set; }
        }

        /*
         * Q9:What is the 'new()' constraint? Write an example. 
         *      Ensures that the type argument has a public parameterless constructor. 
         */
        class Factory<T> where T : new()
        {
            public T Create()
            {
                return new T();
            }
        }

        /*
         * Q10:What is the interface constraint? Write an example. 
         *       Ensures that the type argument implements a specific interface. 
         */
        interface IPrintable
        {
            void Print();
        }

        class Storage<T> where T : IPrintable
        {
            public void Display(T item)
            {
                item.Print();
            }
        }

        /*
         * Q11:What is the base class constraint? Write an example. 
         *       Ensures that the type argument inherits from a specific base class. 
         */
        class Animal { }

        class Pet1<T> where T : Animal
        {
            public T Data { get; set; }
        }

        /*
         * Q12:How do you apply multiple constraints? Write an example.  
         *       Use multiple constraints separated by commas.
         */
        class Pet2<T> where T : Animal, IPrintable, new()
        {
            public T Create()
            {
                return new T();
            }
        }


        static void Main(string[] args)
        {
            /*
             * Q1:What is a generic class? Why use generics? 
                    A generic class is a class that works with different data types using type parameters such as T.
                    Why use generics?
                        1. Code reusability.
                        2. Type safety.
                        3. Reduces code duplication.
                        4. Avoids unnecessary casting.

             * Q13:What does the 'default' keyword do in generics? 
                     Returns the default value of a specified type.
                    
             * Q15:What is covariance? Explain the 'out' keyword. 
                     Covariance allows a generic type to accept a more derived type where a less derived type is expected.
                     The out keyword enables covariance in generic interfaces and delegates.     

             * Q16: What is contravariance? Explain the 'in' keyword. 
                      Contravariance allows a generic type to accept a less derived type where a more derived type is expected.
                      The in keyword enables contravariance in generic interfaces and delegates.

             * Q17:What is the difference between covariance and contravariance?
                     Covariance (out)	                        Contravariance (in)
                        Preserves the inheritance direction.	    Reverses the inheritance direction.
                        Used for output values.	                    Used for input values.
                        Returns T.	                                Accepts T. 

             * Q18:How do static members work in generic types? 
                     Each constructed generic type has its own separate static members.
            
             * Q19:How can you inherit from a generic class? 
                    A class can inherit from a generic class by specifying its type argument.

             * Q20:Complete Exercise - Create a generic Cache<TKey, TValue>with Add, Get, Remove, Contains, and expiration support.
                     
             */

        }
    }
}
