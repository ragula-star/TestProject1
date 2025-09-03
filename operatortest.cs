using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject1
   
{
   
    public class operatortest
    {
        string samsung; //global variable

        [Test]
        public void productname()
        {
            samsung = "phone";
            Console.WriteLine("samsung");
            productdescription();
        }
        [Test]
        public void productdescription()
        {
            Console.WriteLine(samsung);
        }

    }
}
