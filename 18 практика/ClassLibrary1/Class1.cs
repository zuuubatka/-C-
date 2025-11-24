using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Class1
    {
        public static double Hi (double x)
        {
            if (x < -5){
                return -3; 
            }
            else if (x >= -5 && x <= -3){
                return x + 3; 
            }
            else if (x > -3 && x <= 3){
                return Math.Sqrt(9 - x * x); 
            }
            else if (x > 3 && x <= 8){
                return 0.6*x - 1.8; 
            }
            else{
                return 3;
            }
        }
    }
}
