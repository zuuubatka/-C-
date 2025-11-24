using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5
{
    internal class Route
    {
        public int number;
        string stationbeg;
        string stationend;
        string timebeg;
        string timeend;
        public Route(string input){
            string[] parts = input.Split(',');
            if (parts.Length != 5)
                throw new ArgumentException("Неверный ввод. Ожидается: Номер маршрута, Станция отправления, Конечная станция, Время отправления, Время прибытия.");

            if (!int.TryParse(parts[0].Trim(), out number) || number < 1000 || number > 9999)
                throw new ArgumentException("Номер маршрута должен быть четырехзначным целым числом.");
            stationbeg = parts[1].Trim();
            stationend = parts[2].Trim();
            timebeg = parts[3].Trim();
            timeend = parts[4].Trim();
            if (stationbeg.Length > 15 || stationend.Length > 15)
                throw new ArgumentException("Станции не могут превышать 15 символов.");
            if (!TimeSpan.TryParse(parts[3].Trim(), out TimeSpan timeBeg))
                throw new ArgumentException("Время должно быть в формате чч:мм.");
            if (!TimeSpan.TryParse(parts[4].Trim(), out TimeSpan timeEnd))
                throw new ArgumentException("Время должно быть в формате чч:мм.");
        }
        public override string ToString(){
            return $"Номер маршрута: {number}, Начальная станция: {stationbeg}, Конечная станция: {stationend}, " +
                $"Время отправления: {timebeg}, Время прибытия: {timeend}";
        }
        public static Route InputRouteFromConsole(){
            while (true){
                Console.WriteLine("Введите данные маршрута (Номер маршрута, Начальная станция, Конечная станция, Время отправления, Время прибытия):");
                string input = Console.ReadLine();
                try{
                    Route route = new Route(input);
                    return route; 
                }
                catch (ArgumentException ex){
                    Console.WriteLine("Ошибка ввода: " + ex.Message);
                    Console.WriteLine("Попробуйте еще раз.");
                }
            }
        }
        public static void Update(List<Route> routes, int index){
            if (index < 0 || index >= routes.Count){
                Console.WriteLine("Ошибка: Индекс вне диапазона.");
                return;
            }
            Console.WriteLine("Введите новые данные маршрута (Номер маршрута, Начальная станция, Конечная станция, Время отправления, Время прибытия):");
            string input = Console.ReadLine();
            try{
                Route updatedRoute = new Route(input);
                routes[index] = updatedRoute; 
                Console.WriteLine("Маршрут успешно обновлен.");
            }
            catch (ArgumentException ex){
                Console.WriteLine("Ошибка ввода: " + ex.Message);
                Console.WriteLine("Маршрут не был обновлен.");
            }
        }
    }
}
