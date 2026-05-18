using internal_AM;
using ClassLibrary1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace internal_AM
{
    class myclass
    {
        internal int a;
       public  myclass()
        {
            a = 10;
        }
        internal void display()
        {
            Console.WriteLine("value of a is: " + a);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass obj = new myclass();
            obj.display();
            //class1 c1 = new class1();
            //c1.meth1();
            // Console.WriteLine(c1.name);

            class2 obj1 = new class2();
            //obj1.meth2();
        }
    }
}

