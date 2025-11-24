using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program{
        static void Main(string[] args){
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Clear();
            List<VideoTex> tex = new List<VideoTex>{
                new Mag("АудиоТех", "Самая лучшая", 1520, YN.нет, YN.нет, YN.да),
                new Mag("Htffdf", "dfdfd", 1800, YN.да, YN.да, YN.нет),
                new Mag("аппаап", "цуууу", 1600, YN.да, YN.да, YN.нет),
                new TV("ллшглг", "afdfd", 2020, 8000, Type.ЭЛТ, "16:9", YN.да),
                new TV("еннонеон", "dfdfd", 2010, 8000, Type.ЭЛТ, "3:4", YN.нет),
                new Mag("ждвжыдвб", "ытомыв", 100, YN.нет, YN.нет, YN.нет)
            };
            while (true){
                Console.WriteLine("Выберите действие:");
                Console.WriteLine("1 - вывести весь список,\n" +
                                  "12 - вывести список видеомагнитофонов,\n" +
                                  "13 - вывести список телевизоров,\n" +
                                  "2 - добавить новый видеомагнитофон,\n" +
                                  "3 - добавить новый телевизор\n" +
                                  "4 - определение типа элемента списка по номеру, \n" +
                                  "5 - сортировка телевизоров \n" +
                                  "0 - выход");
                int x = int.Parse(Console.ReadLine());
                switch (x){
                    case 1:
                        Console.WriteLine("Список техники: ");
                        foreach (VideoTex videoTex in tex){
                            videoTex.Display();
                        }
                        break;
                    case 12:
                        Console.WriteLine("Список видеомагнитофонов: ");
                        foreach (VideoTex videoTex in tex){
                            if (videoTex is Mag)
                                videoTex.Display();
                        }
                        break;
                    case 13:
                        Console.WriteLine("Список телевизоров: ");
                        foreach (VideoTex videoTex in tex){
                            if (videoTex is TV)
                                videoTex.Display();
                        }
                        break;
                    case 2:
                        Console.WriteLine("Введите производителя: ");
                        string raz = Console.ReadLine();
                        Console.WriteLine("Введите модель: ");
                        string model = Console.ReadLine();
                        Console.WriteLine("Введите год: ");
                        int year = int.Parse(Console.ReadLine());
                        Console.WriteLine("Введите возможность записи (да/нет): ");
                        string zap1 = Console.ReadLine();
                        YN zap = (YN)Enum.Parse(typeof(YN), zap1, true);
                        Console.WriteLine("Введите возможность ускоренного воспроизведения(да/нет): ");
                        string ysk2 = Console.ReadLine();
                        YN ysk = (YN)Enum.Parse(typeof(YN), zap1, true);
                        Console.WriteLine("Введите наличие пульта ДУ(да/нет): ");
                        string pylt1 = Console.ReadLine();
                        YN pylt = (YN)Enum.Parse(typeof(YN), zap1, true);
                        tex.Add(new Mag(raz, model, year, zap, ysk, pylt));
                        Console.WriteLine("Магнитофон добавлен");
                        break;
                    case 3:
                        Console.WriteLine("Введите производителя: ");
                        raz = Console.ReadLine();
                        Console.WriteLine("Введите модель: ");
                        model = Console.ReadLine();
                        Console.WriteLine("Введите год: ");
                        year = int.Parse(Console.ReadLine());
                        Console.WriteLine("Введите диагональ в дюймах(число): ");
                        int diag = int.Parse(Console.ReadLine());
                        Console.WriteLine("Введите тип(ЭЛТ, ЖК, Плазма): ");
                        string type1 = Console.ReadLine();
                        Type type = (Type)Enum.Parse(typeof(Type), type1, true);
                        Console.WriteLine("Введите соотношение сторон(4:3, 16:9): ");
                        string soot = Console.ReadLine();
                        Console.WriteLine("Введите поддержка HDMI-интерфейса(да/нет): ");
                        string hdmi1 = Console.ReadLine();
                        YN hdmi = (YN)Enum.Parse(typeof(YN), hdmi1, true);
                        tex.Add(new TV(raz, model, year, diag, type, soot, hdmi));
                        Console.WriteLine("Телевизор добавлен");
                        break;
                    case 4:
                        Console.WriteLine("Введите индекс техники");
                        int i = int.Parse(Console.ReadLine());
                        if (tex[i] is TV)
                            Console.WriteLine("Это телевизор");
                        if (tex[i] is Mag)
                            Console.WriteLine("Это видеомагнитофон");
                        break;
                    case 5:
                        Console.WriteLine("Введите критерий сортировки: \n" +
                            "1 - по возрастанию \n" +
                            "2 - по убыванию \n");
                        int o = int.Parse(Console.ReadLine());
                        Sort so = (Sort)o;
                        switch (o){
                            case 1:
                                Console.WriteLine("Введите критерий сортировки: \n" +
                                "1 - по производителю \n" +
                                "2 - по модели \n" +
                                "3 - по году \n" +
                                "4 - по диагонали");
                                int y = int.Parse(Console.ReadLine());
                                SortCr sy = (SortCr)y;
                                switch (y){
                                    case 1:
                                        var comparer = new TVComparer(sy, so);
                                        var sortedTV = new List<TV>();
                                        foreach (VideoTex videoTex in tex){
                                            if (videoTex is TV tv)
                                                sortedTV.Add(tv);
                                        }
                                        sortedTV.Sort(comparer);
                                        foreach (TV tv in sortedTV){
                                            tv.Display();
                                        }
                                        break;
                                    case 2:
                                        comparer = new TVComparer(sy, so);
                                        sortedTV = new List<TV>();
                                        foreach (VideoTex videoTex in tex){
                                            if (videoTex is TV tv)
                                                sortedTV.Add(tv);
                                        }
                                        sortedTV.Sort(comparer);
                                        foreach (TV tv in sortedTV){
                                            tv.Display();
                                        }
                                        break;
                                    case 3:
                                        comparer = new TVComparer(sy, so);
                                        sortedTV = new List<TV>();
                                        foreach (VideoTex videoTex in tex){
                                            if (videoTex is TV tv)
                                                sortedTV.Add(tv);
                                        }
                                        sortedTV.Sort(comparer);
                                        foreach (TV tv in sortedTV){
                                            tv.Display();
                                        }
                                        break;
                                    case 4:
                                        comparer = new TVComparer(sy, so);
                                        sortedTV = new List<TV>();
                                        foreach (VideoTex videoTex in tex){
                                            if (videoTex is TV tv)
                                                sortedTV.Add(tv);
                                        }
                                        sortedTV.Sort(comparer);
                                        foreach (TV tv in sortedTV){
                                            tv.Display();
                                        }
                                        break;
                                }
                                break;
                            case 2:
                                Console.WriteLine("Введите критерий сортировки: \n" +
                                "1 - по производителю \n" +
                                "2 - по модели \n" +
                                "3 - по году \n" +
                                "4 - по диагонали");
                                y = int.Parse(Console.ReadLine());
                                sy = (SortCr)y;
                                switch (y){
                                    case 1:
                                        var comparer = new TVComparer(sy, so);
                                        var sortedTV = new List<TV>();
                                        foreach (VideoTex videoTex in tex){
                                            if (videoTex is TV tv)
                                                sortedTV.Add(tv);
                                        }
                                        sortedTV.Sort(comparer);
                                        foreach (TV tv in sortedTV){
                                            tv.Display();
                                        }
                                        break;
                                    case 2:
                                        comparer = new TVComparer(sy, so);
                                        sortedTV = new List<TV>();
                                        foreach (VideoTex videoTex in tex){
                                            if (videoTex is TV tv)
                                                sortedTV.Add(tv);
                                        }
                                        sortedTV.Sort(comparer);
                                        foreach (TV tv in sortedTV){
                                            tv.Display();
                                        }
                                        break;
                                    case 3:
                                        comparer = new TVComparer(sy, so);
                                        sortedTV = new List<TV>();
                                        foreach (VideoTex videoTex in tex){
                                            if (videoTex is TV tv)
                                                sortedTV.Add(tv);
                                        }
                                        sortedTV.Sort(comparer);
                                        foreach (TV tv in sortedTV){
                                            tv.Display();
                                        }
                                        break;
                                    case 4:
                                        comparer = new TVComparer(sy, so);
                                        sortedTV = new List<TV>();
                                        foreach (VideoTex videoTex in tex){
                                            if (videoTex is TV tv)
                                                sortedTV.Add(tv);
                                        }
                                        sortedTV.Sort(comparer);
                                        foreach (TV tv in sortedTV){
                                            tv.Display();
                                        }
                                        break;
                                }
                                break;
                        }
                        break;
                    case 0:
                        break;

                }
            }
        }
    }
}
