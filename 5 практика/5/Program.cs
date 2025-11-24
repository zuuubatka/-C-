using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5
{
    internal class Program{
        static void Main(string[] args){
            List<Route> routes = new List<Route>();
            while (true){
                Console.WriteLine("Введите информацию о маршруте (Номер маршрута, Станция отправления, Конечная станция, Время отправления, Время прибытия) или '0' для выхода в главное меню:");
                string input = Console.ReadLine();
                if (input.ToLower() == "0"){
                    while (true)
                    {
                        Console.WriteLine("Главное меню: \n" +
                            "1 - Количество маршрутов \n" +
                            "2 - Сортировка маршрутов по номеру маршрута по возрастанию \n" +
                            "3 - Посмотреть информацию о маршруте по номеру \n" +
                            "4 - Изменить информацию о маршруте по номеру");
                        Console.WriteLine("Введите число:");
                        int x = int.Parse(Console.ReadLine());
                        switch (x){
                            case 1:
                                Console.WriteLine($"Количество маршрутов: {routes.Count}");
                                break;
                            case 2:
                                routes.Sort((r1, r2) => r1.number.CompareTo(r2.number));
                                Console.WriteLine("Список маршрутов:");
                                foreach (var route in routes)
                                {
                                    Console.WriteLine(route);
                                }
                                break;
                            case 3:
                                Console.WriteLine("Введите номер маршрута для получения информации:");
                                if (int.TryParse(Console.ReadLine(), out int index) && index >= 0 && index < routes.Count){
                                    Console.WriteLine($"Маршрут: {routes[index - 1]}");}
                                else{
                                    Console.WriteLine("Неверный номер маршрута.");}
                                break;

                            case 4:
                                Console.WriteLine("Введите номер маршрута для изменения информации:");                                
                                if (int.TryParse(Console.ReadLine(), out index) && index >= 0 && index < routes.Count){
                                    Update(routes, index);
                                    Console.WriteLine($"Маршрут: {routes[index]}");}
                                else{
                                    Console.WriteLine("Неверный номер маршрута.");}
                                break;
                        }
                    }
                }
                try{
                    Route route = new Route(input);
                    routes.Add(route);
                    Console.WriteLine("Маршрут добавлен.");}
                catch (Exception ex){
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

            public static void Update(List<Route> routes, int index)
            {
            if (index < 0 || index >= routes.Count)
            {
                Console.WriteLine("Ошибка: Индекс вне диапазона.");
                return;
            }

            Console.WriteLine("Введите новые данные маршрута (Номер маршрута, Начальная станция, Конечная станция, Время отправления, Время прибытия):");
            string input = Console.ReadLine();

            try
            {
                Route updatedRoute = new Route(input);
                routes[index] = updatedRoute; 
                Console.WriteLine("Маршрут успешно обновлен.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Ошибка ввода: " + ex.Message);
                Console.WriteLine("Маршрут не был обновлен.");
            }
            }

    }
    }

