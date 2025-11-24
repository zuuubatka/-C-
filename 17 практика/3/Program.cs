using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace _3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rand = new Random();
            int size = 10;
            int[] num = new int[size];
            for (int i = 0; i < size; i++)
            {
                num[i] = rand.Next(-20, 20);
                Console.WriteLine(num[i]);
            }
            //StreamReader reader = new StreamReader("nums.txt");
            using (StreamWriter writer = new StreamWriter("nums.txt"))
            {
                for (int i = 0; i < size; i++)
                {  
                    writer.WriteLine(num[i]);
                }
            }
            string line;
            int sum = 0;
            StreamReader reader1 = new StreamReader("nums.txt");
            while ((line = reader1.ReadLine()) != null)
            {
                int x = Convert.ToInt32(line);
                if (x > 0)
                    sum += x; 
            }
            using (StreamWriter writer = new StreamWriter("nums1.txt"))
            { 
                writer.WriteLine(sum); 
            }


        }
    }
}
