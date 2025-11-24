using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2
{
    public class k
    {
        public int y;
        public int x;
        public event EventHandler situation;
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            k v = new k { y = 15, x=2 };
            v.situation += situation1;

            
        }
        static void situation1(object sender, EventArgs e)
        {
            Console.WriteLine("ddfd");
        }
    }
}
