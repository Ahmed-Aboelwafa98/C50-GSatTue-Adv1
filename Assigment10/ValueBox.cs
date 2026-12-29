using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment10
{
    public class ValueBox<T> where T : struct
    {
        public T? Value { get; set; }

        public static implicit operator T(ValueBox<T> v)
        {
            throw new NotImplementedException();
        }
    }
}
