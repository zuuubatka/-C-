using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string id1 = "12";
            int id2 = 2;
            Id<int>(id2);
            Id<string>(id1);
        }
        static void Id<T> (T id) 
        {
            Console.WriteLine(id);
        }
    }
}
