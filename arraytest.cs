using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace TestProject1
{
    public class arraytest
    {
        //Method 1
        [Test]
        public void array()
        {
            int[] array = new int[4];
            array[0] = 33;
            array[1] = 55;
            array[2] = 60;
            array[3] = 70;
            Console.WriteLine("array value" + array[2]);

            //metho2
            int[] arr = new int[2] { 12, 20 };
            Console.WriteLine("array value" + arr[1]);

            //method3
            int[] arr2 = { 1, 7, 9 };
            Console.WriteLine("array value" + arr2[0]);

            foreach(int i in arr2)
            {
                Console.WriteLine(i);
            }

            



        }
        [Test]
         public void arraystring()
        {
            string[] arrays = new string[3];
            arrays[0] = "guhan";
            arrays[1] = "kaashvi";
            arrays[2] = "ragula";
            Console.WriteLine("2");

            foreach(string i in arrays)
            {
                Console.WriteLine(i);
            }


        }
        //object array
        [Test]
        public void objectarray()
        {
            object[] arrayss = new object[3];
            arrayss [0] = 4;
            arrayss[1] = " ragula";
            arrayss[2] = 7;
            
            foreach(object o in arrayss)
            {
                Console.WriteLine(o);
            }

            


        }
        [Test]
        //array list
        public void TestArrayList()
        {
            ArrayList list = new ArrayList();
            list.Add(5);
            list.Add(6);
            list.Add("selenium automation");
            Console.WriteLine(list[1]);

            foreach (object obj in list)
            {
                Console.WriteLine("--------------------------");
                Console.WriteLine("array list" + list.ToString());
            }

               

        }

        
    }


}
