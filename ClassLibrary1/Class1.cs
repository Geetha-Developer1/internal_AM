using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    internal class Class1
    {
        internal string name;
        public void meth()
        {
            name="ABC";
            Console.WriteLine("Name is:" + name);
        }
    }
    public class class2
    {
        internal string name1;
        internal void meth1()
        {
            name1 = "ABC";
            Console.WriteLine("Name is:" + name1);
        }
    }
}
