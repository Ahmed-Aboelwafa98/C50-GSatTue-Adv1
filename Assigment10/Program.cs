using com.sun.corba.se.PortableActivationIDL;
using DocumentFormat.OpenXml.Vml.Spreadsheet;
using SolrNet.Utils;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;

namespace Assigment10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question
            //Q1: What is a generic class? Why use generics?
            //A generic class is a class that uses a type parameter such as T instead of a specific type. The actual type is specified when the class is used.
            //Generics allow you to create classes, methods, and data structures that can work with any data type while providing type safety and reducing code duplication.
            //Q2: Write a generic class Container<T> with Add and Get methods.
            //  private List<T> items = new List<T>();
            //public void Add(T item)
            //{
            //    items.Add(item);
            //}
            //public T Get(int x)
            //{
            //    return items[x];
            //}
            //}
            //Q3:What are multiple type parameters? Write Pair<TKey,
            //TValue >.
            //     class Pair<TKey, TValue>
            //{
            //    public TKey Key { get; set; }
            //    public TValue Value { get; set; }
            //    public Pair(TKey key, TValue value)
            //    {
            //        Key = key;
            //        Value = value;
            //    }
            //}
            //Q4: What is a generic method? Write Swap<T> method.
            //int x = 1, y = 2;
            //Utilits.Swap(ref x, ref y);
            //Q5: Write a generic method FindMax<T> that finds maximum value
            //T FindMax<T>(params T[] items) where T : IComparable<T>
            //{
            //    if (items == null || items.Length == 0)
            //        throw new ArgumentException("Array is empty");
            //    T max = items[0];
            //    foreach (T item in items)
            //    {
            //        if (item.CompareTo(max) > 0)
            //            max = item;
            //    }
            //    return max;
            //}
            //Console.WriteLine(FindMax(3, 9, 2));
            //Q6: What is a generic interface? Write IRepository<T>.
            //A generic interface is an interface that uses type parameters to define methods and properties that can work with different data types. It allows for greater flexibility and reusability of code.
            //Q7: What is the 'struct' constraint? Write an example.
            //int a = new ValueBox<int>();
            //Q8: What is the 'class' constraint? Write an example.
            //public class ValueBox<T> where T : class
            //{public T? Value { get; set; }
            //public bool IsEmpty => Value == null;}
            //var a = new RefBox<string>();
            //Q9: What is the 'new()' constraint? Write an example.
            //Student s = new Factory<Student>().Create();
            //Q10: What is the interface constraint? Write an example.
            //
            //Q11: What is the base class constraint? Write an example.
            //
            //Q12: How do you apply multiple constraints? Write an example.
            //
            //Q13: What does the 'default' keyword do in generics?
            //The 'default' keyword in generics is used to return the default value of a type parameter. For reference types, it returns null, and for value types, it returns the default value (e.g., 0 for int, false for bool).
            //Q14: Write a SafeList<T> that returns default when the index is
            ////invalid.
            //SafeList<int> list = new SafeList<int>();
            //list.Add(10);
            //Console.WriteLine(list.Get(5));
            //Q15: What is covariance? Explain the 'out' keyword.
            //Covariance allows you to use a more derived type than originally specified. It is typically used with interfaces and delegates. The 'out' keyword is used to specify that a type parameter is covariant, meaning it can be substituted with a more derived type.
            //Q16: What is contravariance? Explain the 'in' keyword.
            //Action<object> printObject = o => Console.WriteLine(o);
            //Action<string> printString = printObject;
            //Q17: What is the difference between covariance and
            //contravariance ?
            //Covariance allows a method to return a more derived type than specified, while contravariance allows a method to accept parameters of a less derived type. Covariance is typically used with return types, while contravariance is used with input parameters.
            //Q18: How do static members work in generic types?
            //Static members in generic types are shared across all instances of the generic type, regardless of the specific type parameter used. This means that if you have a static member in a generic class, it will be the same for all instances of that class, regardless of the type parameter.
            //Q19: How can you inherit from a generic class?
            //You can inherit from a generic class by specifying the type parameter(s) in the derived class. For example:

            #endregion
        }
    }
}
