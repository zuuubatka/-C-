using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4
{
internal class Count
{    
    private double sum;
    private string mon;
    public double Sum
    {
        get { return sum; }
        set {
            if (value < 0)
            {
                Console.WriteLine("Сумма не может быть отрицательной");
            }
            else
            {
                sum = value;
                    
            }
        }
    }
    public string Mon
    {
        get { return mon; }
        set { mon = value; }
    }
    public Count(double sum, string mon)
    {
        this.sum = sum;
        this.mon = mon;
    }
    public static Count NewValue()
    {
        while (true)
        {
            try
            {
                Console.WriteLine("Введите сумму:");
                double  suminput = double.Parse(Console.ReadLine());
                Console.WriteLine("Введите валюту:");
                string mon = Console.ReadLine();
                Count newCount = new Count(0, mon);
                newCount.Sum = suminput;
                if (newCount.Sum == 0 && suminput != 0)
                {
                    continue;
                }
                return newCount;
            }
            catch (FormatException)
            {
                Console.WriteLine("Введите число!");
            }
        }
    }
    public override string ToString()
    {
        return $"Сумма {Sum} валюта {Mon}";
    }

    public static Count Plus(Count a, Count b)
    {
            if (a.Mon == b.Mon)
                return new Count(a.Sum + b.Sum, a.Mon);
            else
            {
                Console.WriteLine("Валюта должна быть одинаковой!");
                return new Count(0, "Ошибка");
            }
        }
    public static Count operator +(Count a, Count b)
    {
        if (a.Mon == b.Mon)
            return new Count(a.Sum + b.Sum, a.Mon);
        else
        {
            Console.WriteLine("Валюта должна быть одинаковой!");
            return new Count(0, "Ошибка");
        }
    }
    public static Count operator -(Count a, int h)
    {
        return new Count(a.Sum - h, a.Mon);
    }
    public static Count operator +(Count a, int h)
    {
        return new Count(a.Sum + h, a.Mon);
    }
    public static bool operator >=(Count a, Count b)
    {
        if (a.Mon != b.Mon)
        {
            Console.WriteLine("Валюта должна быть одинаковой!");
            return a.Sum == b.Sum;
        }
        else
        return a.Sum > b.Sum; 
    }
    public static bool operator <=(Count a, Count b)
    {
        if (a.Mon != b.Mon)
        {
            Console.WriteLine("Валюта должна быть одинаковой!");
            return a.Sum == b.Sum;
        }
        else
            return a.Sum < b.Sum;
    }
    public static Count operator +(Count a)
    {
        double pr = a.Sum / 100 * 5;
        return new Count(a.Sum+pr , a.Mon);
    }}}
