using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Date date = new Date(1, 02, 2020);
            
            while (true)
            {
                Console.WriteLine("Выберите действие: \n" +
                "1 - вывести дату \n" +
                "2 - клонировать дату и изменить ее\n" +
                "3 - вывести следующий день \n" +
                "4 - вывести предыдущий день \n" +
                "5 - проверить високосный ли год \n" +
                "6 - прибавить х дней \n" +
                "7 - отнять х дней \n" +
                "0 - выход");

                int a;
                while (true)
                {
                    string input = Console.ReadLine();

                    try
                    {
                        a = int.Parse(input);
                        if (a < 0 || a > 7)
                        {
                            Console.WriteLine("Введите число в диапазоне от 0 до 7.");
                        }
                        else
                        {
                            break;
                        }
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Ошибка: Введено некорректное число. Пожалуйста, попробуйте снова.");
                    }
                }
             
                switch (a)
                    {
                        case 1:
                            Console.WriteLine(date);
                            break;
                        case 2:
                        Day:
                            Console.WriteLine("Введите день:");
                            int day = int.Parse(Console.ReadLine());
                            if (day > 31)
                            {
                                Console.WriteLine("В месяце не может быть больше 31 дня");
                                goto Day;
                            }
                        Month:
                            Console.WriteLine("Введите месяц:");
                            int month = int.Parse(Console.ReadLine());
                            if (month > 12)
                            {
                                Console.WriteLine("Существует всего 12 месяцев");
                                goto Month;
                            }
                            Console.WriteLine("Введите год:");
                            int year = int.Parse(Console.ReadLine());
                            Date clondate = (Date)date.Clone();
                            clondate = new Date(day, month, year);
                            Console.WriteLine(clondate);
                            break;
                        case 3:
                            Console.WriteLine(date.Next());
                            break;
                        case 4:
                            Console.WriteLine(date.Prev());
                            break;
                        case 5:
                            bool vis = date.IsLeapYear();
                            if (vis == true)
                                Console.WriteLine("Год високосный");
                            else
                                Console.WriteLine("Год не високосный");
                            break;
                        case 6:
                            Console.WriteLine("Введите сколько прибавить дней: ");
                            int x = int.Parse(Console.ReadLine());
                            Console.WriteLine(date.Plus(x));
                            break;
                        case 7:
                            Console.WriteLine("Введите сколько отнять дней: ");
                            int y = int.Parse(Console.ReadLine());
                            Console.WriteLine(date.Minus(y));
                            break;
                        case 8:
                            return;
                    }
                }
            } 
        }
    }

