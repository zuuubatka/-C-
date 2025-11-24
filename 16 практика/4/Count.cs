using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4
{
    internal class Count<T> where T : struct, IComparable
    {
        private T sum;
        private string mon;

        public T Sum
        {
            get { return sum; }
            set
            {
                sum = value;
            }
        }

        public string Mon
        {
            get { return mon; }
            set { mon = value; }
        }

        public Count(T sum, string mon)
        {
            this.Sum = sum;
            this.Mon = mon;
        }

        public static Count<T> NewValue()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("Введите сумму:");
                    T sumInput = (T)Convert.ChangeType(Console.ReadLine(), typeof(T));
                    Console.WriteLine("Введите валюту:");
                    string Mon = Console.ReadLine();
                    return new Count<T>(sumInput, Mon);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Введите корректное число!");
                }
            }
        }
        public override string ToString()
        {
            return $"Сумма {Sum} валюта {Mon}";
        }

        public static Count<T> Plus(Count<T> a, Count<T> b)
        {
            if (a.Mon == b.Mon)
            {
                dynamic sumA = a.Sum;
                dynamic sumB = b.Sum;
                return new Count<T>(sumA + sumB, a.Mon);
            }
            else
            {
                Console.WriteLine("Валюта должна быть одинаковой!");
                return new Count<T>(default(T), "Ошибка");
            }
        }
        public static Count<T> operator +(Count<T> a, Count<T> b)
        {
            if (!a.Mon.Equals(b.Mon))
            {
                throw new InvalidOperationException("Валюта должна быть одинаковой!");
            }

            dynamic sumA = a.Sum;
            dynamic sumB = b.Sum;

            return new Count<T>(sumA + sumB, a.Mon);
        }

        public static Count<T> operator -(Count<T> a, double amount)
        {
            dynamic sumA = a.Sum;
            return new Count<T>(sumA - amount, a.Mon);
        }

        public static Count<T> operator +(Count<T> a, double amount)
        {
            dynamic sumA = a.Sum;
            return new Count<T>(sumA + amount, a.Mon);
        }

        public static bool operator >(Count<T> a, Count<T> b)
        {
            if (!a.Mon.Equals(b.Mon))
            {
                throw new InvalidOperationException("Валюта должна быть одинаковой!");
            }

            return a.Sum.CompareTo(b.Sum) > 0;
        }

        public static bool operator <(Count<T> a, Count<T> b)
        {
            if (!a.Mon.Equals(b.Mon))
            {
                throw new InvalidOperationException("Валюта должна быть одинаковой!");
            }

            return a.Sum.CompareTo(b.Sum) < 0;
        }

        public static Count<T> operator ++(Count<T> a)
        {
            dynamic sumA = a.Sum;
            double interest = sumA * 0.05; // 5% от суммы
            return new Count<T>(sumA + interest, a.Mon);
        }
    }
}