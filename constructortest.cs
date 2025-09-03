using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject1
{
    public class Constructortest
    {
        public Constructortest()
        {
            Console.WriteLine("constructor block");
        }

        [Test]
        public void constest()
        {
            Console.WriteLine(" this is not constructor");
        }
        
    }

    
   
}
