using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment10
{
    internal interface IConsumer<T>
    {
        void Consume(T item);
    }
}
