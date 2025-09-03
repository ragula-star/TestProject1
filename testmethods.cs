using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject1
{
    internal class testmethods : Methodtest // inheritance,while using this no need object directly run the program
    {
        [Test]
        public void retest() //we cannot call default or normal method in to another class
        {
            //we have to create object for call another method in to new class

           // Methodtest test = new Methodtest();
            //  test.methodtest();

            //this is for static method 
            //  Methodtest.methodtest3(); //we can only call static method into another class

            //call by value method
            // int number = 10;
            // Methodtest cal = new Methodtest();
            // cal.callvauetest(number);

            //call function for same methos different parametter
            // test.methodtest4(4,"test"); //Multiple method parent method
            // methodtest4();
          int val = methodtest5(10, 5); //we removed the object name "test"
            Console.WriteLine(val);
        }
        //Multiple method child method
        public void methodtest4()
        {
            Console.WriteLine("overriding test");
        }
    }
}
