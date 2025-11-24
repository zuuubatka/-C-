using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1
{
    enum Street
    {
        Северная,
        Южная,
        Западная,
        Восточная
    }
    struct Market
    {
        public string name;
        public Street street;
        public int count;
        public double sum;
        public Market(string name, Street street, int count, double sum)
        {
            this.name = name;
            this.street = street;
            this.count = count;
            this.sum = sum;
        }
        public void Display()
        {
            Console.WriteLine($"Магазин {name}, расположенный на улице {street} " +
                $"обслужил {count} клиентов и получил выручку {sum}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Clear();
            Stack<Market> stack = new Stack<Market>();
            stack.Push(new Market("Солнышко", Street.Южная, 45, 200000));
            stack.Push(new Market("Фрукты и овощи", Street.Южная, 18, 100000));
            stack.Push(new Market("Все для дома", Street.Северная, 50, 200000));
            stack.Push(new Market("Домашний", Street.Восточная, 80, 590000));

            Console.WriteLine("Список магазинов:");
            Stack<Market> newstack = new Stack<Market>();
            Stack<Market> strstack = new Stack<Market>();
            Stack<Market> sumstack = new Stack<Market>();
            while (stack.Count > 0)
            {
                Market market = stack.Pop();
                market.Display();
                newstack.Push(market);
                sumstack.Push(market);
                if (market.street == Street.Южная)
                    strstack.Push(market);
            }
            while (true)
            {
                Console.WriteLine("Выберите действие: \n" +
                    "1 - Удалить магазин, расположенный в стеке перед магазином с минимальной выручкой на одного покупателя \n" +
                    "2 - В новый стек скопировать все магазины по улице Южная\n" +
                    "3 - Определить среднюю выручку всех магазинов");
                int x = int.Parse(Console.ReadLine());
                switch (x)
                {
                    case 1:
                        
                        double min = double.MaxValue;
                        Market? marketmin = null;
                        Market? marketbeforemin = null;
                        while (newstack.Count > 0)
                        {
                            Market market = newstack.Pop();
                            market.Display();
                            double count1 = market.sum / market.count;
                            Console.WriteLine($"Выручка на одного покупателя: {count1}");
                            if (count1 < min)
                            {
                                marketbeforemin = marketmin;
                                marketmin = market;
                                min = count1;
                            }
                            marketmin = market;
                        }
                        while (newstack.Count > 0)
                        {
                            Market market = newstack.Pop();
                            if (!market.Equals(marketmin))
                            {
                                newstack.Push(market);
                            }
                        }
                        Console.WriteLine($"Удален магазин перед магазином с минимальной выручкой: {marketbeforemin.Value.name}");
                        break;
                    case 2:
                        while (strstack.Count > 0)
                        {
                            Market market = strstack.Pop();
                            market.Display();
                        }
                        break;
                    case 3:
                        double sumall = 0;
                        while (sumstack.Count > 0)
                        {
                            Market market = sumstack.Pop();
                            sumall += market.sum;
                            market.Display();
                        }
                        Console.WriteLine($"Выручка всех магазинов: {sumall}");
                        break;
                }
            }
        }
    }
}
