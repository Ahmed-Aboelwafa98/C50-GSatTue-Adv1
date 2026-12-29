using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment10
{
    public class Printer<T> where T : IPrintable
    {
        public void PrintItem(T item) => item.Print();
    }
}
