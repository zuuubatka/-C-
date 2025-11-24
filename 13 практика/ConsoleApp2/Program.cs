using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConsoleApp2
{
    
    internal class Program
    {
        public delegate void MyDelegate();
        static void Main(string[] args)
        {

            MyDelegate del = new MyDelegate(print);
            del += print1;
            del();

        }
        public static void print()
        {
            Console.WriteLine("ооаоуаоу");
        }
        public static void print1()
        {
            Console.WriteLine("11111111111");
        }
    }
}
