using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment10
{
    public class Utilits
    {
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

    }

}
