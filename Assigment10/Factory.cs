using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment10
{
    public class Factory<T> where T : new()
    {
        public T Create() => new T();
    }
    public class Student
    { };
    }
