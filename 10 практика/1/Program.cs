using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1
{
internal class Program
{

static IList<Route> routes = new List<Route>();
static void Main(string[] args){
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Clear();
            routes.Add(new Route(1234, "jnnj", "kjnn", "15:06", "18:02"));
routes.Add(new Route(5201, "hhbjhbh", "huhihi", "20:06", "04:42"));
routes.Add(new Route(8056, "апапаапп", "кекеекек", "00:06", "04:10"));
while (true){
    Console.WriteLine("Выберите действие: \n" +
        "1 - вывод маршрутов \n" +
        "2 - добавить маршрут\n" +
        "3 - удалить маршрут по индексу \n" +
        "4 - сортировка");
    int x = int.Parse(Console.ReadLine());
    switch (x){
        case 1:
            Console.WriteLine("Маршруты:");
            Print();
            break;
        case 2:
            Console.WriteLine("Введите информацию о маршруте (Номер маршрута, Станция отправления, Конечная станция, Время отправления, Время прибытия) или '0' для выхода в главное меню:");
            string input = Console.ReadLine();
            try{
                routes.Add(new Route(input));
                Console.WriteLine("Маршрут добавлен");
            }
            catch (Exception ex){
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            break;
        case 3:
            Console.WriteLine("Введите индекс маршрута:");
            int u = int.Parse(Console.ReadLine());
            routes.RemoveAt(u);
            Console.WriteLine("Маршрут удален");
            break;
        case 4:
            while (true){
                Console.WriteLine("Выберите критерий сортировки: \n" +
                    "0 - по возрастанию \n" +
                    "1 - по убыванию ");
                int o = int.Parse(Console.ReadLine());
                Sort so = (Sort)o;
                switch (o){
                    case 0:
                        Console.WriteLine("Выберите критерий сортировки: \n" +
                        "0 - по номеру \n" +
                        "1 - по начальной станции \n" +
                        "2 - по конечной станции \n" +
                        "3 - по времени отправления \n" +
                        "4 - по времени прибытия");
                        int y = int.Parse(Console.ReadLine());
                        SortCr sy = (SortCr)y;
                        switch (y){
                            case 0:
                                var comparer = new RouteComparer(sy, so);
                                var sortedRoutes = new List<Route>(routes);
                                sortedRoutes.Sort(comparer);
                                Prints(sortedRoutes);
                                break;
                            case 1:
                                comparer = new RouteComparer(sy, so);
                                sortedRoutes = new List<Route>(routes);
                                sortedRoutes.Sort(comparer);
                                Prints(sortedRoutes);
                                break;
                            case 2:
                                comparer = new RouteComparer(sy, so);
                                sortedRoutes = new List<Route>(routes);
                                sortedRoutes.Sort(comparer);
                                Prints(sortedRoutes);
                                break;
                            case 3:
                                comparer = new RouteComparer(sy, so);
                                sortedRoutes = new List<Route>(routes);
                                sortedRoutes.Sort(comparer);
                                Prints(sortedRoutes);
                                break;
                            case 4:
                                comparer = new RouteComparer(sy, so);
                                sortedRoutes = new List<Route>(routes);
                                sortedRoutes.Sort(comparer);
                                Prints(sortedRoutes);
                                break;
                        }
                        break;
                    case 1:
                        Console.WriteLine("Выберите критерий сортировки: \n" +
                        "0 - по номеру \n" +
                        "1 - по начальной станции \n" +
                        "2 - по конечной станции \n" +
                        "3 - по времени отправления \n" +
                        "4 - по времени прибытия");
                        y = int.Parse(Console.ReadLine());
                        sy = (SortCr)y;
                        switch (y){
                            case 0:
                                var comparer = new RouteComparer(sy, so);
                                var sortedRoutes = new List<Route>(routes);
                                sortedRoutes.Sort(comparer);
                                Prints(sortedRoutes);
                                break;
                            case 1:
                                comparer = new RouteComparer(sy, so);
                                sortedRoutes = new List<Route>(routes);
                                sortedRoutes.Sort(comparer);
                                Prints(sortedRoutes);
                                break;
                            case 2:
                                comparer = new RouteComparer(sy, so);
                                sortedRoutes = new List<Route>(routes);
                                sortedRoutes.Sort(comparer);
                                Prints(sortedRoutes);
                                break;
                            case 3:
                                comparer = new RouteComparer(sy, so);
                                sortedRoutes = new List<Route>(routes);
                                sortedRoutes.Sort(comparer);
                                Prints(sortedRoutes);
                                break;
                            case 4:
                                comparer = new RouteComparer(sy, so);
                                sortedRoutes = new List<Route>(routes);
                                sortedRoutes.Sort(comparer);
                                Prints(sortedRoutes);
                                break;
                        }
                        break;
}}}}

}
public static void Print(){
IEnumerator<Route> enumerator1 = routes.GetEnumerator();
while (enumerator1.MoveNext()){
    Console.WriteLine(enumerator1.Current);
}
}
public static void Prints(IEnumerable<Route> routes){
IEnumerator<Route> enumerator1 = routes.GetEnumerator();
Console.WriteLine("Маршруты:");
while (enumerator1.MoveNext()) {
    Console.WriteLine(enumerator1.Current);
}
}
}
}
