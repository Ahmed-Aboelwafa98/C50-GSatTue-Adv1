using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment10
{
    public interface IPrintable
    {
        void Print();
    }

    public class Report : IPrintable
    {
        public void Print() => Console.WriteLine("Report");
    }

    
}
