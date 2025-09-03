using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject1
{
    public class Methodtest
    {
        [Test]
        public void methodtest() //default or normal method
        {
            int a = 1;
            int b = 2;
            Console.WriteLine(a+b);
            methodtest2(); //call the methodtest 2 in to the same method class, mwthodtest
        } //we can call other default methods in to that block of code

        [Test]
        public void methodtest2() //default or normal mthod
        {
            Console.WriteLine("the output is:");

        }
        [Test]
        public static void methodtest3() //this is static method
        {
            Console.WriteLine("hello") ;
        }

        //call by value
       
        public void callvauetest(int c)

        {
            Console.WriteLine("call by value:"+c);

        }

        //same name of the method passing different parameter
        
        public void methodtest4(int d, string name)
        {
            Console.WriteLine(" number:" + d, "string:" + name);

        }

        //return value
        public int methodtest5(int num1, int num2)
        {
            int a = num1, b=num2, result;
            return result= a*b;

        }

    }
}
