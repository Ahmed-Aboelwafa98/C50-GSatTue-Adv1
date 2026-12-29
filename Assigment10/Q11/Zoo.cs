using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment10.NewFolder
{
    public class Zoo<T> where T : Animal
    {
        public void MakeSound(T animal) => animal.Speak();
    }
}
