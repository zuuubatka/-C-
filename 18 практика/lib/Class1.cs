using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using RGiesecke.DllExport;

namespace lib
{
    public class Class1
    {
    }

    public class DllExport
    {
        // Экспорт функции для использования в других приложениях
        [DllExport("CalculateFunction", CallingConvention = CallingConvention.StdCall)]
        public static double Calcul(double x)
        {
            if (x <= -3)
            {
                return -2;
            }
            else if (x <= 0)
            {
                return -2 + (x + 3) * 1.0 / 3.0;
            }
            else if (x <= 3)
            {
                return 1 - (x - 0) * 1.0 / 3.0;
            }
            else if (x <= 8)
            {
                return 0;
            }
            else
            {
                return 0 + (x - 8) * 1.0 / 2.0;
            }
        }

    }
}
