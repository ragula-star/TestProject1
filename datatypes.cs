using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject1
{
    public class datatypes
    {
        [Test]
        public void datatypesmethod()
        {
            string name = "Ragula";
            Console.WriteLine(name);
        }

        [Test]
        public static void datatypesmethod2()
        {
            int a = 5, b = 6;
            Console.WriteLine(a + b);
           
        }


    }
}
