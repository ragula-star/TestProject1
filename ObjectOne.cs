using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject1
{
    public class ObjectOne
    {
        string computer;
        int mfy;
        
        public void objecttest(string Cname, int mfyear)
        {
            computer = Cname;
            mfy = mfyear;

            Console.WriteLine(computer+"_"+mfy);
        }
    }
}
